using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Data;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class QuotationRepository : IQuotationRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly ISuppliersRepository _suppliersRepository;
        private readonly IProductRepository _productRepository;
        private readonly IQuotationLineRepository _quotationLineRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUsersRepository _usersRepository;
        private readonly MarangoniERPContext _context;

        public QuotationRepository(MarangoniERPContext context
            , ICurrencyRepository currencyRepository
            , ICompanyRepository companyRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , ISuppliersRepository suppliersRepository
            , IProductRepository productRepository
            , IQuotationLineRepository quotationLineRepository
            , IAuditLogRepository auditLogRepository
            , IUsersRepository usersRepository)
        {
            _currencyRepository = currencyRepository;
            _companyRepository = companyRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _suppliersRepository = suppliersRepository;
            _productRepository = productRepository;
            _quotationLineRepository = quotationLineRepository;
            _auditLogRepository = auditLogRepository;
            _usersRepository = usersRepository;
            _context = context;
        }

        public async Task<Quotation> FindByIdAsync(int id)
        {
            return await _context.Quotations.FindAsync(id);
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.Quotation>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.Quotations
                         join s in _context.Suppliers on q.SupplierId equals s.SupplierId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                         select new Domain.Entities.Procurement.Quotation
                         {
                             QuotationId = q.QuotationId,
                             DocNumber = q.DocNumber,
                             DocDate = q.DocDate,
                             SupplierName = s.SupplierName,
                             TypeEnum = q.TypeEnum,
                             TypeName = q.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Normal ? "Normal"
                                : q.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Service ? "Service" : "-",
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Confirmed ? "Confirmed"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Reversed ? "Reversed"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Converted ? "Converted"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Cancelled ? "Cancelled"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Complete ? "Complete"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.PendingApproval ? "Pending Approval"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Approved ? "Approved"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Rejected ? "Rejected" : "-",
                             VersionNo = q.VersionNo,
                             NetValue = q.NetValue ?? 0,
                             TaxValueTotal = q.TaxValueTotal ?? 0,
                             FinalValue = q.FinalValue ?? (q.NetValue  ?? 0) + (q.TaxValueTotal ?? 0),
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.QuotationId).ToListAsync();
        }

        public async Task<LoadResult> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, DataSourceLoadOptionsBase loadOptions)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.Quotations
                         join s in _context.Suppliers on q.SupplierId equals s.SupplierId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                         select new Domain.Entities.Procurement.Quotation
                         {
                             QuotationId = q.QuotationId,
                             DocNumber = q.DocNumber,
                             DocDate = q.DocDate,
                             SupplierName = s.SupplierName,
                             TypeEnum = q.TypeEnum,
                             TypeName = q.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Normal ? "Normal"
                                : q.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Service ? "Service" : "-",
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Reversed ? "Reversed"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Confirmed ? "Confirmed"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Converted ? "Converted"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Cancelled ? "Cancelled" : "-",
                             VersionNo = q.VersionNo,
                             NetValue = q.NetValue ?? 0,
                             TaxValueTotal = q.TaxValueTotal ?? 0,
                             FinalValue = q.FinalValue ?? (q.NetValue ?? 0) + (q.TaxValueTotal ?? 0),
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            return await DataSourceLoader.LoadAsync(result, loadOptions);
        }

        public async Task GenerateQuotationsAsync(List<Quotation> quotations)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                var company = await _companyRepository.FindByIdAsync(quotations[0].CompanyId.Value);
                var currency = await _currencyRepository.FindByIdAsync(company.CurrencyId.Value);

                foreach (var quotation in quotations)
                {
                    var supplier = await _suppliersRepository.FindByIdAsync(quotation.SupplierId.Value);

                    if(quotation.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Normal)
                        quotation.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.Quotation, quotation.CompanyId.Value);
                    if (quotation.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Service)
                        quotation.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.ServiceQuotation, quotation.CompanyId.Value);

                    quotation.DocDate = DateTime.Now;
                    quotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.New;
                    quotation.VersionNo = 1;
                    quotation.CurrencyId = company.CurrencyId;
                    quotation.ExchangeRate = currency.SellingRate;
                    quotation.SupplierAddress = supplier.BillingAddress;
                    quotation.PaymentTermId = supplier.PaymentTermId;
                    quotation.ShippingTermId = supplier.ShippingTermId;
                    quotation.CreationDate = DateTime.Now;

                    foreach (var quotationLine in quotation.QuotationLines)
                    {
                        await _productRepository.ValidateTxnQuantityAsync(quotationLine.ProductId.Value, quotationLine.DocUnitOfMeasureId.Value, quotationLine.Quantity.Value);

                        var product = await _productRepository.FindByIdAsync(quotationLine.ProductId.Value);

                        if (quotation.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Normal
                        && product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.Service)
                        {
                            throw new Exception("Cannot add service products to normal quotation.");
                        }
                        else if (quotation.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Service
                            && product.CategoryEnum != (byte)Domain.Entities.Inventory.Product.Category.Service)
                        {
                            throw new Exception("Cannot add normal products to service quotation.");
                        }

                        quotationLine.LeadDays = product.LeadDays;
                        quotationLine.CreationDate = DateTime.Now;
                    }

                    await _context.Quotations.AddAsync(quotation);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();
        }

        public async Task CancelAsync(int quotationId, int modifiedUserId)
        {
            var record = await _context.Quotations.FirstAsync(c => c.QuotationId == quotationId);

            record.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(int quotationId, int modifiedUserId)
        {
            var record = await _context.Quotations.FirstAsync(c => c.QuotationId == quotationId);

            record.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Submitted;
            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ConvertAsync(int quotationId, int modifiedUserId)
        {
            var po = await _context.PurchaseOrders.FirstOrDefaultAsync(p => p.QuotationId == quotationId
                            && p.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Cancelled
                            && p.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Reversed);

            if (po != null)
            {
                string type = po.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal ? "PO" : "SO";
                string errorMsg = $"{type} already created.";

                throw new Exception(errorMsg);
            }

            var record = await _context.Quotations.FirstAsync(c => c.QuotationId == quotationId);

            record.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Converted;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync(Quotation quotation)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Quotation quotationInDb = await _context.Quotations.FirstAsync(q => q.QuotationId == quotation.QuotationId);
            if (quotationInDb.StatusEnum != (byte)Domain.Entities.Procurement.Quotation.Status.New)
                throw new Exception("Document is not in open state.");

            quotationInDb.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.New;
            quotationInDb.SupplierId = quotation.SupplierId;
            quotationInDb.CurrencyId = quotation.CurrencyId;
            quotationInDb.ExchangeRate = quotation.ExchangeRate;
            quotationInDb.DocDate = quotation.DocDate;
            quotationInDb.Remarks = quotation.Remarks;
            quotationInDb.SupplierAddress = quotation.SupplierAddress;
            quotationInDb.PaymentTermId = quotation.PaymentTermId;
            quotationInDb.PortOfShipment = quotation.PortOfShipment;
            quotationInDb.ShippingTermId = quotation.ShippingTermId;
            quotationInDb.AccountId = quotation.AccountId;
            quotationInDb.LineDiscTotal = quotation.LineDiscTotal;
            quotationInDb.GrossValueTotal = quotation.GrossValueTotal;
            quotationInDb.DocDiscValue = quotation.DocDiscValue ?? 0;
            quotationInDb.NetValue = quotation.NetValue - quotation.DocDiscValue;

            decimal grossValueTotal = 0; decimal lineDiscountTotal = 0; decimal taxValueTotal = 0;

            //Check if doc UOM is equal to default UOM but quantity is in decimal
            foreach(var line in quotation.QuotationLines)
            {
                await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value, line.Quantity.Value);
            }

            var existingLines = quotation.QuotationLines;
            foreach (var line in existingLines)
            {
                line.ModifiedUserId = quotation.ModifiedUserId;

                await _quotationLineRepository.SaveAsync(line);

                grossValueTotal += line.GrossValue ?? 0;
                lineDiscountTotal += line.DiscountValue ?? 0;
                taxValueTotal += line.TaxValue ?? 0;
            }

            var currentLineIds = quotation.QuotationLines.Select(p => p.QuotationLineId).ToList();
            var removedLines = _context.QuotationLines.Where(p => p.QuotationId == quotation.QuotationId && !currentLineIds.Contains(p.QuotationLineId));
            _context.QuotationLines.RemoveRange(removedLines);

            quotationInDb.GrossValueTotal = grossValueTotal;
            quotationInDb.LineDiscTotal = lineDiscountTotal;
            quotationInDb.DocDiscValue = quotation.DocDiscValue ?? 0;
            quotationInDb.TaxValueTotal = taxValueTotal;
            quotationInDb.NetValue = quotationInDb.GrossValueTotal - quotationInDb.LineDiscTotal - quotationInDb.DocDiscValue;
            quotationInDb.FinalValue = (quotationInDb.NetValue ?? 0) + (quotationInDb.TaxValueTotal ?? 0);

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }

        public async Task CloneAsync(Quotation quotation)
        {
            Quotation newQuotation = await _context.Quotations.AsNoTracking()
                                           .Include(q => q.QuotationLines)
                                           .FirstAsync(q => q.QuotationId == quotation.QuotationId);

            int newVersionNo = _context.Quotations.Where(q => q.DocNumber == newQuotation.DocNumber)
                                                  .Max(q => q.VersionNo).Value + 1;

            newQuotation.QuotationId = default;
            newQuotation.SubmittedDate = null;
            newQuotation.CreationDate = DateTime.Now;
            newQuotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.New;
            newQuotation.CreatedUserId = quotation.CreatedUserId;
            newQuotation.VersionNo = newVersionNo;

            newQuotation.QuotationLines.ToList().ForEach(ql =>
            {
                ql.QuotationLineId = default;
            });

            await _context.Quotations.AddAsync(newQuotation);

            await _context.SaveChangesAsync();
        }

        public async Task<Quotation> GetByIdAsync(int quotationId)
        {
            return await _context.Quotations.AsNoTracking().FirstAsync(q => q.QuotationId == quotationId);
        }

        public async Task ConfirmAsync(int quotationId, int? modifiedUserId)
        {
            Quotation quotation = await _context.Quotations.FirstAsync(c => c.QuotationId == quotationId);

            var confirmedVersion = await _context.Quotations.AsNoTracking()
                    .Where(q => q.DocNumber == quotation.DocNumber 
                        && q.CompanyId == quotation.CompanyId 
                        && q.QuotationId != quotationId
                        && (q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Confirmed ||
                            q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Complete || 
                            q.StatusEnum == (byte)Domain.Entities.Procurement.Quotation.Status.Converted)).FirstOrDefaultAsync();

            if(confirmedVersion != null)
                throw new Exception("Quotation has an already confirmed version.");

            quotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Confirmed;
            quotation.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task CompleteAsync(int quotationId, int? modifiedUserId)
        {
            Quotation quotation = await _context.Quotations.FirstAsync(c => c.QuotationId == quotationId);

            quotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Complete;
            quotation.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ReverseAsync(int quotationId, int? modifiedUserId)
        {
            PurchaseOrder purchaseOrder = await _context.PurchaseOrders.FirstOrDefaultAsync(c => c.QuotationId == quotationId && c.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Cancelled 
                                                    && c.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Reversed);

            if (purchaseOrder != null)
                throw new Exception("PO already converted.");

            Quotation quotation = await _context.Quotations.FirstAsync(c => c.QuotationId == quotationId);

            quotation.SubmittedDate = null;
            quotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Reversed;
            quotation.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Quotation>> GetByDocNumber(string docNumber)
        {
            return await _context.Quotations.AsNoTracking().Where(q => q.DocNumber == docNumber)
                                                           .ToListAsync();
        }

        public async Task SendForApprovalAsync(int quotationId, int companyId, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var quotation = await _context.Quotations.FindAsync(quotationId);

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (quotation.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Normal ? (byte)Domain.Entities.Administration.Module.DocumentType.Quotation 
                            : (byte)Domain.Entities.Administration.Module.DocumentType.ServiceQuotation)
                        && p.DocStatusEnum == (byte)Domain.Entities.Common.WorkFlow.TxnStatus.Submitted
                        && p.StatusEnum == (byte)Domain.Entities.Common.WorkFlow.Status.Submitted
                        && p.CompanyId == companyId);

            if (workFlows.Count() == 0)
                throw new Exception("Work flows not found.");
            if (workFlows.Count() > 1)
                throw new Exception("More than one work flow found.");

            var workFlow = await workFlows.SingleAsync();
            var workFlowLines = workFlow.WorkFlowLines.Where(p => p.SequenceNumber == 1);
            if (workFlowLines.Count() == 0)
                throw new Exception("Invalid work flow line sequence numbers.");

            var txnWorkFlow = new TxnWorkFlow
            {
                CompanyId = companyId,
                WorkFlowId = workFlow.WorkFlowId,
                StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                CreatedUserId = userId,
                CreationDate = DateTime.Now
            };

            foreach (var workFlowLine in workFlowLines)
            {
                var txnWorkFlowLine = new TxnWorkFlowLine
                {
                    WorkFlowLineId = workFlowLine.WorkFlowLineId,
                    SequenceNumber = workFlowLine.SequenceNumber,
                    DesignationId = workFlowLine.UserId.HasValue ? null : workFlowLine.DesignationId,
                    UserId = workFlowLine.UserId,
                    CombinationEnum = workFlowLine.CombinationEnum,
                    StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                    CreatedUserId = userId,
                    CreationDate = DateTime.Now
                };

                txnWorkFlow.TxnWorkFlowLines.Add(txnWorkFlowLine);
            }

            _context.TxnWorkFlows.Add(txnWorkFlow);

            quotation.TxnWorkFlow = txnWorkFlow;
            quotation.ModifiedUserId = userId;
            quotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(quotation.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.Quotation
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , quotation.CompanyId.Value
                       , userId);

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.Quotation>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Procurement.Quotation>("GetQuotationsForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbQuotation = await _context.Quotations.FindAsync(id);
            var txnWorkFlow = await _context.TxnWorkFlows.Include(p => p.TxnWorkFlowLines).FirstAsync(p => p.TxnWorkFlowId == txnWorkFlowId);
            var txnWorkFlowLines = txnWorkFlow.TxnWorkFlowLines;
            var txnWorkFlowLine = await _context.TxnWorkFlowLines.FindAsync(txnWorkFlowLineId);

            var workFlowLines = await _context.WorkFlowLines.Where(p => p.WorkFlowId == txnWorkFlow.WorkFlowId).ToListAsync();

            txnWorkFlowLine.ModifiedUserId = userId;
            txnWorkFlowLine.StatusEnum = (byte)status;
            txnWorkFlowLine.ModifiedDate = DateTime.Now;

            if (status == Domain.Entities.Common.TxnWorkFlow.Status.Approved)
            {
                if (txnWorkFlowLine.CombinationEnum == (byte)Domain.Entities.Common.WorkFlowLine.Combination.AND)
                {
                    var sameLevelPendingLines = txnWorkFlowLines.Where(p => p.StatusEnum == (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval && p.TxnWorkFlowLineId != txnWorkFlowLineId);
                    if (sameLevelPendingLines.Count() == 0)
                    {
                        int nextSequenceNumber = txnWorkFlowLine.SequenceNumber + 1;
                        var nextLevelPendingLines = workFlowLines.Where(p => p.SequenceNumber == nextSequenceNumber);

                        if (nextLevelPendingLines.Count() == 0)
                        {
                            txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Approved;
                            txnWorkFlow.ModifiedUserId = userId;

                            dbQuotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Approved;
                            dbQuotation.ModifiedUserId = userId;

                            await _auditLogRepository.SaveAsync(dbQuotation.DocNumber
                               , dbQuotation.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Normal ? Domain.Entities.Administration.Module.DocumentType.Quotation : Domain.Entities.Administration.Module.DocumentType.ServiceQuotation
                               , Domain.Entities.Common.AuditLog.APPROVED
                               , dbQuotation.CompanyId.Value
                               , userId);
                        }
                        else
                        {
                            foreach (var workFlowLine in nextLevelPendingLines)
                            {
                                var newTxnWorkFlowLine = new TxnWorkFlowLine
                                {
                                    WorkFlowLineId = workFlowLine.WorkFlowLineId,
                                    SequenceNumber = workFlowLine.SequenceNumber,
                                    DesignationId = workFlowLine.DesignationId,
                                    UserId = workFlowLine.UserId,
                                    CombinationEnum = workFlowLine.CombinationEnum,
                                    StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                                    CreatedUserId = userId,
                                    CreationDate = DateTime.Now
                                };

                                txnWorkFlow.TxnWorkFlowLines.Add(newTxnWorkFlowLine);
                            }
                        }

                    }
                }
                else // N/A , OR
                {
                    var sameLevelPendingLines = txnWorkFlowLines.Where(p => p.StatusEnum == (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval && p.TxnWorkFlowLineId != txnWorkFlowLineId);
                    foreach (var workFlowLine in sameLevelPendingLines)
                    {
                        workFlowLine.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.NA;
                        workFlowLine.ExpiryDate = DateTime.Now;
                    }

                    int nextSequenceNumber = txnWorkFlowLine.SequenceNumber + 1;
                    var nextLevelPendingLines = workFlowLines.Where(p => p.SequenceNumber == nextSequenceNumber);

                    if (nextLevelPendingLines.Count() == 0)
                    {
                        txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Approved;
                        txnWorkFlow.ModifiedUserId = userId;

                        dbQuotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Approved;
                        dbQuotation.ModifiedUserId = userId;

                        await _auditLogRepository.SaveAsync(dbQuotation.DocNumber
                           , dbQuotation.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Normal ? Domain.Entities.Administration.Module.DocumentType.Quotation : Domain.Entities.Administration.Module.DocumentType.ServiceQuotation
                           , Domain.Entities.Common.AuditLog.APPROVED
                           , dbQuotation.CompanyId.Value
                           , userId);
                    }
                    else
                    {
                        foreach (var workFlowLine in nextLevelPendingLines)
                        {
                            var newTxnWorkFlowLine = new TxnWorkFlowLine
                            {
                                WorkFlowLineId = workFlowLine.WorkFlowLineId,
                                SequenceNumber = workFlowLine.SequenceNumber,
                                DesignationId = workFlowLine.DesignationId,
                                UserId = workFlowLine.UserId,
                                CombinationEnum = workFlowLine.CombinationEnum,
                                StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                                CreatedUserId = userId,
                                CreationDate = DateTime.Now
                            };

                            txnWorkFlow.TxnWorkFlowLines.Add(newTxnWorkFlowLine);
                        }
                    }
                }
            }   //Approved
            else
            {
                txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Rejected;
                txnWorkFlow.ModifiedUserId = userId;

                dbQuotation.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.Rejected;
                dbQuotation.ModifiedUserId = userId;

                var sameLevelPendingLines = txnWorkFlowLines.Where(p => p.StatusEnum == (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval && p.TxnWorkFlowLineId != txnWorkFlowLineId);
                foreach (var workFlowLine in sameLevelPendingLines)
                {
                    workFlowLine.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.NA;
                    workFlowLine.ExpiryDate = DateTime.Now;
                }

                await _auditLogRepository.SaveAsync(dbQuotation.DocNumber
                       , dbQuotation.TypeEnum == (byte)Domain.Entities.Procurement.Quotation.Type.Normal ? Domain.Entities.Administration.Module.DocumentType.Quotation : Domain.Entities.Administration.Module.DocumentType.ServiceQuotation
                       , Domain.Entities.Common.AuditLog.REJECTED
                       , dbQuotation.CompanyId.Value
                       , userId);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }
    }
}
