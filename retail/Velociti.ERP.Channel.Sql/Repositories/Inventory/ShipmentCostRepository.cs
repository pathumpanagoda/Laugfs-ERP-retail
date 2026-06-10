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
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class ShipmentCostRepository : IShipmentCostRepository
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IGoodsReceivedNotesRepository _goodsReceivedNotesRepository;
        private readonly ICostingWarehouseRepository _costingWarehouseRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IPurchaseOrderAdditionalChargeRepository _purchaseOrderAdditionalChargeRepository;
        private readonly MarangoniERPContext _context;
        private readonly IUsersRepository _usersRepository;
        public ShipmentCostRepository(IAuditLogRepository auditLogRepository
                                    , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
                                    , IGoodsReceivedNotesRepository goodsReceivedNotesRepository
                                    , ICostingWarehouseRepository costingWarehouseRepository
                                    , IWarehouseProductsRepository warehouseProductsRepository
                                    , ITxnLineHistoryRepository txnLineHistoryRepository
                                    , IPurchaseOrderAdditionalChargeRepository purchaseOrderAdditionalChargeRepository
                                    , MarangoniERPContext context
                                    , IUsersRepository usersRepository)
        {
            _auditLogRepository = auditLogRepository;            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _goodsReceivedNotesRepository = goodsReceivedNotesRepository;
            _costingWarehouseRepository = costingWarehouseRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _purchaseOrderAdditionalChargeRepository = purchaseOrderAdditionalChargeRepository;
            _context = context;
            _usersRepository = usersRepository;
        }

        public async Task SaveAsync(ShipmentCost shipmentCost)
        {
            try
            {
                shipmentCost.FinalValue = shipmentCost.CostingWarehous.Sum(p => (p.FinalValue ?? 0));

                if (shipmentCost.ShipmentCostId == default)
                {
                    await _context.ShipmentCosts.AddAsync(shipmentCost);
                }
                else
                {
                    var statusEnum = _context.ShipmentCosts.Where(p => p.ShipmentCostId == shipmentCost.ShipmentCostId).AsNoTracking().First().StatusEnum;
                    if (statusEnum != (byte)Domain.Entities.Inventory.ShipmentCost.Status.New)
                        throw new Exception("Document is not in open state.");

                    _context.ShipmentCosts.Attach(shipmentCost);

                    var entry = _context.Entry(shipmentCost);
                    entry.Property(p => p.ReferenceNumber).IsModified = true;
                    entry.Property(p => p.ApportionmentEnum).IsModified = true;
                    entry.Property(p => p.ModifiedUserId).IsModified = true;
                    entry.Property(p => p.DocDate).IsModified = true;
                    entry.Property(p => p.TotalAllocatedCharges).IsModified = true;
                    entry.Property(p => p.TotalUnAllocatedCharges).IsModified = true;
                    entry.Property(p => p.DepartmentId).IsModified = true;
                    entry.Property(p => p.FinalValue).IsModified = true;
                }

                await _context.SaveChangesAsync();
            }
            catch(Exception e)
            {
                throw e;
            }
        }

        public async Task<ShipmentCost> GetByIdAsync(int shipmentCostId)
        {
            return await _context.ShipmentCosts.Include(sc => sc.ShipmentQualityControl.GoodsReceiveNote)
                                               .Include(sc => sc.CostingWarehous)
                                                   .ThenInclude(cw => cw.Product)
                                               .AsNoTracking()
                                               .FirstAsync(sc => sc.ShipmentCostId == shipmentCostId);
        }

        public async Task<ShipmentCost> GetByIdWithLinesAsync(int shipmentCostId)
        {
            return await _context.ShipmentCosts.Include(sc => sc.ShipmentCostLines)
                                               .Include(sc => sc.CostingWarehous)
                                                   .ThenInclude(cw => cw.Product)
                                               .AsNoTracking()
                                               .FirstAsync(sc => sc.ShipmentCostId == shipmentCostId);
        }

        public async Task<IEnumerable<ShipmentCost>> GetAllAsync(int companyId, int userId, DateTime start, DateTime end)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            return await _context.ShipmentCosts.Where(sc => sc.CompanyId == companyId && sc.DocDate >= start && sc.DocDate <= end && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(sc.DepartmentId))))
                                               .Include(sc => sc.ShipmentQualityControl.GoodsReceiveNote)
                                               .Include(sc => sc.ShipmentQualityControl.Supplier)
                                               .Include(sc => sc.ShipmentQualityControl.SupplementaryManufacturer)
                                               .AsNoTracking()
                                               .OrderByDescending(p => p.DocDate)
                                               .ThenByDescending(p => p.ShipmentCostId)
                                               .ToListAsync();
        }

        public async Task UpdateHeaderAsync(ShipmentCost shipmentCost)
        {
            var statusEnum = _context.ShipmentCosts.Where(p => p.ShipmentCostId == shipmentCost.ShipmentCostId).AsNoTracking().First().StatusEnum;
            if (statusEnum != (byte)Domain.Entities.Inventory.ShipmentCost.Status.New)
                throw new Exception("Document is not in open state.");

            _context.ShipmentCosts.Attach(shipmentCost);

            var entry = _context.Entry(shipmentCost);

            entry.Property(p => p.ModifiedUserId).IsModified = true;
            entry.Property(p => p.TotalAllocatedCharges).IsModified = true;
            entry.Property(p => p.TotalUnAllocatedCharges).IsModified = true;

            await _context.SaveChangesAsync();
        }
        
        public async Task CancelAsync(ShipmentCost shipmentCost)
        {
            var shipmentQCWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == shipmentCost.CompanyId
                                && p.WarehouseCode == "SQCW"
                                && p.TypeEnum == (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual);

            var shipmentCostWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == shipmentCost.CompanyId
                                            && p.WarehouseCode == "SCOW"
                                            && p.TypeEnum == (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual);

            var shipmentQC = _context.ShipmentQualityControls.FirstOrDefault(p => p.ShipmentQualityControlId == shipmentCost.ShipmentQualityControlId);

            if (shipmentQC != null)
            {
                string cmdTxt = $"UPDATE inv.WarehouseProducts SET WarehouseId = {shipmentQCWarehouse.WarehouseId}, RefDocNumber = '{shipmentQC.DocNumber}', CreationDate = GETDATE() WHERE RefDocNumber = '{shipmentCost.DocNumber}' AND WarehouseId = '{shipmentCostWarehouse.WarehouseId}'";
                await _context.Database.ExecuteSqlRawAsync(cmdTxt);
            }

            await _context.SaveChangesAsync();

            shipmentCost.ExpiryDate = DateTime.Now;
            shipmentCost.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentCost.Status.Cancelled;
            _context.ShipmentCosts.Attach(shipmentCost);

            var entry = _context.Entry(shipmentCost);

            entry.Property(p => p.ModifiedUserId).IsModified = true;
            entry.Property(p => p.ExpiryDate).IsModified = true;
            entry.Property(p => p.StatusEnum).IsModified = true;

            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(ShipmentCost shipmentCost)
        {
            shipmentCost.SubmittedDate = DateTime.Now;
            shipmentCost.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentCost.Status.Submitted;
            _context.ShipmentCosts.Attach(shipmentCost);

            var entry = _context.Entry(shipmentCost);

            entry.Property(p => p.ModifiedUserId).IsModified = true;
            entry.Property(p => p.SubmittedDate).IsModified = true;
            entry.Property(p => p.StatusEnum).IsModified = true;

            var shipmentCostWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == shipmentCost.CompanyId
                                            && p.WarehouseCode == "SCOW"
                                            && p.TypeEnum == (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual);

            await _context.Database.ExecuteSqlRawAsync($"DELETE FROM inv.WarehouseProducts WHERE RefDocNumber = '{shipmentCost.DocNumber}' AND WarehouseId = {shipmentCostWarehouse.WarehouseId}");

            await _context.SaveChangesAsync();
        }

        public async Task ReverseAsync(int id, int modifiedUserId)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var generalLedgerLine = new Model.GeneralLedgerLine();
            var oldGeneralLedgerLine = new Model.GeneralLedgerLine();

            var record = await _context.ShipmentCosts
                .Include(p => p.ShipmentCostLines)
                .Include(p => p.ShipmentQualityControl)
                .ThenInclude(p => p.GoodsReceiveNote)
                .ThenInclude(p => p.GoodsReceiveNoteLines)
                .FirstAsync(c => c.ShipmentCostId == id);

            var shipmentQC = await _context.ShipmentQualityControls.Include(p => p.GoodsReceiveNote).Include(p => p.ShipmentQualityControlLines).FirstAsync(c => c.ShipmentQualityControlId == record.ShipmentQualityControlId);

            if (record.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentCost.Status.Reversed)
                return;

            decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.BalanceAmount), 2);
            decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.BalanceAmount), 2);

            if (creditTotal != debitTotal)
                throw new Exception("Payments Already Processed.");

            List<int> shipmentCostLineIds = record.ShipmentCostLines.Select(p => p.ShipmentCostLineId).ToList();

            generalLedgerLines = new List<Model.GeneralLedgerLine>();

            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            #region Shipment Costs ----------

            record.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentCost.Status.Reversed;
            record.SubmittedDate = null;
            record.ModifiedUserId = modifiedUserId;

            //List<int> goodsReceiveNoteLineIds = record.ShipmentQualityControl.GoodsReceiveNote.GoodsReceiveNoteLines.Select(p => p.GoodsReceiveNoteLineId).ToList();
            //var grnWarehouseId = _context.GoodsReceiveNoteLineDetails.First(p => goodsReceiveNoteLineIds.Contains(p.GoodsReceiveNoteLineId.Value)).WarehouseId;

            IEnumerable<Model.CostingWarehous> costingWarehouses = await _costingWarehouseRepository.GetByHeaderAsync(record.ShipmentCostId);
            List<Model.GoodsReceiveNoteLine> goodsReceiveNoteLines = costingWarehouses.Select(wh => wh.GoodsReceiveNoteLine).ToList();
            int grnId = goodsReceiveNoteLines.First().GoodsReceiveNoteId.Value;
            var goodsReceiveNote = await _context.GoodsReceiveNotes.Include(p => p.GoodsReceiveNoteLines).FirstAsync(p => p.GoodsReceiveNoteId == grnId);
            var goodsReceiveNoteLineDetails = new List<Model.GoodsReceiveNoteLineDetail>();
            var warehouseProductsToSave = new List<Model.WarehouseProduct>();
            var warehouseIds = new List<int?>();
            var productIds = new List<int?>();

            goodsReceiveNoteLines.ForEach(li =>
            {
                goodsReceiveNoteLineDetails.AddRange(li.GoodsReceiveNoteLineDetails);
                warehouseIds.AddRange(li.GoodsReceiveNoteLineDetails.Select(ld => ld.WarehouseId));
                productIds.Add(li.ProductId);
            });

            var warehouseProducts = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(productIds, warehouseIds);
            var shipmentQCWarehouse = await _context.Warehouses.SingleAsync(p => p.CompanyId == record.CompanyId
                                                                                                && p.WarehouseCode == "SQCW"
                                                                                                && p.TypeEnum == (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual);

            foreach (var ld in goodsReceiveNoteLineDetails)
            {
                Model.CostingWarehous costingWarehouse = costingWarehouses.First(wh => wh.GoodsReceiveNoteLineId == ld.GoodsReceiveNoteLineId);
                Model.GoodsReceiveNoteLine grnLine = costingWarehouse.GoodsReceiveNoteLine;
                Model.Product product = costingWarehouse.Product;

                var productUOM = await _productUnitOfMeasuresRepository.GetAsync(grnLine.ProductId.Value, (int)(grnLine.DocUnitOfMeasureId ?? grnLine.BaseUnitOfMeasureId));
                var grnLineDetails = _context.GoodsReceiveNoteLineDetails.Where(p => p.GoodsReceiveNoteLineId == grnLine.GoodsReceiveNoteLineId);

                decimal cost = Convert.ToDecimal(Math.Round(((double)grnLine.NetValue / (double)grnLine.QcpassedQuantity), 2));
                decimal newCost = Convert.ToDecimal(Math.Round(((double)costingWarehouse.FinalValue / (double)grnLine.QcpassedQuantity), 2));

                cost = Math.Round(cost / productUOM.Conversion.Value, 2);
                newCost = Math.Round(newCost / productUOM.Conversion.Value, 2);

                long? quantity = Convert.ToInt64(costingWarehouse.Quantity * (productUOM.Conversion ?? 0));
                var grnQty = Convert.ToInt64((ld.Quantity ?? 0) * (productUOM.Conversion ?? 0));

                if (grnQty <= 0)
                    throw new Exception("Invalid Qty");

                if (!record.AssetTypeEnum.HasValue || record.AssetTypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.AssetType.NA)
                {
                    var filteredWarehouseProducts = warehouseProducts.Where(wp => wp.WarehouseId == ld.WarehouseId
                                                                           && wp.ProductId == grnLine.ProductId
                                                                           && wp.UnitCost == newCost
                                                                           && wp.UnitOfMeasureId == grnLine.BaseUnitOfMeasureId);

                    if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                        filteredWarehouseProducts = filteredWarehouseProducts.Where(wp => wp.BatchNumber == ld.BatchNumber);
                    else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                        filteredWarehouseProducts = filteredWarehouseProducts.Where(wp => wp.SerialNumber == ld.SerialNumber);

                    var grnWhProduct = filteredWarehouseProducts.SingleOrDefault();

                    if (grnWhProduct != null)
                    {
                        var whProduct = new Model.WarehouseProduct
                        {
                            WarehouseId = shipmentQCWarehouse.WarehouseId,
                            CompanyId = record.CompanyId,
                            ProductId = grnLine.ProductId.Value,
                            LotNumber = ld.LotNumber,
                            BatchNumber = ld.BatchNumber,
                            SerialNumber = ld.SerialNumber,
                            UnitCost = newCost,
                            UnitOfMeasureId = grnLine.BaseUnitOfMeasureId.Value,
                            AllocatedQuantity = 0,
                            OnHandQuantity = grnQty,
                            PhysicalQuantity = grnQty,
                            RefDocNumber = shipmentQC.DocNumber,
                            WarrantyDate = ld.WarrantyDate,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = record.ModifiedUserId
                        };

                        _context.WarehouseProducts.Add(whProduct);

                        grnWhProduct.OnHandQuantity -= quantity;
                        grnWhProduct.PhysicalQuantity -= quantity;
                        grnWhProduct.ModifiedUserId = record.ModifiedUserId;

                        if (grnWhProduct.OnHandQuantity < 0)
                            throw new Exception("Out of stock for the product - " + product.ProductCode);


                        #region Insert stock addition to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = whProduct.CompanyId,
                            RefDocId = record.ShipmentCostId,
                            RefDocTypeEnum = (byte)DocumentType.ShipmentCostingReversal,
                            RefDocNumber = record.DocNumber,
                            SrcWarehouseId = whProduct.WarehouseId,
                            ProductId = whProduct.ProductId,
                            LotNumber = whProduct.LotNumber,
                            BatchNumber = whProduct.BatchNumber,
                            SerialNumber = whProduct.SerialNumber,
                            UnitCost = whProduct.UnitCost,
                            UnitOfMeasureId = whProduct.UnitOfMeasureId,
                            Quantity = grnQty,
                            CreatedUserId = modifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion

                        #region Insert stock deduction to TxnLineHistory
                        txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = whProduct.CompanyId,
                            RefDocId = record.ShipmentCostId,
                            RefDocTypeEnum = (byte)DocumentType.ShipmentCostingReversal,
                            RefDocNumber = record.DocNumber,
                            SrcWarehouseId = grnWhProduct.WarehouseId,
                            ProductId = whProduct.ProductId,
                            LotNumber = whProduct.LotNumber,
                            BatchNumber = whProduct.BatchNumber,
                            SerialNumber = whProduct.SerialNumber,
                            UnitCost = whProduct.UnitCost,
                            UnitOfMeasureId = whProduct.UnitOfMeasureId,
                            Quantity = -quantity,
                            CreatedUserId = modifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion

                    }
                    else
                        throw new Exception("Out of stock for the product - " + product.ProductCode);


                    if (grnWhProduct.OnHandQuantity < 0)
                        throw new Exception("Stock cannot be minus");

                    await _context.SaveChangesAsync();

                    await _context.Database.ExecuteSqlRawAsync($"DELETE FROM inv.CostingWarehouses WHERE GoodsReceiveNoteLineId = {ld.GoodsReceiveNoteLineId} AND ShipmentCostId = {record.ShipmentCostId}");

                }
            }

            await _context.SaveChangesAsync();

            if (generalLedgerLines.Count > 0)
            {
                newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
                generalLedgerLines.ForEach(li =>
                {
                    generalLedgerLine = new Model.GeneralLedgerLine();
                    generalLedgerLine.CompanyId = record.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.DepartmentId = li.DepartmentId;
                    generalLedgerLine.Date = record.DocDate;
                    generalLedgerLine.ModifiedUserId = modifiedUserId;
                    generalLedgerLine.SupplierId = li.SupplierId;
                    generalLedgerLine.CustomerId = li.CustomerId;
                    generalLedgerLine.LinkTxnId = record.ShipmentCostId;
                    generalLedgerLine.LinkTxnDocNumber = record.DocNumber;
                    generalLedgerLine.LinkTxnDocType = (byte)DocumentType.ShipmentCostingReversal;
                    generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                    generalLedgerLine.CurrencyId = li.CurrencyId;
                    generalLedgerLine.ExchangeRate = li.ExchangeRate;
                    generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                    generalLedgerLine.OriginalAmount = li.OriginalAmount;
                    generalLedgerLine.BalanceAmount = li.OriginalAmount;
                    generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                    generalLedgerLine.TypeEnum = li.TypeEnum;
                    newGeneralLedgerLines.Add(generalLedgerLine);
                });

                creditTotal = 0; debitTotal = 0;
                creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

            }

            #endregion

            #region Shipment QC ----------

            shipmentQC.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.New;
            shipmentQC.SubmittedDate = null;
            shipmentQC.ModifiedUserId = modifiedUserId;

            foreach (var qcLine in shipmentQC.ShipmentQualityControlLines)
            {
                qcLine.RejectedQuantity = 0;
                qcLine.RejectReasonId = null;
            }

            generalLedgerLines = new List<GeneralLedgerLine>();

            if (generalLedgerLines.Count > 0)
            {
                newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
                generalLedgerLines.ForEach(li =>
                {
                    oldGeneralLedgerLine = new GeneralLedgerLine();
                    oldGeneralLedgerLine = li;
                    oldGeneralLedgerLine.BalanceAmount = 0;
                    oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                    generalLedgerLine = new GeneralLedgerLine();
                    generalLedgerLine.CompanyId = record.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.DepartmentId = li.DepartmentId;
                    generalLedgerLine.Date = record.DocDate;
                    generalLedgerLine.ModifiedUserId = modifiedUserId;
                    generalLedgerLine.SupplierId = li.SupplierId;
                    generalLedgerLine.CustomerId = li.CustomerId;
                    generalLedgerLine.LinkTxnId = record.ShipmentQualityControlId;
                    generalLedgerLine.LinkTxnDocNumber = record.ShipmentQualityControl.DocNumber;
                    generalLedgerLine.LinkTxnDocType = (byte)DocumentType.ShipmentQCReversal;
                    generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                    generalLedgerLine.CurrencyId = li.CurrencyId;
                    generalLedgerLine.ExchangeRate = li.ExchangeRate;
                    generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                    generalLedgerLine.OriginalAmount = li.OriginalAmount;
                    generalLedgerLine.BalanceAmount = li.OriginalAmount;
                    generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                    generalLedgerLine.TypeEnum = li.TypeEnum;
                    newGeneralLedgerLines.Add(generalLedgerLine);
                });

                creditTotal = 0; debitTotal = 0;
                creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

            }

            #endregion

            #region shipment QC Return --------------

            var shipmentQCReturns = await _context.ShipmentQualityControlReturns.Where(p => p.ShipmentQualityControlId == record.ShipmentQualityControlId).ToListAsync();
            foreach (var shipmentQCReturn in shipmentQCReturns)
            {
                shipmentQCReturn.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControlReturn.Status.Reversed;
                shipmentQCReturn.SubmittedDate = null;
                shipmentQCReturn.ModifiedUserId = modifiedUserId;


                generalLedgerLines = new List<GeneralLedgerLine>();

                oldGeneralLedgerLines = new List<GeneralLedgerLine>();
                newGeneralLedgerLines = new List<GeneralLedgerLine>();
                if (generalLedgerLines.Count > 0)
                {
                    newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
                    generalLedgerLines.ForEach(li =>
                    {
                        oldGeneralLedgerLine = new GeneralLedgerLine();
                        oldGeneralLedgerLine = li;
                        oldGeneralLedgerLine.BalanceAmount = 0;
                        oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                        generalLedgerLine = new GeneralLedgerLine();
                        generalLedgerLine.CompanyId = shipmentQCReturn.CompanyId;
                        generalLedgerLine.CreationDate = DateTime.Now;
                        generalLedgerLine.Date = shipmentQCReturn.DocDate;
                        generalLedgerLine.ModifiedUserId = modifiedUserId;
                        generalLedgerLine.DepartmentId = li.DepartmentId;
                        generalLedgerLine.SupplierId = shipmentQCReturn.SupplierId;
                        generalLedgerLine.CustomerId = shipmentQCReturn.CustomerId;
                        generalLedgerLine.LinkTxnId = shipmentQCReturn.ShipmentQualityControlReturnId;
                        generalLedgerLine.LinkTxnDocNumber = shipmentQCReturn.DocNumber;
                        generalLedgerLine.LinkTxnDocType = (byte)DocumentType.ShipmentQCReturnReversal;
                        generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                        generalLedgerLine.CurrencyId = shipmentQCReturn.CurrencyId;
                        generalLedgerLine.ExchangeRate = shipmentQCReturn.ExchangeRate;
                        generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                        generalLedgerLine.OriginalAmount = li.OriginalAmount;
                        generalLedgerLine.BalanceAmount = li.OriginalAmount;
                        generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                        generalLedgerLine.TypeEnum = li.TypeEnum;
                        newGeneralLedgerLines.Add(generalLedgerLine);
                    });

                    creditTotal = 0; debitTotal = 0;
                    creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                    debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                    if (creditTotal != debitTotal)
                        throw new Exception("Unbalanced Ledger.");

                }

                await _auditLogRepository.SaveAsync(shipmentQCReturn.DocNumber
                    , DocumentType.ShipmentQCReturn
                    , Domain.Entities.Common.AuditLog.REVERSED
                    , record.CompanyId.Value
                    , modifiedUserId);
            }
            #endregion

            #region GRN ----------

            foreach (var line in goodsReceiveNote.GoodsReceiveNoteLines)
            {
                var detailLines = await _context.GoodsReceiveNoteLineDetails.Where(p => p.GoodsReceiveNoteLineId == line.GoodsReceiveNoteLineId && p.ExpiryDate == null).ToListAsync();
                foreach (var dLine in detailLines)
                {
                    dLine.QcpassedQuantity = null;
                }
                
                line.QcpassedQuantity = null;
                if (goodsReceiveNote.PurchaseOrderId.HasValue)
                {
                    PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge = await _purchaseOrderAdditionalChargeRepository.GetByPuchaseOrderAsync(goodsReceiveNote.PurchaseOrderId.Value);
                    if (purchaseOrderAdditionalCharge != null && purchaseOrderAdditionalCharge.TotalAllocatedCharges > 0)
                        line.ApportionedValue = purchaseOrderAdditionalCharge.TotalAllocatedCharges;

                }
                line.GrossValue = (line.ReceivedQuantity ?? 0) * (line.Price ?? 0);
                if (line.DiscountPct.HasValue)
                {
                    line.DiscountValue = line.GrossValue * line.DiscountPct.Value / 100;
                }

                line.NetValue = (line.GrossValue ?? 0) + (line.ApportionedValue ?? 0) - (line.DiscountValue ?? 0);

                if (line.NetValue < 0)
                    throw new Exception("GRN line net value becomes less than zero.");

                
            }

            #endregion

            await _context.SaveChangesAsync();
            await _context.Database.ExecuteSqlRawAsync($"EXEC UpdateGRNValues @GoodsReceiveNoteId={goodsReceiveNote.GoodsReceiveNoteId}");

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                        , Domain.Entities.Common.AuditLog.REVERSED
                        , record.CompanyId.Value
                        , modifiedUserId);

            transaction.Complete();
        }

        public async Task<ShipmentCost> GetByShipmentQualityControlIdAsync(int shipmentQualityControlId)
        {
            return await _context.ShipmentCosts.AsNoTracking().FirstAsync(sc => sc.ShipmentQualityControlId == shipmentQualityControlId);
        }
    }
}
