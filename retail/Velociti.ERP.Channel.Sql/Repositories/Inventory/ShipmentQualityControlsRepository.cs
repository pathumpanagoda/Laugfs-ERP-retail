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
using Retail.ERP.Channel.Sql.Repositories.Procurement;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class ShipmentQualityControlsRepository : IShipmentQualityControlsRepository
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IPurchaseOrderAdditionalChargeRepository _purchaseOrderAdditionalChargeRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly MarangoniERPContext _context;
        private readonly IUsersRepository _usersRepository;

        public ShipmentQualityControlsRepository(MarangoniERPContext context
            , IAuditLogRepository auditLogRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IPurchaseOrderLinesRepository purchaseOrderLinesRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IProductRepository productRepository
            , IPurchaseOrderAdditionalChargeRepository purchaseOrderAdditionalChargeRepository
            , IUsersRepository usersRepository)
        {
            _context = context;
            _auditLogRepository = auditLogRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _productRepository = productRepository;
            this._purchaseOrderAdditionalChargeRepository = purchaseOrderAdditionalChargeRepository;
            _usersRepository = usersRepository;
        }

        public async Task<ShipmentQualityControl> FindByIdAsync(int id)
        {
            return await _context.ShipmentQualityControls.Include(p => p.Supplier).Include(p => p.Customer).FirstOrDefaultAsync(c => c.ShipmentQualityControlId == id);
        }

        public async Task<ShipmentQualityControl> GetByIdWithLinesAsync(int id)
        {
            return await _context.ShipmentQualityControls.Include(p => p.Supplier)
                                                            .ThenInclude(s => s.CreditPeriod)
                                                         .Include(p => p.Customer.CreditPeriod)
                                                         .Include(p => p.SupplementaryManufacturer)
                                                         .Include(p => p.ShipmentQualityControlLines)
                                                         .FirstAsync(p => p.ShipmentQualityControlId == id);
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.ShipmentQualityControl>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.ShipmentQualityControls
                         join d in _context.Departments on q.DepartmentId equals d.DepartmentId
                         join ud in _context.UserDepartments on d.DepartmentId equals ud.DepartmentId
                         join s in _context.Suppliers on q.SupplierId equals s.SupplierId into s_join
                         from s in s_join.DefaultIfEmpty()
                         join c in _context.Customers on q.CustomerId equals c.CustomerId into c_join
                         from c in c_join.DefaultIfEmpty()
                         join sm in _context.SupplementaryManufacturers on q.SupplementaryManufacturerId equals sm.SupplementaryManufacturerId into sm_join
                         from sm in sm_join.DefaultIfEmpty()
                         join grn in _context.GoodsReceiveNotes on q.GoodsReceiveNoteId equals grn.GoodsReceiveNoteId into grn_join
                         from grn in grn_join.DefaultIfEmpty()
                         join po in _context.PurchaseOrders on grn.PurchaseOrderId equals po.PurchaseOrderId into po_join
                         from po in po_join.DefaultIfEmpty()
                         join gdn in _context.GoodsDispatchNotes on new { DocNumber = grn.RefDocNumber, grn.CompanyId } equals new { gdn.DocNumber, gdn.CompanyId } into gdn_join
                         from gdn in gdn_join.DefaultIfEmpty()
                         join sr in _context.SalesReturns on new { DocNumber = grn.RefDocNumber, CompanyId = (int)grn.CompanyId } equals new { sr.DocNumber, CompanyId = sr.CompanyId } into sr_join
                         from sr in sr_join.DefaultIfEmpty()
                         where q.CompanyId == companyId
                            && ud.UserId == userId
                            && ud.ExpiryDate == null
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                         select new Domain.Entities.Inventory.ShipmentQualityControl
                         {
                             ShipmentQualityControlId = q.ShipmentQualityControlId,
                             DocNumber = q.DocNumber,
                             RefDocNumber = q.RefDocNumber,
                             DocDate = q.DocDate,
                             DepartmentName = d.DepartmentName,
                             SupplierName = s.SupplierName ?? c.CustomerName ?? sm.SupplementaryManufacturerDescription,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Cancelled ? "Cancelled" : "-",
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate,
                             RefDocTypeEnum = grn.RefDocTypeEnum,
                             CanConvertToGDN = (q.SupplementaryManufacturerId != null || q.Supplier.CategoryEnum == 3 || grn.RefDocTypeEnum == 13) && grn.RefDocTypeEnum != (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes,
                             GDNRefDocTypeEnum = gdn.RefDocTypeEnum,
                             ReturnTypeEnum = sr.TypeEnum,
                             IsFromInboundSubContractOrder = (gdn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundSubContractOrder) ? true : false,
                             CanSubmitForCosting = po != null ? (po.OrderTypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.OrderType.Import && grn.FinalValue > 0) : true,
                             CanSubmitForStock = po != null ? (po.OrderTypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.OrderType.Local)
                                            || (po.OrderTypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.OrderType.Import && grn.FinalValue == 0) : true
                         }; 

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.ShipmentQualityControlId).ToListAsync();
        }

        public async Task SaveAsync(ShipmentQualityControl shipmentQualityControl)
        {
            var statusEnum = _context.ShipmentQualityControls.Where(p => p.ShipmentQualityControlId == shipmentQualityControl.ShipmentQualityControlId).AsNoTracking().First().StatusEnum;
            if (statusEnum != (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.New)
                throw new Exception("Document is not in open state.");

            _context.ShipmentQualityControls.Attach(shipmentQualityControl);
            var entry = _context.Entry(shipmentQualityControl);
            entry.Property(p => p.DocDate).IsModified = true;
            entry.Property(p => p.Remarks).IsModified = true;

            foreach(var row in shipmentQualityControl.ShipmentQualityControlLines)
            {
                //Check if doc UOM is equal to default UOM but quantity is in decimal
                await _productRepository.ValidateTxnQuantityAsync(row.ProductId.Value, row.DocUnitOfMeasureId.Value, row.Quantity.Value);
                

                _context.ShipmentQualityControlLines.Attach(row);
                var lineEntry = _context.Entry(row);
                lineEntry.Property(p => p.RejectedQuantity).IsModified = true;
                lineEntry.Property(p => p.RejectReasonId).IsModified = true;
                lineEntry.Property(p => p.ProductExpiryDate).IsModified = true;
                lineEntry.Property(p => p.ModifiedUserId).IsModified = true;

                //var line = await _context.ShipmentQualityControlLines.FindAsync(row.ShipmentQualityControlLineId);
                //line.RejectedQuantity = row.RejectedQuantity;
                //line.RejectReasonId = row.RejectReasonId;
                //line.ProductExpiryDate = row.ProductExpiryDate;
                //line.ModifiedUserId = row.ModifiedUserId;
            }
            
            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(ShipmentQualityControl shipmentQC ,bool isZeroCost = false)
        {
            shipmentQC.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Submitted;
            shipmentQC.SubmittedDate = DateTime.Now;
            shipmentQC.ModifiedUserId = shipmentQC.ModifiedUserId;

            await _auditLogRepository.SaveAsync(shipmentQC.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                        , Domain.Entities.Common.AuditLog.SUBMIT
                        , shipmentQC.CompanyId.Value
                        , shipmentQC.ModifiedUserId.Value);

            GoodsReceiveNote grn = await _context.GoodsReceiveNotes
                                                              .Include(grn => grn.GoodsReceiveNoteLines)
                                                                .ThenInclude(grnl => grnl.GoodsReceiveNoteLineDetails)
                                                              .Include(grn => grn.GoodsReceiveNoteLines)
                                                                .ThenInclude(grnl => grnl.Product)
                                                              .FirstAsync(grn => grn.GoodsReceiveNoteId == shipmentQC.GoodsReceiveNoteId);

            var updatedGRNLines = new List<GoodsReceiveNoteLine>();

            grn.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Completed;
            grn.ModifiedUserId = shipmentQC.ModifiedUserId;

            if (grn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes)
            {
                GoodsDispatchNote goodsDispatchNote = await _context.GoodsDispatchNotes.AsNoTracking().FirstAsync(gdn => gdn.DocNumber == grn.RefDocNumber && gdn.CompanyId == grn.CompanyId);

                if (goodsDispatchNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.OutboundLoanRequest)
                {
                    LoanOrder loanOrder = await _context.LoanOrders.FirstAsync(lo => lo.LoanOrderId == goodsDispatchNote.LoanOrderId);

                    loanOrder.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Recovered;
                    loanOrder.ModifiedUserId = shipmentQC.ModifiedUserId;
                }
            }
            else if (grn.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest)
            {
                LoanOrder loanOrder = await _context.LoanOrders.FirstAsync(lo => lo.LoanOrderId == grn.LoanOrderId);

                loanOrder.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Received;
                loanOrder.ModifiedUserId = shipmentQC.ModifiedUserId;
            }

            await _auditLogRepository.SaveAsync(grn.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.COMPLETED
                        , grn.CompanyId.Value
                        , grn.ModifiedUserId.Value);

            await _context.Database.ExecuteSqlRawAsync($"DELETE FROM inv.WarehouseProducts WHERE RefDocNumber = '{shipmentQC.DocNumber}'");

            var shipmentQCReturnLines = new List<ShipmentQualityControlReturnLine>();
            var shipmentQCLines = shipmentQC.ShipmentQualityControlLines;
            decimal qcPassedQuantityTotal = shipmentQCLines.Where(li => li.Quantity > li.RejectedQuantity).Sum(li => (li.Quantity ?? 0) - (li.RejectedQuantity ?? 0));

            decimal apportion = 0;
            if (grn.PurchaseOrderId.HasValue)
            {
                PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge = await _purchaseOrderAdditionalChargeRepository.GetByPuchaseOrderAsync(grn.PurchaseOrderId.Value);
                if (purchaseOrderAdditionalCharge != null && purchaseOrderAdditionalCharge.TotalAllocatedCharges > 0 && qcPassedQuantityTotal > 0)
                    apportion = purchaseOrderAdditionalCharge.TotalAllocatedCharges.Value / qcPassedQuantityTotal;
            }
            foreach (GoodsReceiveNoteLine grnLine in grn.GoodsReceiveNoteLines)
            {
                Product product = grnLine.Product;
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

                        if (grn.ExchangeRate == default)
                            throw new Exception("Exchange rate not found in GRN!");

                        cost = cost * grn.ExchangeRate.Value;
                        if (isZeroCost)
                            cost = 0;

                        qty = Convert.ToInt64(quantity * productUOM.Conversion.Value);

                        if (qty <= 0)
                            throw new Exception("Invalid Qty");

                        if (shipmentQC.AssetTypeEnum.HasValue && shipmentQC.AssetTypeEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.AssetType.NA) //fixed asset GRN logic
                        {
                            var poLine = await _purchaseOrderLinesRepository.GetByShipmentQualityControlLineIdAsync(shipmentQCLine.ShipmentQualityControlLineId);
                            if (poLine == null)
                                throw new Exception("Fixed asset PO line not found");

                            int? fixedAssetGroupId = shipmentQC.AssetTypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.AssetType.AssetPurchase ? poLine.FixedAssetGroupId
                                                                                                                                                         : poLine.FixedAsset?.AssetGroupId;

                            if (poLine.IsIndividualRegistryMech.HasValue && poLine.IsIndividualRegistryMech.Value)
                            {
                                for (int i = 1; i <= quantity; i++)
                                {
                                    var fixedAsset = new FixedAsset
                                    {
                                        CompanyId = shipmentQC.CompanyId.Value,
                                        FixedAssetName = product.ProductDescription,
                                        AssetGroupId = fixedAssetGroupId,
                                        Quantity = 1,
                                        PerUnitCost = cost
                                    };

                                }
                            }
                            else
                            {
                                var fixedAsset = new FixedAsset
                                {
                                    CompanyId = shipmentQC.CompanyId.Value,
                                    FixedAssetName = product.ProductDescription,
                                    AssetGroupId = fixedAssetGroupId,
                                    Quantity = quantity,
                                    PerUnitCost = cost
                                };

                            }
                        }
                        else
                        {
                            var warehouseProduct = from wp in _context.WarehouseProducts
                                                   where wp.WarehouseId == grnLineDetail.WarehouseId
                                                    && wp.ProductId == grnLine.ProductId
                                                    && wp.UnitCost == cost
                                                    && wp.UnitOfMeasureId == grnLine.BaseUnitOfMeasureId
                                                   select wp;

                            if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                            {
                                warehouseProduct = from wp in warehouseProduct
                                                   where wp.BatchNumber == grnLineDetail.BatchNumber
                                                   select wp;
                            }
                            else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                            {
                                warehouseProduct = from wp in warehouseProduct
                                                   where wp.SerialNumber == grnLineDetail.SerialNumber
                                                   select wp;

                                var warehouseProducts = await _context.WarehouseProducts.Where(p => p.CompanyId == shipmentQC.CompanyId && p.SerialNumber == grnLineDetail.SerialNumber).ToListAsync();
                                if (warehouseProducts.Count > 0)
                                    throw new Exception("Serial number already used in stock - " + grnLineDetail.SerialNumber);
                            }

                            var whProduct = await warehouseProduct.SingleOrDefaultAsync();

                            if (whProduct != null)
                            {
                                whProduct.OnHandQuantity += qty;
                                whProduct.PhysicalQuantity += qty;
                                whProduct.ProductExpiryDate = shipmentQCLine.ProductExpiryDate;
                                whProduct.ModifiedUserId = shipmentQC.ModifiedUserId;
                            }
                            else
                            {
                                whProduct = new WarehouseProduct
                                {
                                    CompanyId = shipmentQC.CompanyId,
                                    WarehouseId = grnLineDetail.WarehouseId.Value,
                                    ProductId = grnLine.ProductId.Value,
                                    LotNumber = grnLineDetail.LotNumber,
                                    BatchNumber = grnLineDetail.BatchNumber,
                                    SerialNumber = grnLineDetail.SerialNumber,
                                    UnitCost = cost,
                                    UnitOfMeasureId = grnLine.BaseUnitOfMeasureId.Value,
                                    AllocatedQuantity = 0,
                                    OnHandQuantity = qty,
                                    PhysicalQuantity = qty,
                                    ProductExpiryDate = shipmentQCLine.ProductExpiryDate,
                                    WarrantyDate = grnLineDetail.WarrantyDate,
                                    CreationDate = DateTime.Now,
                                    ModifiedUserId = shipmentQC.ModifiedUserId
                                };

                                _context.WarehouseProducts.Add(whProduct);
                            }

                            if (whProduct.OnHandQuantity < 0)
                                throw new Exception("Stock cannot be minus");

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new TxnLineHistory
                            {
                                CompanyId = whProduct.CompanyId,
                                RefDocId = shipmentQC.ShipmentQualityControlId,
                                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ShipmentQC,
                                RefDocNumber = shipmentQC.DocNumber,
                                SrcWarehouseId = whProduct.WarehouseId,
                                ProductId = whProduct.ProductId,
                                LotNumber = whProduct.LotNumber,
                                BatchNumber = whProduct.BatchNumber,
                                SerialNumber = whProduct.SerialNumber,
                                UnitCost = whProduct.UnitCost,
                                UnitOfMeasureId = whProduct.UnitOfMeasureId,
                                Quantity = qty,
                                CreatedUserId = shipmentQC.ModifiedUserId,
                                CreationDate = DateTime.Now
                            };

                            _context.TxnLineHistories.Add(txnLineHistory);
                            #endregion
                        }

                        await _context.SaveChangesAsync();
                    }
                }
            }

            #region Old Code
            //foreach (var shipmentQCLine in shipmentQCLines)
            //{
            //    var productUOM = await _productUnitOfMeasuresRepository.GetAsync(shipmentQCLine.ProductId.Value, (int)(shipmentQCLine.DocUnitOfMeasureId ?? shipmentQCLine.BaseUnitOfMeasureId));

            //    #region Update Stock
            //    if (shipmentQCLine.Quantity > shipmentQCLine.RejectedQuantity)
            //    {
            //        var grnLineDetail = await _context.GoodsReceiveNoteLineDetails
            //                        .Include(p => p.GoodsReceiveNoteLine.Product).FirstAsync(p => p.GoodsReceiveNoteLineDetailId == shipmentQCLine.GoodsReceiveNoteLineDetailId);

            //        #region grn line value calculations based on QC passed qty
            //        //any changes done in this region must be checked in UpdateGRNValuesByShipmentCostingAsync method also
            //        var grnLine = grnLineDetail.GoodsReceiveNoteLine;
            //        var product = grnLine.Product;
            //        grnLine.QcpassedQuantity = 0;
            //        grnLine.GrossValue = 0;
            //        grnLine.TaxValue = 0;

            //        var quantity = shipmentQCLine.Quantity - shipmentQCLine.RejectedQuantity;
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

            //        decimal cost = Convert.ToDecimal(Math.Round(((double)netValue / (double)quantity), 2));
            //        cost = Math.Round(cost / productUOM.Conversion.Value, 2);

            //        grnLine.QcpassedQuantity += grnLineDetail.QcpassedQuantity;
            //        grnLine.GrossValue += grossValue;

            //        if (grnLine.DiscountPct.HasValue && grnLine.DiscountPct > 0)
            //            grnLine.DiscountValue = grnLine.GrossValue * grnLine.DiscountPct.Value / 100;

            //        grnLine.DiscountValue = grnLine.DiscountValue ?? 0;
            //        grnLine.NetValue = grnLine.GrossValue - grnLine.DiscountValue;
            //        if (grnLine.NetValue < 0)
            //            throw new Exception("GRN line net value becomes less than zero.");
            //        #endregion

            //       // cost = Math.Round(cost / productUOM.Conversion.Value, 2);

            //        long? qty = Convert.ToInt64(quantity * productUOM.Conversion);
            //        if (qty <= 0)
            //            throw new Exception("Invalid Qty");

            //        if (shipmentQC.AssetTypeEnum.HasValue && shipmentQC.AssetTypeEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.AssetType.NA) //fixed asset GRN logic
            //        {
            //            var poLine = await _purchaseOrderLinesRepository.GetByShipmentQualityControlLineIdAsync(shipmentQCLine.ShipmentQualityControlLineId);
            //            if (poLine == null)
            //                throw new Exception("Fixed asset PO line not found");

            //            int? fixedAssetGroupId = shipmentQC.AssetTypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.AssetType.AssetPurchase ? poLine.FixedAssetGroupId
            //                                                                                                                                         : poLine.FixedAsset?.AssetGroupId;

            //            if (poLine.IsIndividualRegistryMech.HasValue && poLine.IsIndividualRegistryMech.Value)
            //            {
            //                for (int i = 1; i <= quantity; i++)
            //                {
            //                    var fixedAsset = new FixedAsset
            //                    {
            //                        CompanyId = shipmentQC.CompanyId.Value,
            //                        FixedAssetName = product.ProductDescription,
            //                        AssetGroupId = fixedAssetGroupId,
            //                        Quantity = 1,
            //                        PerUnitCost = cost
            //                    };

            //                    await _fixedAssetRepository.SaveAsync(fixedAsset);
            //                }
            //            }
            //            else
            //            {
            //                var fixedAsset = new FixedAsset
            //                {
            //                    CompanyId = shipmentQC.CompanyId.Value,
            //                    FixedAssetName = product.ProductDescription,
            //                    AssetGroupId = fixedAssetGroupId,
            //                    Quantity = quantity,
            //                    PerUnitCost = cost
            //                };

            //                await _fixedAssetRepository.SaveAsync(fixedAsset);
            //            }
            //        }
            //        else
            //        {
            //            var warehouseProduct = from wp in _context.WarehouseProducts
            //                                   where wp.WarehouseId == grnLineDetail.WarehouseId
            //                                    && wp.ProductId == grnLine.ProductId
            //                                    && wp.UnitCost == cost
            //                                    && wp.UnitOfMeasureId == grnLine.BaseUnitOfMeasureId
            //                                   select wp;

            //            if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
            //            {
            //                warehouseProduct = from wp in warehouseProduct
            //                                   where wp.BatchNumber == grnLineDetail.BatchNumber
            //                                   select wp;
            //            }
            //            else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
            //            {
            //                warehouseProduct = from wp in warehouseProduct
            //                                   where wp.SerialNumber == grnLineDetail.SerialNumber
            //                                   select wp;

            //                var warehouseProducts = await _context.WarehouseProducts.Where(p => p.CompanyId == shipmentQC.CompanyId && p.SerialNumber == grnLineDetail.SerialNumber).ToListAsync();
            //                if (warehouseProducts.Count > 0)
            //                    throw new Exception("Serial number already used in stock - " + grnLineDetail.SerialNumber);
            //            }

            //            var whProduct = await warehouseProduct.SingleOrDefaultAsync();
            //            if (whProduct != null)
            //            {
            //                whProduct.OnHandQuantity += qty;
            //                whProduct.PhysicalQuantity += qty;
            //                whProduct.ProductExpiryDate = shipmentQCLine.ProductExpiryDate;
            //                whProduct.ModifiedUserId = shipmentQC.ModifiedUserId;
            //            }
            //            else
            //            {
            //                whProduct = new WarehouseProduct
            //                {
            //                    CompanyId = shipmentQC.CompanyId,
            //                    WarehouseId = grnLineDetail.WarehouseId.Value,
            //                    ProductId = grnLine.ProductId.Value,
            //                    LotNumber = grnLineDetail.LotNumber,
            //                    BatchNumber = grnLineDetail.BatchNumber,
            //                    SerialNumber = grnLineDetail.SerialNumber,
            //                    UnitCost = cost,
            //                    UnitOfMeasureId = grnLine.BaseUnitOfMeasureId.Value,
            //                    AllocatedQuantity = 0,
            //                    OnHandQuantity = qty,
            //                    PhysicalQuantity = qty,
            //                    ProductExpiryDate = shipmentQCLine.ProductExpiryDate,
            //                    WarrantyDate = grnLineDetail.WarrantyDate,
            //                    CreationDate = DateTime.Now,
            //                    ModifiedUserId = shipmentQC.ModifiedUserId
            //                };

            //                _context.WarehouseProducts.Add(whProduct);
            //            }

            //            if (whProduct.OnHandQuantity < 0)
            //                throw new Exception("Stock cannot be minus");

            //            #region Insert stock transaction to TxnLineHistory
            //            var txnLineHistory = new TxnLineHistory
            //            {
            //                CompanyId = whProduct.CompanyId,
            //                RefDocId = shipmentQC.ShipmentQualityControlId,
            //                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ShipmentQC,
            //                RefDocNumber = shipmentQC.DocNumber,
            //                SrcWarehouseId = whProduct.WarehouseId,
            //                ProductId = whProduct.ProductId,
            //                LotNumber = whProduct.LotNumber,
            //                BatchNumber = whProduct.BatchNumber,
            //                SerialNumber = whProduct.SerialNumber,
            //                UnitCost = whProduct.UnitCost,
            //                UnitOfMeasureId = whProduct.UnitOfMeasureId,
            //                Quantity = qty,
            //                CreatedUserId = shipmentQC.ModifiedUserId,
            //                CreationDate = DateTime.Now
            //            };

            //            await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
            //            #endregion

            //            updatedGRNLines.Add(grnLine);
            //        }
            //    }
            //    #endregion
            //}

            //await ReCalculateApportinedChargesAsync(grn, updatedGRNLines);
            #endregion

            await _context.SaveChangesAsync();

            await _context.Database.ExecuteSqlRawAsync($"EXEC UpdateGRNValues @GoodsReceiveNoteId={grn.GoodsReceiveNoteId}");
        }

        public async Task CancelAsync(int id, int modifiedUserId)
        {
            var record = await _context.ShipmentQualityControls.FirstAsync(c => c.ShipmentQualityControlId == id);

            record.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _context.Database.ExecuteSqlRawAsync($"DELETE FROM inv.WarehouseProducts WHERE RefDocNumber = '{record.DocNumber}'");

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                        , Domain.Entities.Common.AuditLog.CANCEL
                        , record.CompanyId.Value
                        , record.ModifiedUserId.Value);
        }

        public async Task ReverseAsync(int id, int modifiedUserId)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var generalLedgerLine = new Model.GeneralLedgerLine();
            var oldGeneralLedgerLine = new Model.GeneralLedgerLine();

            var record = await _context.ShipmentQualityControls.Include(p => p.GoodsReceiveNote).Include(p => p.ShipmentQualityControlLines).FirstAsync(c => c.ShipmentQualityControlId == id);

            if (record.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Reversed)
                return;

            
            decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.BalanceAmount), 2);
            decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.BalanceAmount), 2);

            if (creditTotal != debitTotal)
                throw new Exception("Payments Already Processed.");

            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            #region Shipment QC ----------

            record.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Reversed;
            record.SubmittedDate = null;
            record.ModifiedUserId = modifiedUserId;

            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    oldGeneralLedgerLine = new Model.GeneralLedgerLine();
                    oldGeneralLedgerLine = li;
                    oldGeneralLedgerLine.BalanceAmount = 0;
                    oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                    generalLedgerLine = new Model.GeneralLedgerLine();
                    generalLedgerLine.CompanyId = record.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.DepartmentId = li.DepartmentId;
                    generalLedgerLine.Date = record.DocDate;
                    generalLedgerLine.ModifiedUserId = modifiedUserId;
                    generalLedgerLine.SupplierId = record.SupplierId;
                    generalLedgerLine.CustomerId = record.CustomerId;
                    generalLedgerLine.LinkTxnId = record.ShipmentQualityControlId;
                    generalLedgerLine.LinkTxnDocNumber = record.DocNumber;
                    generalLedgerLine.LinkTxnDocType = (byte)DocumentType.ShipmentQCReversal;
                    generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                    generalLedgerLine.CurrencyId = record.GoodsReceiveNote.CurrencyId;
                    generalLedgerLine.ExchangeRate = record.GoodsReceiveNote.ExchangeRate;
                    generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                    generalLedgerLine.OriginalAmount = li.OriginalAmount;
                    generalLedgerLine.BalanceAmount = li.OriginalAmount;
                    generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                    generalLedgerLine.TypeEnum = li.TypeEnum;
                    newGeneralLedgerLines.Add(generalLedgerLine);
                });

                creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

            }

            #endregion

            #region shipmentQCReturn --------------

            var shipmentQCReturns = await _context.ShipmentQualityControlReturns.Where(p => p.ShipmentQualityControlId == id).ToListAsync();

            foreach (var shipmentQCReturn in shipmentQCReturns)
            {               
                shipmentQCReturn.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControlReturn.Status.Reversed;
                shipmentQCReturn.SubmittedDate = null;
                shipmentQCReturn.ModifiedUserId = modifiedUserId;

                generalLedgerLines = new List<Model.GeneralLedgerLine>();

                oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
                newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
                if (generalLedgerLines.Count > 0)
                {
                    generalLedgerLines.ForEach(li =>
                    {
                        oldGeneralLedgerLine = new Model.GeneralLedgerLine();
                        oldGeneralLedgerLine = li;
                        oldGeneralLedgerLine.BalanceAmount = 0;
                        oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                        generalLedgerLine = new Model.GeneralLedgerLine();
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

                    creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                    debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                    if (creditTotal != debitTotal)
                        throw new Exception("Unbalanced Ledger.");

                }

                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(shipmentQCReturn.DocNumber
                    , Domain.Entities.Administration.Module.DocumentType.ShipmentQCReturn
                    , Domain.Entities.Common.AuditLog.REVERSED
                    , record.CompanyId.Value
                    , modifiedUserId);
                
            }
            #endregion

            var shipmentQCLines = record.ShipmentQualityControlLines;
            foreach (var shipmentQCLine in shipmentQCLines)
            {
                var productUOM = await _productUnitOfMeasuresRepository.GetAsync(shipmentQCLine.ProductId.Value, (int)(shipmentQCLine.DocUnitOfMeasureId ?? shipmentQCLine.BaseUnitOfMeasureId));

                #region Reduce Stock
                if (shipmentQCLine.Quantity > shipmentQCLine.RejectedQuantity)
                {
                    var grnLineDetail = await _context.GoodsReceiveNoteLineDetails
                                    .Include(p => p.GoodsReceiveNoteLine.Product).FirstAsync(p => p.GoodsReceiveNoteLineDetailId == shipmentQCLine.GoodsReceiveNoteLineDetailId);

                    var grnLine = grnLineDetail.GoodsReceiveNoteLine;
                    var product = grnLine.Product;
                    var quantity = shipmentQCLine.Quantity - shipmentQCLine.RejectedQuantity;

                    var cost = grnLine.Price * (record.GoodsReceiveNote.ExchangeRate ?? 1) / productUOM.Conversion.Value;

                    int qty = Convert.ToInt32(quantity * productUOM.Conversion);

                    var warehouseProduct = from wp in _context.WarehouseProducts
                                           where wp.WarehouseId == grnLineDetail.WarehouseId
                                            && wp.ProductId == grnLine.ProductId
                                            && wp.UnitCost == cost
                                            && wp.UnitOfMeasureId == product.DefaultUnitOfMeasureId
                                           select wp;

                    if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                    {
                        warehouseProduct = from wp in warehouseProduct
                                           where wp.BatchNumber == grnLineDetail.BatchNumber
                                           select wp;
                    }
                    else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                    {
                        warehouseProduct = from wp in warehouseProduct
                                           where wp.SerialNumber == grnLineDetail.SerialNumber
                                           select wp;
                    }

                    var whProduct = await warehouseProduct.SingleOrDefaultAsync();
                    

                    if (whProduct == null || whProduct.OnHandQuantity < qty)
                        throw new Exception($"Not enough stock for {product.ProductDescription}");

                    if (whProduct != null)
                    {
                        whProduct.OnHandQuantity -= qty;
                        whProduct.PhysicalQuantity -= qty;
                        whProduct.ModifiedUserId = modifiedUserId;

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = whProduct.CompanyId,
                            RefDocId = record.ShipmentQualityControlId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ShipmentQCReversal,
                            RefDocNumber = record.DocNumber,
                            SrcWarehouseId = whProduct.WarehouseId,
                            ProductId = whProduct.ProductId,
                            LotNumber = whProduct.LotNumber,
                            BatchNumber = whProduct.BatchNumber,
                            SerialNumber = whProduct.SerialNumber,
                            UnitCost = whProduct.UnitCost,
                            UnitOfMeasureId = whProduct.UnitOfMeasureId,
                            Quantity = -qty,
                            CreatedUserId = modifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion
                    }
                }
                #endregion
            }

            #region GRN ----------
            var grn = await _context.GoodsReceiveNotes.FindAsync(record.GoodsReceiveNoteId);
            grn.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New;
            grn.SubmittedDate = null;
            grn.ModifiedUserId = modifiedUserId;

            generalLedgerLines = new List<Model.GeneralLedgerLine>();

            oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    oldGeneralLedgerLine = new Model.GeneralLedgerLine();
                    oldGeneralLedgerLine = li;
                    oldGeneralLedgerLine.BalanceAmount = 0;
                    oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                    generalLedgerLine = new Model.GeneralLedgerLine();
                    generalLedgerLine.CompanyId = grn.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.Date = grn.DocDate;
                    generalLedgerLine.ModifiedUserId = modifiedUserId;
                    generalLedgerLine.DepartmentId = li.DepartmentId;
                    generalLedgerLine.SupplierId = grn.SupplierId;
                    generalLedgerLine.CustomerId = grn.CustomerId;
                    generalLedgerLine.LinkTxnId = grn.GoodsReceiveNoteId;
                    generalLedgerLine.LinkTxnDocNumber = grn.DocNumber;
                    generalLedgerLine.LinkTxnDocType = (byte)DocumentType.GRNReversal;
                    generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                    generalLedgerLine.CurrencyId = grn.CurrencyId;
                    generalLedgerLine.ExchangeRate = grn.ExchangeRate;
                    generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                    generalLedgerLine.OriginalAmount = li.OriginalAmount;
                    generalLedgerLine.BalanceAmount = li.OriginalAmount;
                    generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                    generalLedgerLine.TypeEnum = li.TypeEnum;
                    newGeneralLedgerLines.Add(generalLedgerLine);
                });

                creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

            }

            #endregion

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                        , Domain.Entities.Common.AuditLog.REVERSED
                        , record.CompanyId.Value
                        , modifiedUserId);

            transaction.Complete();
        }

        public async Task ReverseForCostingAsync(int id, int modifiedUserId)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var generalLedgerLine = new Model.GeneralLedgerLine();
            var oldGeneralLedgerLine = new Model.GeneralLedgerLine();

            var record = await _context.ShipmentQualityControls
                                .Include(p => p.ShipmentQualityControlLines)
                                .Include(p => p.GoodsReceiveNote)
                                .FirstAsync(c => c.ShipmentQualityControlId == id);

            if (record.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Reversed)
                return;


            Model.ShipmentCost shipmentCost = await _context.ShipmentCosts.FirstOrDefaultAsync(p => p.ShipmentQualityControlId == id && p.StatusEnum != (byte)Domain.Entities.Inventory.ShipmentCost.Status.Cancelled
                                                && p.StatusEnum != (byte)Domain.Entities.Inventory.ShipmentCost.Status.Reversed);

            if (shipmentCost != default)
                throw new Exception("Shipment Costing Already Created.");

            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            #region Shipment QC ----------

            record.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Reversed;
            record.SubmittedDate = null;
            record.ModifiedUserId = modifiedUserId;

            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    oldGeneralLedgerLine = new Model.GeneralLedgerLine();
                    oldGeneralLedgerLine = li;
                    oldGeneralLedgerLine.BalanceAmount = 0;
                    oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                    generalLedgerLine = new Model.GeneralLedgerLine();
                    generalLedgerLine.CompanyId = record.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.DepartmentId = li.DepartmentId;
                    generalLedgerLine.Date = record.DocDate;
                    generalLedgerLine.ModifiedUserId = modifiedUserId;
                    generalLedgerLine.SupplierId = record.SupplierId;
                    generalLedgerLine.CustomerId = record.CustomerId;
                    generalLedgerLine.LinkTxnId = record.ShipmentQualityControlId;
                    generalLedgerLine.LinkTxnDocNumber = record.DocNumber;
                    generalLedgerLine.LinkTxnDocType = (byte)DocumentType.ShipmentQCReversal;
                    generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                    generalLedgerLine.CurrencyId = record.GoodsReceiveNote.CurrencyId;
                    generalLedgerLine.ExchangeRate = record.GoodsReceiveNote.ExchangeRate;
                    generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                    generalLedgerLine.OriginalAmount = li.OriginalAmount;
                    generalLedgerLine.BalanceAmount = li.OriginalAmount;
                    generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                    generalLedgerLine.TypeEnum = li.TypeEnum;
                    newGeneralLedgerLines.Add(generalLedgerLine);
                });

                var creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                var debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

            }
            await _context.SaveChangesAsync();
            #endregion

            #region shipmentQCReturn --------------

            var shipmentQCReturns = await _context.ShipmentQualityControlReturns.Where(p => p.ShipmentQualityControlId == id).ToListAsync();

            foreach (var shipmentQCReturn in shipmentQCReturns)
            {
                shipmentQCReturn.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControlReturn.Status.Reversed;
                shipmentQCReturn.SubmittedDate = null;
                shipmentQCReturn.ModifiedUserId = modifiedUserId;

                generalLedgerLines = new List<Model.GeneralLedgerLine>();

                oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
                newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
                if (generalLedgerLines.Count > 0)
                {
                    generalLedgerLines.ForEach(li =>
                    {
                        oldGeneralLedgerLine = new Model.GeneralLedgerLine();
                        oldGeneralLedgerLine = li;
                        oldGeneralLedgerLine.BalanceAmount = 0;
                        oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                        generalLedgerLine = new Model.GeneralLedgerLine();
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

                    var creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                    var debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                    if (creditTotal != debitTotal)
                        throw new Exception("Unbalanced Ledger.");

                }

                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(shipmentQCReturn.DocNumber
                    , Domain.Entities.Administration.Module.DocumentType.ShipmentQCReturn
                    , Domain.Entities.Common.AuditLog.REVERSED
                    , record.CompanyId.Value
                    , modifiedUserId);

            }
            #endregion

            var shipmentQCLines = record.ShipmentQualityControlLines;

            var shipmentQCWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.WarehouseCode == "SQCW" && p.CompanyId == record.CompanyId);
            if (shipmentQCWarehouse == null)
                throw new Exception("Shipment QC warehouse not found.");

            await _context.Database.ExecuteSqlRawAsync($"DELETE FROM inv.WarehouseProducts WHERE RefDocNumber = '{record.DocNumber}' AND WarehouseId = {shipmentQCWarehouse.WarehouseId}");

            #region GRN ----------
            var grn = await _context.GoodsReceiveNotes.Include(p => p.GoodsReceiveNoteLines).FirstAsync(p => p.GoodsReceiveNoteId == record.GoodsReceiveNoteId);
            grn.StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New;
            grn.SubmittedDate = null;
            grn.ModifiedUserId = modifiedUserId;

            foreach (var line in grn.GoodsReceiveNoteLines)
            {
                line.QcpassedQuantity = 0;
                if (grn.PurchaseOrderId.HasValue)
                {
                    PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge = await _purchaseOrderAdditionalChargeRepository.GetByPuchaseOrderAsync(grn.PurchaseOrderId.Value);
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

            await _context.SaveChangesAsync();
            await _context.Database.ExecuteSqlRawAsync($"EXEC UpdateGRNValues @GoodsReceiveNoteId={grn.GoodsReceiveNoteId}");


            generalLedgerLines = new List<Model.GeneralLedgerLine>();

            oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    oldGeneralLedgerLine = new Model.GeneralLedgerLine();
                    oldGeneralLedgerLine = li;
                    oldGeneralLedgerLine.BalanceAmount = 0;
                    oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                    generalLedgerLine = new Model.GeneralLedgerLine();
                    generalLedgerLine.CompanyId = grn.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.Date = grn.DocDate;
                    generalLedgerLine.ModifiedUserId = modifiedUserId;
                    generalLedgerLine.DepartmentId = li.DepartmentId;
                    generalLedgerLine.SupplierId = grn.SupplierId;
                    generalLedgerLine.CustomerId = grn.CustomerId;
                    generalLedgerLine.LinkTxnId = grn.GoodsReceiveNoteId;
                    generalLedgerLine.LinkTxnDocNumber = grn.DocNumber;
                    generalLedgerLine.LinkTxnDocType = (byte)DocumentType.GRNReversal;
                    generalLedgerLine.IsCr = li.IsCr == true ? false : true;
                    generalLedgerLine.CurrencyId = grn.CurrencyId;
                    generalLedgerLine.ExchangeRate = grn.ExchangeRate;
                    generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                    generalLedgerLine.OriginalAmount = li.OriginalAmount;
                    generalLedgerLine.BalanceAmount = li.OriginalAmount;
                    generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                    generalLedgerLine.TypeEnum = li.TypeEnum;
                    newGeneralLedgerLines.Add(generalLedgerLine);
                });

                var creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                var debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

            }

            #endregion

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                        , Domain.Entities.Common.AuditLog.REVERSED
                        , record.CompanyId.Value
                        , modifiedUserId);

            transaction.Complete();
        }

        public async Task<ShipmentQualityControl> GetByIdToConvertAsync(int shipmentQualityControlId)
        {
            return await _context.ShipmentQualityControls.Include(p => p.GoodsReceiveNote.GoodsReceiveNoteLines)
                                                         .Include(sqc => sqc.ShipmentQualityControlLines)
                                                         .Include(sqc => sqc.Supplier)
                                                            .ThenInclude(s => s.CreditPeriod)
                                                         .Include(sqc => sqc.Customer)
                                                            .ThenInclude(c => c.CreditPeriod)
                                                         .FirstAsync(sqc => sqc.ShipmentQualityControlId == shipmentQualityControlId);
        }

        public async Task ConvertAsync(ShipmentQualityControl shipmentQualityControl)
        {
            try
            {
                var entry = _context.Entry(shipmentQualityControl);
                entry.Property(p => p.StatusEnum).IsModified = true;
                entry.Property(p => p.ModifiedUserId).IsModified = true;
                entry.Property(p => p.GoodsReceiveNoteId).IsModified = false;

                _context.ShipmentQualityControls.Attach(shipmentQualityControl);

                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(shipmentQualityControl.DocNumber
                          , Domain.Entities.Administration.Module.DocumentType.ShipmentQC
                          , Domain.Entities.Common.AuditLog.CONVERT
                          , shipmentQualityControl.CompanyId.Value
                          , shipmentQualityControl.ModifiedUserId.Value);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task SubmitForCostingAsync(int id, int userId)
        {
            var shipmentQualityControl = await _context.ShipmentQualityControls.FindAsync(id);
            shipmentQualityControl.StatusEnum = (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.SubmittedForCosting;
            shipmentQualityControl.SubmittedDate = DateTime.Now;
            shipmentQualityControl.ModifiedUserId = userId;

            var shipmentQCWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == shipmentQualityControl.CompanyId
                                            && p.WarehouseCode == "SQCW"
                                            && p.TypeEnum == (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual);

            var shipmentCostWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == shipmentQualityControl.CompanyId
                                            && p.WarehouseCode == "SCOW"
                                            && p.TypeEnum == (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.Virtual);

            var shipmentCost = _context.ShipmentCosts.FirstOrDefault(p => p.ShipmentQualityControlId == shipmentQualityControl.ShipmentQualityControlId);

            if (shipmentCost != null)
            {
                string cmdTxt = $"UPDATE inv.WarehouseProducts SET WarehouseId = {shipmentCostWarehouse.WarehouseId}, RefDocNumber = '{shipmentCost.DocNumber}', CreationDate = GETDATE() WHERE RefDocNumber = '{shipmentQualityControl.DocNumber}'";
                await _context.Database.ExecuteSqlRawAsync(cmdTxt);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<ShipmentQualityControl> GetByDocNumberAsync(int companyId, string docNumber)
        {
            return await _context.ShipmentQualityControls.Include(sqc => sqc.GoodsReceiveNote).FirstOrDefaultAsync(sqc => sqc.DocNumber == docNumber
                                                                                                                       && sqc.CompanyId == companyId);
        }

        public async Task<IEnumerable<ShipmentQualityControl>> GetByIds(IEnumerable<int> ids)
        {
            return await _context.ShipmentQualityControls.Where(sqc => ids.Contains(sqc.ShipmentQualityControlId))
                                                         .Include(sqc => sqc.GoodsReceiveNote)
                                                         .AsNoTracking()
                                                         .ToListAsync();
        }

        public async Task<IEnumerable<ShipmentQualityControl>> GetBySalesReturnDocNumbersAsync(IEnumerable<string> docNumbers, int companyId)
        {
            return await _context.ShipmentQualityControls.Where(sqc => docNumbers.Contains(sqc.GoodsReceiveNote.RefDocNumber) 
                                                                    && sqc.GoodsReceiveNote.RefDocTypeEnum == (byte)DocumentType.SalesReturn
                                                                    && sqc.GoodsReceiveNote.CompanyId == companyId
                                                                    && (sqc.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.Submitted
                                                                        || sqc.StatusEnum == (byte)Domain.Entities.Inventory.ShipmentQualityControl.Status.SubmittedForCosting))
                                                         .Include(sqc => sqc.GoodsReceiveNote)
                                                         .AsNoTracking()
                                                         .ToListAsync();
        }

        public async Task<IEnumerable<ShipmentQualityControl>> GetByGRNIdsAsync(IEnumerable<int?> grnIds)
        {
            return await _context.ShipmentQualityControls.Where(sqc => grnIds.Contains(sqc.GoodsReceiveNoteId))
                                                         .AsNoTracking()
                                                         .ToListAsync();
        }

        private async Task ReCalculateApportinedChargesAsync(GoodsReceiveNote grn, List<GoodsReceiveNoteLine> updatedLines)
        {
            if (grn.PurchaseOrderId.HasValue && updatedLines.Count > 0)
            {
                PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge = await _purchaseOrderAdditionalChargeRepository.GetByPuchaseOrderAsync(grn.PurchaseOrderId.Value);
                decimal qcPassedQuantityTotal = updatedLines.Sum(li => li.QcpassedQuantity ?? 0);


                if (purchaseOrderAdditionalCharge != null && purchaseOrderAdditionalCharge.TotalAllocatedCharges > 0 && qcPassedQuantityTotal > 0)
                {
                    decimal apportion = purchaseOrderAdditionalCharge.TotalAllocatedCharges.Value / qcPassedQuantityTotal;

                    updatedLines.ForEach(li =>
                    {
                        decimal apportionedValue = apportion * li.QcpassedQuantity.Value;

                        li.NetValue += apportionedValue;
                        li.ApportionedValue = apportionedValue;
                    });
                }
            }
        }
    }
}
