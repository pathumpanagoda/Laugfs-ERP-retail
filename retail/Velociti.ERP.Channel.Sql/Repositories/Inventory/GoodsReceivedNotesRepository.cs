using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Services.Inventory;
using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class GoodsReceivedNotesRepository : IGoodsReceivedNotesRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IPurchaseOrderAdditionalChargeRepository _purchaseOrderAdditionalChargeRepository;
        private readonly MarangoniERPContext _context;
        private readonly IUsersRepository _usersRepository;

        public GoodsReceivedNotesRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , IAuditLogRepository auditLogRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IProductRepository productRepository
            , IPurchaseOrderAdditionalChargeRepository purchaseOrderAdditionalChargeRepository
            , IUsersRepository usersRepository)
        {
            _context = context;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _productRepository = productRepository;
            _purchaseOrderAdditionalChargeRepository = purchaseOrderAdditionalChargeRepository;
            _usersRepository = usersRepository;
        }

        public async Task<GoodsReceiveNote> FindByIdAsync(int id)
        {
            return await _context.GoodsReceiveNotes.Include(p=> p.Supplier).Include(p => p.SupplementaryManufacturer).Include(p=> p.Customer).FirstOrDefaultAsync(c => c.GoodsReceiveNoteId == id);
        }

        public async Task<GoodsReceiveNote> GetByDocNumberAsync(int companyId, string docNumber)
        {
            return await _context.GoodsReceiveNotes.FirstOrDefaultAsync(c => c.DocNumber == docNumber && c.CompanyId == companyId);
        }

        public async Task<GoodsReceiveNote> GetByIdWithLinesAsync(int id)
        {
            return await _context.GoodsReceiveNotes.Include(p => p.GoodsReceiveNoteLines)
                                                      .ThenInclude(li => li.Product)
                                                   .Include(p => p.GoodsReceiveNoteLines)
                                                      .ThenInclude(li => li.TaxGroup).FirstAsync(p => p.GoodsReceiveNoteId == id);
        }

        public async Task<IEnumerable<GoodsReceiveNote>> GetByIds(IEnumerable<int> ids)
        {
            return await _context.GoodsReceiveNotes.Where(pa => ids.Contains(pa.GoodsReceiveNoteId))
                                                         .AsNoTracking()
                                                         .ToListAsync();
        }
        public async Task<IEnumerable<GoodsReceiveNote>> GetActivellAsync(int companyId)
        {
            return await _context.GoodsReceiveNotes.AsNoTracking().Where(p => p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<GoodsReceiveNote>> GetActiveAllBySupplierAsync(int supplierId)
        {
            return await _context.GoodsReceiveNotes.AsNoTracking().Where(p => p.ExpiryDate == null && p.SupplierId == supplierId)
                                                                  .ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsReceiveNote>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Inventory.GoodsReceiveNote>("GetGRNsForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }
        public async Task SaveAsync(GoodsReceiveNote goodsReceiveNote)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var statusEnum =  _context.GoodsReceiveNotes.Where(p => p.GoodsReceiveNoteId == goodsReceiveNote.GoodsReceiveNoteId).AsNoTracking().First().StatusEnum;
            if (statusEnum != (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New)
                throw new Exception("Document is not in open state.");

            foreach (var line in goodsReceiveNote.GoodsReceiveNoteLines)
            {
                //Check if doc UOM is equal to default UOM but quantity is in decimal
                await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value, line.Quantity.Value);

                line.ModifiedUserId = goodsReceiveNote.ModifiedUserId;

                _context.GoodsReceiveNoteLines.Attach(line);
                _context.Entry(line).State = EntityState.Modified;
            }

            _context.GoodsReceiveNotes.Attach(goodsReceiveNote);
            _context.Entry(goodsReceiveNote).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            await _context.Database.ExecuteSqlRawAsync($"EXEC UpdateGRNValues @GoodsReceiveNoteId={goodsReceiveNote.GoodsReceiveNoteId}");

            await _auditLogRepository.SaveAsync(goodsReceiveNote.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.UPDATE
                        , goodsReceiveNote.CompanyId.Value
                        , goodsReceiveNote.ModifiedUserId.Value);

            transactionScope.Complete();
        }

        public async Task SaveNewAsync(GoodsReceiveNote goodsReceiveNote)  
        {
            try
            {
                using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                //Check if doc UOM is equal to default UOM but quantity is in decimal
                foreach (var line in goodsReceiveNote.GoodsReceiveNoteLines)
                {
                    await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value, line.Quantity.Value);
                }

                if (goodsReceiveNote.GoodsReceiveNoteId == default)
                {
                    goodsReceiveNote.ModifiedUserId = goodsReceiveNote.CreatedUserId;
                    goodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New;

                    await _context.GoodsReceiveNotes.AddAsync(goodsReceiveNote);

                    await _context.SaveChangesAsync();
                }
                else
                {
                    goodsReceiveNote.ModifiedUserId = goodsReceiveNote.CreatedUserId;
                    goodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New;

                    _context.GoodsReceiveNotes.Attach(goodsReceiveNote);
                    _context.Entry(goodsReceiveNote).State = EntityState.Modified;

                    await _context.SaveChangesAsync();

                    await _context.Database.ExecuteSqlRawAsync($"EXEC UpdateGRNValues @GoodsReceiveNoteId={goodsReceiveNote.GoodsReceiveNoteId}");

                }

                await _auditLogRepository.SaveAsync(goodsReceiveNote.DocNumber
                            , Domain.Entities.Administration.Module.DocumentType.GRN
                            , Domain.Entities.Common.AuditLog.UPDATE
                            , goodsReceiveNote.CompanyId.Value
                            , goodsReceiveNote.ModifiedUserId.Value);

                transactionScope.Complete();
            }
            catch(Exception e)
            {
                throw e;
            }
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsReceiveNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.GoodsReceiveNotes
                         join s in _context.Suppliers on q.SupplierId equals s.SupplierId into s_join
                         from s in s_join.DefaultIfEmpty()
                         join c in _context.Customers on q.CustomerId equals c.CustomerId into c_join
                         from c in c_join.DefaultIfEmpty()
                         join sm in _context.SupplementaryManufacturers on q.SupplementaryManufacturerId equals sm.SupplementaryManufacturerId into sm_join
                         from sm in sm_join.DefaultIfEmpty()
                         join gdn in _context.GoodsDispatchNotes on q.RefDocNumber equals gdn.DocNumber into gdn_join
                         from gdn in gdn_join.DefaultIfEmpty()
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                         select new Domain.Entities.Inventory.GoodsReceiveNote
                         {
                             GoodsReceiveNoteId = q.GoodsReceiveNoteId,
                             DocNumber = q.DocNumber,
                             ExchangeRate = q.ExchangeRate,
                             RefDocNumber = q.RefDocNumber,
                             InvoiceNumber = q.InvoiceNumber,
                             DocDate = q.DocDate,
                             SupplierName = (q.PurchaseOrderId.HasValue || q.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes)? s.SupplierName 
                                            : q.LoanOrderId.HasValue ? sm.SupplementaryManufacturerDescription : c.CustomerName,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.SentToQC ? "Sent To QC"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Completed ? "Completed"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Cancelled ? "Cancelled" : "-",
                             NetValue = q.NetValue,
                             TaxValueTotal = q.TaxValueTotal ?? 0,
                             FinalValue = q.FinalValue ?? (q.NetValue + (q.TaxValueTotal ?? 0)),
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate,
                             IsGeneratedFromInboundSubContractOrder = gdn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundSubContractOrder
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.GoodsReceiveNoteId).ToListAsync();
        }

        // New GetAllBySupplierAsync method
        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsReceiveNote>> GetAllBySupplierAsync(int companyId, int userId, DateTime startDate, DateTime endDate, int supplierId)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.GoodsReceiveNotes
                         join s in _context.Suppliers on q.SupplierId equals s.SupplierId into s_join
                         from s in s_join.DefaultIfEmpty()
                         join c in _context.Customers on q.CustomerId equals c.CustomerId into c_join
                         from c in c_join.DefaultIfEmpty()
                         join sm in _context.Suppliers on q.SupplementaryManufacturerId equals sm.SupplierId into sm_join
                         from sm in sm_join.DefaultIfEmpty()
                         join gdn in _context.GoodsDispatchNotes on q.RefDocNumber equals gdn.DocNumber into gdn_join
                         from gdn in gdn_join.DefaultIfEmpty()
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                            && (supplierId == 0 || q.SupplierId == supplierId)
                         select new Domain.Entities.Inventory.GoodsReceiveNote
                         {
                             GoodsReceiveNoteId = q.GoodsReceiveNoteId,
                             DocNumber = q.DocNumber,
                             ExchangeRate = q.ExchangeRate,
                             RefDocNumber = q.RefDocNumber,
                             InvoiceNumber = q.InvoiceNumber,
                             DocDate = q.DocDate,
                             SupplierName = (q.PurchaseOrderId.HasValue || q.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes) ? s.SupplierName
                                            : q.LoanOrderId.HasValue ? sm.SupplierName : c.CustomerName,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.SentToQC ? "Sent To QC"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Completed ? "Completed"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Cancelled ? "Cancelled" : "-",
                             NetValue = q.NetValue,
                             TaxValueTotal = q.TaxValueTotal ?? 0,
                             FinalValue = q.FinalValue ?? (q.NetValue + (q.TaxValueTotal ?? 0)),
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate,
                             IsGeneratedFromInboundSubContractOrder = gdn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundSubContractOrder
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.GoodsReceiveNoteId).ToListAsync();
        }

        public async Task<int> SubmitAsync(GoodsReceiveNote goodsReceiveNote)
        {
            int returnInt = 0;
            int disableGRNQualityCheckCount = 0;
            int GRNQualityCheckCount = 0;
            bool isGenFromExchangeOrder = false;

            if (goodsReceiveNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes)
            {
                var gdn = await _context.GoodsDispatchNotes.FirstAsync(p => p.DocNumber == goodsReceiveNote.RefDocNumber);

                if (gdn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ExchangeOrder)
                    isGenFromExchangeOrder = true;
            }

            var lines = goodsReceiveNote.GoodsReceiveNoteLines;
            var totalReceivedQty = lines.Sum(p => p.ReceivedQuantity);
            if (totalReceivedQty == 0)
                throw new Exception("Cannot submit. Total received quantity is zero.");

            foreach(var line in lines)
            {
                var product = await _context.Products.FindAsync(line.ProductId);
                if(product.StockManagementMethodEnum == (byte)Domain.Entities.Inventory.Product.StockManagementMethod.Lot)
                {
                    line.LotNumber = $"{product.ProductCode}-{product.NextLotNumber}";

                    product.NextLotNumber++;
                }

                if (isGenFromExchangeOrder)
                {
                    var detailLinesQty = _context.GoodsReceiveNoteLineDetails.Where(p => p.GoodsReceiveNoteLineId == line.GoodsReceiveNoteLineId).Sum(c => c.Quantity);  

                    if (detailLinesQty != line.Quantity)
                        throw new Exception("Cannot submit. Sum of detail lines quantity doesn't match with the line quantity.");
                }

                if (product.IsGrnquality == true)
                {
                    disableGRNQualityCheckCount++;
                }
                else
                {
                    GRNQualityCheckCount++;
                }
            }

            if (GRNQualityCheckCount > 0 && disableGRNQualityCheckCount > 0)
            {
                throw new Exception("Cannot submit. Cannot mix the products with GRN Quality check disable and enable!");
            }

            goodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Submitted;
            goodsReceiveNote.SubmittedDate = DateTime.Now;
            goodsReceiveNote.ModifiedUserId = goodsReceiveNote.ModifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(goodsReceiveNote.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.SUBMIT
                        , goodsReceiveNote.CompanyId.Value
                        , goodsReceiveNote.ModifiedUserId.Value);

            if (GRNQualityCheckCount == 0 && disableGRNQualityCheckCount > 0)
            {
                returnInt = 1;
                await ConvertToShipmentQCAsync(goodsReceiveNote.GoodsReceiveNoteId, goodsReceiveNote.ModifiedUserId.Value);
            }

            return returnInt;
        }

        public async Task CancelAsync(int id, int modifiedUserId)
        {
            var record = await _context.GoodsReceiveNotes.FirstAsync(c => c.GoodsReceiveNoteId == id);

            record.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.CANCEL
                        , record.CompanyId.Value
                        , record.ModifiedUserId.Value);
        }

        public async Task ReverseAsync(int id, int modifiedUserId)
        {
            GoodsReceiveNote goodsReceiveNote = await _context.GoodsReceiveNotes.FirstAsync(c => c.GoodsReceiveNoteId == id);

            goodsReceiveNote.SubmittedDate = null;
            goodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Reversed;
            goodsReceiveNote.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(goodsReceiveNote.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.REVERSED
                        , goodsReceiveNote.CompanyId.Value
                        , goodsReceiveNote.ModifiedUserId.Value);
        }

        public async Task<int> ConvertToShipmentQCAsync(int id, int modifiedUserId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var duplicateShipmentQC = await _context.ShipmentQualityControls.FirstOrDefaultAsync(p => p.GoodsReceiveNoteId == id
                                    && p.StatusEnum != (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Cancelled
                                    && p.StatusEnum != (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Reversed);

            if (duplicateShipmentQC != null)
            {
                throw new Exception("Shipment QC already created");
            }

            var record = await _context.GoodsReceiveNotes.Include(p=> p.GoodsReceiveNoteLines).ThenInclude(p => p.BaseUnitOfMeasure).FirstAsync(c => c.GoodsReceiveNoteId == id);

            var grnLines = record.GoodsReceiveNoteLines;

            record.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.SentToQC;
            record.ModifiedUserId = modifiedUserId;

            var shipmentQCWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.WarehouseCode == "SQCW" && p.CompanyId == record.CompanyId);
            if (shipmentQCWarehouse == null)
                throw new Exception("Shipment QC warehouse not found.");

            var shipmentQC = new ShipmentQualityControl
            {
                CompanyId = record.CompanyId,
                DepartmentId = record.DepartmentId,
                GoodsReceiveNoteId = record.GoodsReceiveNoteId,
                PurchaseOrderId = record.PurchaseOrderId,
                LoanOrderId = record.LoanOrderId,
                SupplierId = record.SupplierId,
                SupplementaryManufacturerId = record.SupplementaryManufacturerId,
                CustomerId = record.CustomerId,
                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.ShipmentQC, record.CompanyId.Value),
                DocDate = DateTime.Now,
                RefDocNumber = record.DocNumber,
                AssetTypeEnum = record.AssetTypeEnum,
                StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.New,
                CreatedUserId = modifiedUserId,
                CreationDate = DateTime.Now
            };

            var stockLines = new List<WarehouseProduct>();
            foreach(var grnLine in grnLines)
            {
                var productUOM = await _productUnitOfMeasuresRepository.GetAsync(grnLine.ProductId.Value, (int)(grnLine.DocUnitOfMeasureId ?? grnLine.BaseUnitOfMeasureId));
                var grnLineDetails = _context.GoodsReceiveNoteLineDetails.Where(p => p.GoodsReceiveNoteLineId == grnLine.GoodsReceiveNoteLineId);

                foreach(var grnLineDetail in grnLineDetails)
                {
                    var shipmentQCLine = new ShipmentQualityControlLine
                    {
                        ProductId = grnLine.ProductId,
                        GoodsReceiveNoteLineDetailId = grnLineDetail.GoodsReceiveNoteLineDetailId,
                        BaseUnitOfMeasureId = grnLine.BaseUnitOfMeasureId,
                        DocUnitOfMeasureId = grnLine.DocUnitOfMeasureId,
                        Quantity = grnLineDetail.Quantity,
                        RejectedQuantity = 0,
                        SerialNumber = grnLineDetail.SerialNumber,
                        BatchNumber = grnLineDetail.BatchNumber,
                        ProductExpiryDate = grnLineDetail.ProductExpiryDate,
                        WarrantyDate = grnLineDetail.WarrantyDate,
                        LotNumber = grnLine.LotNumber,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    shipmentQC.ShipmentQualityControlLines.Add(shipmentQCLine);

                    decimal cost = Convert.ToDecimal(Math.Round(((decimal)grnLine.NetValue / (grnLine.ReceivedQuantity ?? 0)), 4));
                    cost = Math.Round(cost / productUOM.Conversion.Value, 4);

                    if (record.ExchangeRate == default)
                        throw new Exception("Exchange rate not found in GRN!");

                    cost = cost * record.ExchangeRate.Value;

                    var quantity = Convert.ToInt64((grnLineDetail.Quantity ?? 0) * (productUOM.Conversion ?? 0));

                    var warehouseProduct = _context.WarehouseProducts.SingleOrDefault(p => p.WarehouseId == shipmentQCWarehouse.WarehouseId
                                                && p.ProductId == grnLine.ProductId
                                                && p.BatchNumber == grnLineDetail.BatchNumber
                                                && p.SerialNumber == grnLineDetail.SerialNumber
                                                && p.UnitCost == cost
                                                && p.ProductExpiryDate == grnLineDetail.ProductExpiryDate
                                                && p.WarrantyDate == grnLineDetail.WarrantyDate
                                                && p.RefDocNumber == shipmentQC.DocNumber);

                    if(warehouseProduct == null)
                    {
                        warehouseProduct = new WarehouseProduct
                        {
                            CompanyId = record.CompanyId,
                            WarehouseId = shipmentQCWarehouse.WarehouseId,
                            ProductId = grnLine.ProductId.Value,
                            LotNumber = grnLine.LotNumber,
                            BatchNumber = grnLineDetail.BatchNumber,
                            SerialNumber = grnLineDetail.SerialNumber,
                            UnitCost = cost,
                            UnitOfMeasureId = grnLine.BaseUnitOfMeasureId.Value,
                            OnHandQuantity = quantity,
                            PhysicalQuantity = quantity,
                            RefDocNumber = shipmentQC.DocNumber,
                            ProductExpiryDate = grnLineDetail.ProductExpiryDate,
                            WarrantyDate = grnLineDetail.WarrantyDate,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = modifiedUserId
                        };

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = warehouseProduct.CompanyId,
                            RefDocId = record.GoodsReceiveNoteId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.GRN,
                            RefDocNumber = record.DocNumber,
                            SrcWarehouseId = warehouseProduct.WarehouseId,
                            ProductId = warehouseProduct.ProductId,
                            LotNumber = warehouseProduct.LotNumber,
                            BatchNumber = warehouseProduct.BatchNumber,
                            SerialNumber = warehouseProduct.SerialNumber,
                            UnitCost = warehouseProduct.UnitCost,
                            UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                            Quantity = quantity,
                            CreatedUserId = modifiedUserId
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion

                        stockLines.Add(warehouseProduct);
                    }
                    else
                    {
                        warehouseProduct.OnHandQuantity += quantity;
                        warehouseProduct.PhysicalQuantity += quantity;

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = warehouseProduct.CompanyId,
                            RefDocId = record.GoodsReceiveNoteId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.GRN,
                            RefDocNumber = record.DocNumber,
                            SrcWarehouseId = warehouseProduct.WarehouseId,
                            ProductId = warehouseProduct.ProductId,
                            LotNumber = warehouseProduct.LotNumber,
                            BatchNumber = warehouseProduct.BatchNumber,
                            SerialNumber = warehouseProduct.SerialNumber,
                            UnitCost = warehouseProduct.UnitCost,
                            UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                            Quantity = quantity,
                            CreatedUserId = modifiedUserId
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion
                    }

                }
            }

            _context.WarehouseProducts.AddRange(stockLines);

            _context.ShipmentQualityControls.Add(shipmentQC);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.SENT_TO_QC
                        , record.CompanyId.Value
                        , modifiedUserId);

            await _auditLogRepository.SaveAsync(shipmentQC.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                        , Domain.Entities.Common.AuditLog.CREATE
                        , shipmentQC.CompanyId.Value
                        , modifiedUserId);

            transactionScope.Complete();

            return shipmentQC.ShipmentQualityControlId;
        }

        public async Task SendForApprovalAsync(int grnId, int companyId, int userId)
        {
            int disableGRNQualityCheckCount = 0;
            int GRNQualityCheckCount = 0;
            bool isGenFromExchangeOrder = false;

            GoodsReceiveNote goodsReceiveNote = await _context.GoodsReceiveNotes.Include(p => p.GoodsReceiveNoteLines).FirstAsync(p => p.GoodsReceiveNoteId == grnId);

            if (goodsReceiveNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes)
            {
                var gdn = await _context.GoodsDispatchNotes.FirstAsync(p => p.DocNumber == goodsReceiveNote.RefDocNumber);

                if (gdn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ExchangeOrder)
                    isGenFromExchangeOrder = true;
            }

            var lines = goodsReceiveNote.GoodsReceiveNoteLines;
            var totalReceivedQty = lines.Sum(p => p.ReceivedQuantity);
            if (totalReceivedQty == 0)
                throw new Exception("Cannot send for approval. Total received quantity is zero.");

            foreach (var line in lines)
            {
                var product = await _context.Products.FindAsync(line.ProductId);
                if (product.StockManagementMethodEnum == (byte)Domain.Entities.Inventory.Product.StockManagementMethod.Lot)
                {
                    line.LotNumber = $"{product.ProductCode}-{product.NextLotNumber}";

                    product.NextLotNumber++;
                }

                if (isGenFromExchangeOrder)
                {
                    var detailLinesQty = _context.GoodsReceiveNoteLineDetails.Where(p => p.GoodsReceiveNoteLineId == line.GoodsReceiveNoteLineId).Sum(c => c.Quantity);

                    if (detailLinesQty != line.Quantity)
                        throw new Exception("Cannot send for approval. Sum of detail lines quantity doesn't match with the line quantity.");
                }

                if (product.IsGrnquality == true)
                {
                    disableGRNQualityCheckCount++;
                }
                else
                {
                    GRNQualityCheckCount++;
                }
            }

            if (GRNQualityCheckCount > 0 && disableGRNQualityCheckCount > 0)
            {
                throw new Exception("Cannot send for approval. Cannot mix the products with GRN Quality check disable and enable!");
            }

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GRN
                        && p.DocStatusEnum == (byte)Domain.Entities.Common.WorkFlow.TxnStatus.New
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

            var grn = await _context.GoodsReceiveNotes.FindAsync(grnId);
            grn.TxnWorkFlow = txnWorkFlow;
            grn.ModifiedUserId = userId;
            grn.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(grn.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.GRN
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , grn.CompanyId.Value
                       , userId);

            transactionScope.Complete();
        }

        public async Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbGoodsReceiveNote = await _context.GoodsReceiveNotes.FindAsync(id);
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

                            dbGoodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Approved;
                            dbGoodsReceiveNote.ModifiedUserId = userId;

                            await _auditLogRepository.SaveAsync(dbGoodsReceiveNote.DocNumber
                               , Domain.Entities.Administration.Module.DocumentType.GRN
                               , Domain.Entities.Common.AuditLog.APPROVED
                               , dbGoodsReceiveNote.CompanyId.Value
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

                        dbGoodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Approved;
                        dbGoodsReceiveNote.ModifiedUserId = userId;

                        await _auditLogRepository.SaveAsync(dbGoodsReceiveNote.DocNumber
                            , Domain.Entities.Administration.Module.DocumentType.GRN
                            , Domain.Entities.Common.AuditLog.APPROVED
                           , dbGoodsReceiveNote.CompanyId.Value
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

                dbGoodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Rejected;
                dbGoodsReceiveNote.ModifiedUserId = userId;

                await _auditLogRepository.SaveAsync(dbGoodsReceiveNote.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.GRN
                       , Domain.Entities.Common.AuditLog.REJECTED
                       , dbGoodsReceiveNote.CompanyId.Value
                       , userId);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }

        public async Task CompleteAsync(GoodsReceiveNote goodsReceiveNote)
        {
            goodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Completed;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(goodsReceiveNote.DocNumber
                                               , Domain.Entities.Administration.Module.DocumentType.GRN
                                               , Domain.Entities.Common.AuditLog.COMPLETED
                                               , goodsReceiveNote.CompanyId.Value
                                               , goodsReceiveNote.ModifiedUserId.Value);
        }

        public async Task UpdateGRNValuesByShipmentCostingAsync(int shipmentQualityControlId, int userId, bool isZeroCost)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var shipmentQC = await _context.ShipmentQualityControls.AsNoTracking()
                                           .Include(p => p.ShipmentQualityControlLines)
                                           .FirstAsync(p => p.ShipmentQualityControlId == shipmentQualityControlId);

            GoodsReceiveNote goodsReceiveNote = await _context.GoodsReceiveNotes
                                                              .Include(grn => grn.GoodsReceiveNoteLines)
                                                                .ThenInclude(grnl => grnl.GoodsReceiveNoteLineDetails)
                                                              .FirstAsync(grn => grn.GoodsReceiveNoteId == shipmentQC.GoodsReceiveNoteId);

            var shipmentQCLines = shipmentQC.ShipmentQualityControlLines;
            decimal qcPassedQuantityTotal = shipmentQCLines.Where(li => li.Quantity > li.RejectedQuantity).Sum(li => (li.Quantity ?? 0) - (li.RejectedQuantity ?? 0));

            decimal apportion = 0;
            if (goodsReceiveNote.PurchaseOrderId.HasValue)
            {
                PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge = await _purchaseOrderAdditionalChargeRepository.GetByPuchaseOrderAsync(goodsReceiveNote.PurchaseOrderId.Value);
                if (purchaseOrderAdditionalCharge != null && purchaseOrderAdditionalCharge.TotalAllocatedCharges > 0 && qcPassedQuantityTotal > 0)
                    apportion = purchaseOrderAdditionalCharge.TotalAllocatedCharges.Value / qcPassedQuantityTotal;
            }
            
            var shipmentQCWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.WarehouseCode == "SQCW" && p.CompanyId == shipmentQC.CompanyId);
            if (shipmentQCWarehouse == null)
                throw new Exception("Shipment QC warehouse not found.");

            await _context.Database.ExecuteSqlRawAsync($"DELETE FROM inv.WarehouseProducts WHERE RefDocNumber = '{shipmentQC.DocNumber}'");

            foreach (GoodsReceiveNoteLine grnLine in goodsReceiveNote.GoodsReceiveNoteLines)
            {
                decimal lineDiscount = grnLine.DiscountValue ?? 0;

                grnLine.QcpassedQuantity = 0;
                grnLine.GrossValue = 0;
                grnLine.TaxValue = 0;
                grnLine.DiscountValue = 0;
                grnLine.ApportionedValue = 0;
                grnLine.NetValue = 0;

                foreach (GoodsReceiveNoteLineDetail grnLineDetail in grnLine.GoodsReceiveNoteLineDetails)
                {
                    ShipmentQualityControlLine shipmentQCLine = shipmentQCLines.First(li => li.GoodsReceiveNoteLineDetailId == grnLineDetail.GoodsReceiveNoteLineDetailId);
                    ProductUnitOfMeasure productUOM = await _productUnitOfMeasuresRepository.GetAsync(shipmentQCLine.ProductId.Value
                                                                                                     , (int)(shipmentQCLine.DocUnitOfMeasureId ?? shipmentQCLine.BaseUnitOfMeasureId));

                    if (shipmentQCLine.Quantity > shipmentQCLine.RejectedQuantity)
                    {
                        decimal quantity = Convert.ToDecimal(shipmentQCLine.Quantity - shipmentQCLine.RejectedQuantity);
                        decimal grossValue = quantity * grnLine.Price.Value;
                        decimal netValue = 0;
                        decimal discount = 0;
                        decimal taxValue = 0;
                        decimal apportionedValue = 0;
                        long qty = 0;
                        decimal cost = 0;

                        grnLineDetail.QcpassedQuantity = quantity;
                        grnLine.QcpassedQuantity += quantity;
                        grnLine.GrossValue += grossValue;

                        if ((!grnLine.DiscountPct.HasValue || grnLine.DiscountPct == 0) && lineDiscount > 0 && grnLine.Quantity > 0)
                        {
                            discount = lineDiscount / grnLine.Quantity.Value * shipmentQCLine.Quantity.Value;
                        }
                        else if (grnLine.DiscountPct.HasValue)
                        {
                            discount = grossValue * grnLine.DiscountPct.Value / 100;
                        }

                        grnLine.DiscountValue += discount;

                        if (apportion > 0)
                        {
                            apportionedValue = apportion * quantity;
                            grnLine.ApportionedValue += apportionedValue;
                        }

                        netValue = grossValue + apportionedValue - discount;
                        grnLine.NetValue += netValue;

                        if (netValue < 0)
                            throw new Exception("GRN line net value becomes less than zero.");

                        grnLine.TaxValue += taxValue;

                        cost = Math.Round(netValue / quantity, 4);
                        cost = Math.Round(cost / productUOM.Conversion.Value, 4);

                        if (goodsReceiveNote.ExchangeRate == default)
                            throw new Exception("Exchange rate not found in GRN!");

                        cost = cost * goodsReceiveNote.ExchangeRate.Value;
                        if (isZeroCost)
                            cost = 0;

                        qty = Convert.ToInt64(quantity * productUOM.Conversion.Value);

                        if (qty <= 0)
                            throw new Exception("Invalid Qty");

                        var warehouseProduct = new WarehouseProduct
                        {
                            CompanyId = shipmentQC.CompanyId,
                            WarehouseId = shipmentQCWarehouse.WarehouseId,
                            ProductId = grnLine.ProductId.Value,
                            LotNumber = grnLine.LotNumber,
                            BatchNumber = grnLineDetail.BatchNumber,
                            SerialNumber = grnLineDetail.SerialNumber,
                            UnitCost = cost,
                            UnitOfMeasureId = grnLine.BaseUnitOfMeasureId.Value,
                            OnHandQuantity = qty,
                            PhysicalQuantity = qty,
                            RefDocNumber = shipmentQC.DocNumber,
                            ProductExpiryDate = grnLineDetail.ProductExpiryDate,
                            WarrantyDate = grnLineDetail.WarrantyDate,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = userId
                        };

                        _context.WarehouseProducts.Add(warehouseProduct);

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = warehouseProduct.CompanyId,
                            RefDocId = shipmentQC.ShipmentQualityControlId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ShipmentQC,
                            RefDocNumber = shipmentQC.DocNumber,
                            SrcWarehouseId = warehouseProduct.WarehouseId,
                            ProductId = warehouseProduct.ProductId,
                            LotNumber = warehouseProduct.LotNumber,
                            BatchNumber = warehouseProduct.BatchNumber,
                            SerialNumber = warehouseProduct.SerialNumber,
                            UnitCost = warehouseProduct.UnitCost,
                            UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                            Quantity = qty,
                            CreatedUserId = userId,
                            CreationDate = DateTime.Now
                        };

                        _context.TxnLineHistories.Add(txnLineHistory);
                        #endregion
                    }
                }
            }

            goodsReceiveNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.ConvertedToSC;
            #region Old Code

            //foreach (var shipmentQCLine in shipmentQCLines) 
            //{
            //    var productUOM = await _productUnitOfMeasuresRepository.GetAsync(shipmentQCLine.ProductId.Value, (int)(shipmentQCLine.DocUnitOfMeasureId ?? shipmentQCLine.BaseUnitOfMeasureId));

            //    if (shipmentQCLine.Quantity > shipmentQCLine.RejectedQuantity)
            //    {
            //        var grnLineDetail = await _context.GoodsReceiveNoteLineDetails
            //                        .Include(p => p.GoodsReceiveNoteLine.Product).FirstAsync(p => p.GoodsReceiveNoteLineDetailId == shipmentQCLine.GoodsReceiveNoteLineDetailId);

            //        var grnLine = grnLineDetail.GoodsReceiveNoteLine;
            //        var product = grnLine.Product;
            //        grnLine.QcpassedQuantity = 0;
            //        grnLine.GrossValue = 0;
            //        grnLine.TaxValue = 0;

            //        decimal quantity = Convert.ToDecimal(shipmentQCLine.Quantity - shipmentQCLine.RejectedQuantity);
            //        grnLineDetail.QcpassedQuantity = quantity;
            //        decimal grossValue = grnLineDetail.QcpassedQuantity.Value * grnLine.Price.Value;

            //        decimal qtyPortion = 0;

            //        if (grnLine.Quantity.Value > 0)
            //            qtyPortion = (Convert.ToDecimal(grnLineDetail.Quantity.Value) / grnLine.Quantity.Value);

            //        decimal discountValue = Math.Round((grnLine.DiscountValue ?? 0) * qtyPortion, 2);

            //        if (grnLine.DiscountPct.HasValue && grnLine.DiscountPct > 0)
            //            discountValue = grossValue * grnLine.DiscountPct.Value / 100;

            //        decimal netValue = grossValue - discountValue;
            //        if (netValue < 0)
            //            throw new Exception("GRN line net value becomes less than zero.");

            //        var taxValue = await _taxGroupService.CalculateTaxValueAsync(grnLine.TaxGroupId, netValue);
            //        grnLine.TaxValue += taxValue;

            //        decimal cost = Convert.ToDecimal(Math.Round((netValue / quantity), 2));
            //        cost = Math.Round(cost / productUOM.Conversion.Value, 2);

            //        grnLine.QcpassedQuantity += grnLineDetail.QcpassedQuantity;
            //        grnLine.GrossValue += grossValue;

            //        if (grnLine.DiscountPct.HasValue && grnLine.DiscountPct > 0)
            //            grnLine.DiscountValue = grnLine.GrossValue * grnLine.DiscountPct.Value / 100;

            //        long qty = Convert.ToInt64((grnLineDetail.QcpassedQuantity ?? 0) * (productUOM.Conversion ?? 0));
            //        if (qty <= 0)
            //            throw new Exception("Invalid Qty");

            //        grnLine.NetValue = grnLine.GrossValue + (grnLine.ApportionedValue ?? 0) - grnLine.DiscountValue;
            //        if (grnLine.NetValue < 0)
            //            throw new Exception("GRN line net value becomes less than zero.");

            //        var warehouseProduct = new WarehouseProduct
            //        {
            //            CompanyId = shipmentQC.CompanyId,
            //            WarehouseId = shipmentQCWarehouse.WarehouseId,
            //            ProductId = grnLine.ProductId.Value,
            //            LotNumber = grnLine.LotNumber,
            //            BatchNumber = grnLineDetail.BatchNumber,
            //            SerialNumber = grnLineDetail.SerialNumber,
            //            UnitCost = cost,
            //            UnitOfMeasureId = grnLine.BaseUnitOfMeasureId.Value,
            //            OnHandQuantity = qty,
            //            PhysicalQuantity = qty,
            //            RefDocNumber = shipmentQC.DocNumber,
            //            ProductExpiryDate = grnLineDetail.ProductExpiryDate,
            //            WarrantyDate = grnLineDetail.WarrantyDate,
            //            CreationDate = DateTime.Now,
            //            ModifiedUserId = userId
            //        };

            //        _context.WarehouseProducts.Add(warehouseProduct);

            //        #region Insert stock transaction to TxnLineHistory
            //        var txnLineHistory = new TxnLineHistory
            //        {
            //            CompanyId = warehouseProduct.CompanyId,
            //            RefDocId = shipmentQC.ShipmentQualityControlId,
            //            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ShipmentQC,
            //            RefDocNumber = shipmentQC.DocNumber,
            //            SrcWarehouseId = warehouseProduct.WarehouseId,
            //            ProductId = warehouseProduct.ProductId,
            //            LotNumber = warehouseProduct.LotNumber,
            //            BatchNumber = warehouseProduct.BatchNumber,
            //            SerialNumber = warehouseProduct.SerialNumber,
            //            UnitCost = warehouseProduct.UnitCost,
            //            UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
            //            Quantity = qty,
            //            CreatedUserId = userId
            //        };

            //        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
            //        #endregion
            //    }
            //}

            #endregion

            await _context.SaveChangesAsync();

            await _context.Database.ExecuteSqlRawAsync($"EXEC UpdateGRNValues @GoodsReceiveNoteId={shipmentQC.GoodsReceiveNoteId}");

            transactionScope.Complete();

        }
    }
}
