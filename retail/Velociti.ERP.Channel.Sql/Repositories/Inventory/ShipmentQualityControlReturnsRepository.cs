using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class ShipmentQualityControlReturnsRepository : IShipmentQualityControlReturnsRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;
        private readonly IUsersRepository _usersRepository;

        public ShipmentQualityControlReturnsRepository(MarangoniERPContext context
                                                      , IAuditLogRepository auditLogRepository
                                                      , IDocCodeConfigRepository docCodeConfigRepository
                                                      , IUsersRepository usersRepository)
        {
            _context = context;
            _auditLogRepository = auditLogRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _usersRepository = usersRepository;
        }

        public async Task<ShipmentQualityControlReturn> FindByIdAsync(int id)
        {
            return await _context.ShipmentQualityControlReturns.Include(p => p.Supplier)
                                                               .Include(p => p.Customer)
                                                               .Include(p => p.ShipmentQualityControlReturnLines)
                                                               .FirstOrDefaultAsync(c => c.ShipmentQualityControlReturnId == id);
        }

        public async Task<ShipmentQualityControlReturn> GetByDocNumberAsync(int companyId, string docNumber)
        {
            return await _context.ShipmentQualityControlReturns.Include(qcr => qcr.ShipmentQualityControl)
                                                                   .ThenInclude(qc => qc.GoodsReceiveNote)
                                                               .FirstOrDefaultAsync(qcr => qcr.CompanyId == companyId && qcr.DocNumber == docNumber);
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.ShipmentQualityControlReturn>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.ShipmentQualityControlReturns
                         join s in _context.Suppliers on q.SupplierId equals s.SupplierId into s_join
                         from s in s_join.DefaultIfEmpty()
                         join c in _context.Customers on q.CustomerId equals c.CustomerId into c_join
                         from c in c_join.DefaultIfEmpty()
                         join co in _context.Companies on q.CompanyId equals co.CompanyId into co_join
                         from co in co_join.DefaultIfEmpty()
                         join cu in _context.Currencies on q.CurrencyId equals cu.CurrencyId into cu_join
                         from cu in cu_join.DefaultIfEmpty()
                         join l in _context.LoanOrders on q.LoanOrderId equals l.LoanOrderId into l_join
                         from l in l_join.DefaultIfEmpty()
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.ShipmentQualityControl.DepartmentId)))
                         select new Domain.Entities.Inventory.ShipmentQualityControlReturn
                         {
                             ShipmentQualityControlReturnId = q.ShipmentQualityControlReturnId,
                             DocNumber = q.DocNumber,
                             DocDate = q.DocDate,
                             SupplierName = s.SupplierName ?? c.CustomerName,
                             StatusEnum = q.StatusEnum,
                             RefDocNumber = q.RefDocNumber ?? l.DocNumber,
                             Reference = q.Reference,
                             CurrencyName = cu.CurrencyName,
                             DeliveryAddress = co.BillingAddress,
                             SupplierAddress = s.BillingAddress,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Cancelled ? "Cancelled" : "-",
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQCReturn
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.ShipmentQualityControlReturnId).ToListAsync();
        }

        public async Task SubmitAsync(ShipmentQualityControlReturn shipmentQCReturn)
        {
            shipmentQCReturn.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControlReturn.Status.Submitted;
            shipmentQCReturn.SubmittedDate = DateTime.Now;

            await _auditLogRepository.SaveAsync(shipmentQCReturn.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQCReturn
                        , Domain.Entities.Common.AuditLog.SUBMIT
                        , shipmentQCReturn.CompanyId.Value
                        , shipmentQCReturn.ModifiedUserId.Value);
            
            await _context.SaveChangesAsync();
        }

        public async Task CancelAsync(int id, int modifiedUserId)
        {
            var record = await _context.ShipmentQualityControlReturns.FirstAsync(c => c.ShipmentQualityControlReturnId == id);

            record.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControlReturn.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQCReturn
                        , Domain.Entities.Common.AuditLog.CANCEL
                        , record.CompanyId.Value
                        , record.ModifiedUserId.Value);
        }

        public async Task SaveAsync(ShipmentQualityControlReturn shipmentQualityControlReturn)
        {
            shipmentQualityControlReturn.CreationDate = DateTime.Now;

            _context.ShipmentQualityControlReturns.Add(shipmentQualityControlReturn);

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(shipmentQualityControlReturn.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQCReturn
                        , Domain.Entities.Common.AuditLog.CREATE
                        , shipmentQualityControlReturn.CompanyId.Value
                        , shipmentQualityControlReturn.ModifiedUserId.Value);
        }

        public async Task GenerateAsync(int shipmentQualityControlId, int userId)
        {
            int baseCurrencyId = 79; // LKR
            byte? refDocTypeEnum = null;

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var shipmentQCRN = await _context.ShipmentQualityControlReturns.FirstOrDefaultAsync(p => p.ShipmentQualityControlId == shipmentQualityControlId && p.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControlReturn.Status.Submitted);

            if (shipmentQCRN == null)
            {
                var shipmentQC = await _context.ShipmentQualityControls.Include(p => p.ShipmentQualityControlLines).FirstAsync(p => p.ShipmentQualityControlId == shipmentQualityControlId);

                var shipmentQCReturnLines = new List<ShipmentQualityControlReturnLine>();
                var shipmentQCLines = shipmentQC.ShipmentQualityControlLines;
                foreach (var shipmentQCLine in shipmentQCLines)
                {
                    if (shipmentQCLine.RejectedQuantity > 0)
                    {
                        var shipmentQCReturnLine = new ShipmentQualityControlReturnLine
                        {
                            ProductId = shipmentQCLine.ProductId,
                            BaseUnitOfMeasureId = shipmentQCLine.BaseUnitOfMeasureId,
                            DocUnitOfMeasureId = shipmentQCLine.DocUnitOfMeasureId,
                            Quantity = shipmentQCLine.Quantity,
                            RejectedQuantity = shipmentQCLine.RejectedQuantity,
                            RejectReasonId = shipmentQCLine.RejectReasonId,
                            SerialNumber = shipmentQCLine.SerialNumber,
                            BatchNumber = shipmentQCLine.BatchNumber,
                            ProductExpiryDate = shipmentQCLine.ProductExpiryDate,
                            LotNumber = shipmentQCLine.LotNumber,
                            CreationDate = DateTime.Now,
                            CreatedUserId = userId
                        };

                        shipmentQCReturnLines.Add(shipmentQCReturnLine);
                    }
                }

                var grn = await _context.GoodsReceiveNotes.Include(grn => grn.GoodsReceiveNoteLines).FirstAsync(grn => grn.GoodsReceiveNoteId == shipmentQC.GoodsReceiveNoteId);
                refDocTypeEnum = grn.RefDocTypeEnum;

                string refDocNumber = null;
                if (shipmentQC.GoodsReceiveNoteId.HasValue)
                    refDocNumber = shipmentQC.GoodsReceiveNote.DocNumber;

                if (shipmentQCReturnLines.Count > 0)
                {
                    var supplier = await _context.Suppliers.FindAsync(shipmentQC.SupplierId);

                    var shipmentQCReturn = new ShipmentQualityControlReturn
                    {
                        CompanyId = shipmentQC.CompanyId,
                        RefDocNumber = refDocNumber,
                        DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.ShipmentQCReturn, shipmentQC.CompanyId.Value),
                        DocDate = DateTime.Now,
                        StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControlReturn.Status.Submitted,
                        CurrencyId = grn.CurrencyId,
                        ExchangeRate = grn.ExchangeRate,
                        ShipmentQualityControlId = shipmentQC.ShipmentQualityControlId,
                        GoodsReceiveNoteId = shipmentQC.GoodsReceiveNoteId,
                        PurchaseOrderId = shipmentQC.PurchaseOrderId,
                        LoanOrderId = shipmentQC.LoanOrderId,
                        SupplierId = shipmentQC.SupplierId,
                        SupplementaryManufacturerId = shipmentQC.SupplementaryManufacturerId,
                        CustomerId = shipmentQC.CustomerId,
                        Remarks = shipmentQC.Remarks,
                        ModifiedUserId = userId
                    };

                    shipmentQCReturn.ShipmentQualityControlReturnLines = shipmentQCReturnLines;

                    _context.ShipmentQualityControlReturns.Add(shipmentQCReturn);

                    decimal finalValue = 0;

                    shipmentQCReturnLines.ForEach(rli =>
                    {
                        GoodsReceiveNoteLine grnLine = grn.GoodsReceiveNoteLines.First(li => li.ProductId == rli.ProductId);

                        decimal netValue = 0;
                        decimal taxValue = 0;
                        decimal? quantity = grnLine.QcpassedQuantity > 0 ? grnLine.QcpassedQuantity : grnLine.Quantity;

                        if (grnLine.NetValue > 0 && grnLine.Quantity > 0)
                            netValue = ((grnLine.NetValue / quantity) * rli.RejectedQuantity) ?? 0;

                        if (grnLine.TaxValue > 0 && grnLine.Quantity > 0)
                            taxValue = ((grnLine.TaxValue / quantity) * rli.RejectedQuantity) ?? 0;

                        finalValue += (netValue + taxValue);
                    });

                    if (refDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes)
                    {
                        GoodsDispatchNote goodsDispatchNote = await _context.GoodsDispatchNotes.FirstAsync(gdn => gdn.DocNumber == grn.RefDocNumber
                                                                                                               && gdn.CompanyId == grn.CompanyId);

                        if (goodsDispatchNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ExchangeOrder ||
                            goodsDispatchNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.OutboundLoanRequest ||
                            goodsDispatchNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundSubContractOrder)
                            refDocTypeEnum = goodsDispatchNote.RefDocTypeEnum;
                    }
                    await _context.SaveChangesAsync();

                    var shipmentQCReturnInDb = await _context.ShipmentQualityControlReturns.FirstAsync(p => p.DocNumber == shipmentQCReturn.DocNumber);
                }

                await _context.SaveChangesAsync();
            }
            transactionScope.Complete();
        }

    }
}
