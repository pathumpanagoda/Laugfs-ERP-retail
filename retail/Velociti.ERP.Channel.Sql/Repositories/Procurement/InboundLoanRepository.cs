using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class InboundLoanRepository : IInboundLoanRepository
    {
        private readonly MarangoniERPContext context;
        private readonly IDocCodeConfigRepository docCodeConfigRepository;
        private readonly IAuditLogRepository auditLogRepository;
        private readonly IUsersRepository _usersRepository;
        public InboundLoanRepository(MarangoniERPContext context,IDocCodeConfigRepository docCodeConfigRepository
            , IUsersRepository usersRepository
            , IAuditLogRepository auditLogRepository)
        {
            this.context = context;
            this.docCodeConfigRepository = docCodeConfigRepository;
            this.auditLogRepository = auditLogRepository;
            _usersRepository = usersRepository;
        }
        

        public async Task CancelAsync(LoanOrder loanOrder)
        {
            this.context.LoanOrders.Attach(loanOrder);

            var entry = context.Entry(loanOrder);

            entry.Property(co => co.ModifiedUserId).IsModified = true;
            entry.Property(co => co.StatusEnum).IsModified = true;
            entry.Property(co => co.ExpiryDate).IsModified = true;

            await this.auditLogRepository.SaveAsync(loanOrder.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest
                        , Domain.Entities.Common.AuditLog.CANCEL
                        , loanOrder.CompanyId.Value
                        , loanOrder.ModifiedUserId.Value);

            await this.context.SaveChangesAsync();
        }

        public async Task CompleteAsync(LoanOrder loanOrder)
        {
            this.context.LoanOrders.Attach(loanOrder);

            var entry = context.Entry(loanOrder);

            entry.Property(co => co.ModifiedUserId).IsModified = true;
            entry.Property(co => co.StatusEnum).IsModified = true;

            await this.auditLogRepository.SaveAsync(loanOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest
                       , Domain.Entities.Common.AuditLog.COMPLETED
                       , loanOrder.CompanyId.Value
                       , loanOrder.ModifiedUserId.Value);

            await this.context.SaveChangesAsync();
        }

        public async Task ConvertToGDNAsync(LoanOrder loanOrder)
        {
            context.LoanOrders.Attach(loanOrder);
            context.Entry(loanOrder).State = EntityState.Modified;

            await context.SaveChangesAsync();
        }

        public async Task<int> ConvertToGRNAsync(LoanOrder loanOrder)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var record = await this.context.LoanOrders.Include(c=>c.LoanOrderLines).FirstAsync(c => c.LoanOrderId == loanOrder.LoanOrderId);

            var convertedGRN = await this.context.GoodsReceiveNotes.FirstOrDefaultAsync(p => p.RefDocNumber == loanOrder.DocNumber && p.CompanyId == loanOrder.CompanyId);
            if (convertedGRN != null)
                throw new Exception("Another Inbound Loan version already converted.");

            record.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Converted;
            record.ModifiedUserId = loanOrder.ModifiedUserId;

            decimal ? grossValue = 0;
            var grn = new GoodsReceiveNote
            {
                CompanyId = record.CompanyId,
                DocNumber = await docCodeConfigRepository.GetNextSequenceNumberAsync(this.context, Domain.Entities.Administration.Module.DocumentType.GRN, record.CompanyId.Value),
                DocDate = DateTime.Now,
                LoanOrderId = record.LoanOrderId,
                RefDocNumber = record.DocNumber,
                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest,
                StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.New,
                ShipmentPackingMethodId = record.ShipmentPackingMethodId,
                SupplementaryManufacturerId = record.SupplementaryManufacturerId,
                CurrencyId = 79,
                ExchangeRate = 1,
                SupplierAddress = record.SupplierAddress,
                ShippingAddress = record.DeliveryAddress,
                CreationDate = DateTime.Now,
                CreatedUserId = loanOrder.ModifiedUserId
            };

            grn.GoodsReceiveNoteLines = new List<GoodsReceiveNoteLine>();
            foreach (var line in record.LoanOrderLines)
            {
                var grnLine = new GoodsReceiveNoteLine
                {
                    ProductId = line.ProductId,
                    BaseUnitOfMeasureId = line.BaseUnitOfMeasureId,
                    DocUnitOfMeasureId = line.DocUnitOfMeasureId,
                    Quantity = line.Quantity,
                    Price = line.UnitCost,
                    GrossValue = line.TotalCost,
                    NetValue = line.TotalCost,
                    UnitCost = line.UnitCost,
                    CreationDate = DateTime.Now,
                    CreatedUserId = loanOrder.ModifiedUserId
                };

                grn.GoodsReceiveNoteLines.Add(grnLine);

                grossValue += line.TotalCost;
            }

            grn.GrossValueTotal = grossValue;
            grn.NetValue = grossValue;
            grn.FinalValue = grossValue;

            this.context.GoodsReceiveNotes.Add(grn);
            await this.context.SaveChangesAsync();

            await this.auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest
                        , Domain.Entities.Common.AuditLog.CONVERTED_GRN
                        , record.CompanyId.Value
                        , record.ModifiedUserId.Value);

            transactionScope.Complete();
            return grn.GoodsReceiveNoteId;
        }

        public async Task<IEnumerable<LoanOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate,int typeEnum)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            return await this.context.LoanOrders.Include(c => c.SupplementaryManufacturer)
                .Where(eo => eo.CompanyId == companyId && eo.DocDate >= startDate && eo.DocDate <= endDate && eo.TypeEnum == typeEnum
                    && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(eo.DepartmentId))))
                .OrderByDescending(p => p.DocDate)
                .ThenByDescending(p => p.LoanOrderId).ToListAsync();
        }

        public async Task<LoanOrder> GetByIdAsync(int loanOrderId)
        {
            return await this.context.LoanOrders.Include(c=>c.LoanOrderLines).FirstAsync(c => c.LoanOrderId == loanOrderId);
          
        }

        public async Task ReverseAsync(LoanOrder loanOrder)
        {
            var record = await this.context.LoanOrders.Include(c => c.LoanOrderLines).FirstAsync(c => c.LoanOrderId == loanOrder.LoanOrderId);
            var convertedGRN = await this.context.GoodsReceiveNotes.FirstOrDefaultAsync(p => p.RefDocNumber == loanOrder.DocNumber
                && p.CompanyId == record.CompanyId
                && (p.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Submitted
                || p.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New));

            if (convertedGRN != null)
                throw new Exception("Loan Order cannot reverse. GRN is " + (convertedGRN.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New ? "Saved (New) State" : "Submitted State"));

            record.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Reversed;
            record.SubmittedDate = null;
            record.ExpiryDate = null;
            record.ModifiedUserId = loanOrder.ModifiedUserId;


            await context.SaveChangesAsync();

            await auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest
                       , Domain.Entities.Common.AuditLog.REVERSED
                       , record.CompanyId.Value
                       , loanOrder.ModifiedUserId.Value);
        }

        public async Task SaveAsync(LoanOrder loanOrder)
        {
           
                if (loanOrder.LoanOrderId == default)
                {
                  await  this.context.LoanOrders.AddAsync(loanOrder);
                }
                else
                {
                    LoanOrder loanOrderEdit = await this.context.LoanOrders.FirstAsync(eo =>eo.LoanOrderId  == loanOrder.LoanOrderId);
                if (loanOrderEdit.StatusEnum != (byte)Domain.Entities.Procurement.LoanOrder.Status.New)
                    throw new Exception("Document is not in open state.");

                loanOrderEdit.ModifiedUserId = loanOrder.ModifiedUserId;
                    loanOrderEdit.DocDate = loanOrder.DocDate;
                    loanOrderEdit.SupplementaryManufacturerId = loanOrder.SupplementaryManufacturerId;
                    loanOrderEdit.ShipmentPackingMethodId = loanOrder.ShipmentPackingMethodId;
                    loanOrderEdit.PurchaseOrderId = loanOrder.PurchaseOrderId;
                    loanOrderEdit.Description = loanOrder.Description;
                    loanOrderEdit.SupplierAddress = loanOrder.SupplierAddress;
                    loanOrderEdit.DeliveryDate = loanOrder.DeliveryDate;
                    loanOrderEdit.RepaymentDueDate = loanOrder.RepaymentDueDate;
                    loanOrderEdit.LoanTerms = loanOrder.LoanTerms;

                }
            await context.SaveChangesAsync();

            await this.auditLogRepository.SaveAsync(loanOrder.DocNumber
                   , Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest
                   , Domain.Entities.Common.AuditLog.CREATE
                   , loanOrder.CompanyId.Value
                   , loanOrder.ModifiedUserId.Value);

           
        }

        public async Task SubmitAsync(LoanOrder loanOrder)
        {
            this.context.LoanOrders.Attach(loanOrder);

            var entry = context.Entry(loanOrder);

            entry.Property(co => co.ModifiedUserId).IsModified = true;
            entry.Property(co => co.StatusEnum).IsModified = true;
            entry.Property(co => co.SubmittedDate).IsModified = true;

            await context.SaveChangesAsync();


            await this.auditLogRepository.SaveAsync(loanOrder.DocNumber
                  , Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest
                  , Domain.Entities.Common.AuditLog.SUBMIT
                  , loanOrder.CompanyId.Value
                  , loanOrder.ModifiedUserId.Value);
        }
    }
}
