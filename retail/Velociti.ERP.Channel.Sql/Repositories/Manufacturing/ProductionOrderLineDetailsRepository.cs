using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class ProductionOrderLineDetailsRepository : IProductionOrderLineDetailsRepository
    {
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly MarangoniERPContext _context;

        public ProductionOrderLineDetailsRepository(MarangoniERPContext context
            , ITxnLineHistoryRepository txnLineHistoryRepository)
        {
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _context = context;
        }

        public async Task<IEnumerable<ProductionOrderLineDetail>> GetProductLinesAsync(int productionOrderLineId)
        {
            var result = await _context.ProductionOrderLineDetails
                                       .Include(p => p.Product)
                                       .Include(p => p.Product.DefaultUnitOfMeasure)
                                       .AsNoTracking()
                                       .Where(p => p.ProductionOrderLineId == productionOrderLineId && p.ProductId != null).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<ProductionOrderLineDetail>> GetOverheadLinesAsync(int productionOrderLineId)
        {
            var result = await _context.ProductionOrderLineDetails
                                       .Include(p => p.OverheadInformation)
                                       .AsNoTracking()
                                       .Where(p => p.ProductionOrderLineId == productionOrderLineId && p.OverheadInformationId != null).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<ProductionOrderLineDetail>> GetByProductionOrderAndMachineAsync(int productionOrderId, int machineId, byte productCategoryEnum)
        {
            var result = await _context.ProductionOrderLineDetails
                                       .Include(p => p.Product)
                                       .Include(p => p.Product.DefaultUnitOfMeasure)
                                       .Include(p => p.ProductionOrderLine)
                                       .AsNoTracking()
                                       .Where(p => p.ProductionOrderLine.ProductionOrderId == productionOrderId 
                                            && p.ProductionOrderLine.MachineId == machineId 
                                            && p.Product.CategoryEnum == productCategoryEnum
                                            && p.ProductId != null).ToListAsync();

            return result;
        }

        //this method is used in both Update Production Order Line Actual End TS01 and Update Production Order Line Actual End TS02 APIs
        //http://203.143.35.22/marangoniERPAPI/api/Manufacturing/ProductionOrderLines/
        //"action": "Update Actual End Date"
        //"action": "Update Actual End Date TS01"
        public async Task<decimal> UpdateBarcodeAndQtyAsync(IEnumerable<ProductionOrderLineDetail> productionOrderLineDetails)
        {
            decimal reducedTotalCost = 0;
            
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            #region Reduce stock of raw materials and semi finished goods from machine warehouse
            foreach (var productionOrderLineDetail in productionOrderLineDetails)
            {
                var productionOrder = await _context.ProductionOrderLines.Include(p => p.ProductionOrder)
                        .Where(p => p.ProductionOrderLineId == productionOrderLineDetail.ProductionOrderLineId)
                        .Select(p => p.ProductionOrder).FirstAsync();
                var machine = await _context.ProductionOrderLines.Include(p => p.Machine).Where(p => p.ProductionOrderLineId == productionOrderLineDetail.ProductionOrderLineId).Select(p => p.Machine).FirstAsync();
                var machineWarehouse = await _context.Warehouses.Where(p => p.CompanyId == machine.CompanyId && p.WarehouseCode == machine.MachineCode).SingleOrDefaultAsync();

                if (machineWarehouse == default)
                    throw new Exception("Machine warehouse not found - " + machine.MachineCode);

                var dbProductionOrderLineDetail = await _context.ProductionOrderLineDetails.SingleOrDefaultAsync(p => p.ProductionOrderLineId == productionOrderLineDetail.ProductionOrderLineId && p.ProductId == productionOrderLineDetail.ProductId);
                var product = await _context.Products.FindAsync(productionOrderLineDetail.ProductId);

                if(dbProductionOrderLineDetail != default)
                    productionOrderLineDetail.ActualQuantity = productionOrderLineDetail.ActualQuantity.HasValue ? productionOrderLineDetail.ActualQuantity.Value : dbProductionOrderLineDetail.Quantity;

                if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.SemiFinishedGoods)
                {
                    //if (String.IsNullOrEmpty(productionOrderLineDetail.Barcode))
                    //    throw new Exception($"Please enter a barcode for {product.ProductDescription}");

                    var warehouseProducts = await _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId && p.ProductId == productionOrderLineDetail.ProductId).OrderBy(p => p.CreationDate).ToListAsync();
                    long reqQty = productionOrderLineDetail.ActualQuantity.Value;

                    long transferQty = 0;
                    foreach (var stockLine in warehouseProducts)
                    {
                        if (stockLine.OnHandQuantity > reqQty)
                        {
                            stockLine.OnHandQuantity -= reqQty;
                            transferQty = reqQty;
                            reqQty = 0;
                        }
                        else
                        {
                            reqQty -= stockLine.OnHandQuantity.Value;
                            transferQty = stockLine.OnHandQuantity.Value;
                            stockLine.OnHandQuantity = 0;

                            _context.Remove(stockLine);
                        }

                        if (stockLine.OnHandQuantity < 0)
                            throw new Exception("Stock cannot be minus");

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = productionOrder.CompanyId,
                            RefDocId = productionOrder.ProductionOrderId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                            RefDocNumber = productionOrder.DocNumber,
                            SrcWarehouseId = stockLine.WarehouseId,
                            ProductId = stockLine.ProductId,
                            LotNumber = stockLine.LotNumber,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            Quantity = -transferQty
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion

                        reducedTotalCost += transferQty * (stockLine.UnitCost ?? 0);

                        if (reqQty == 0)
                            break;
                    }

                    if (reqQty > 0)
                    {
                        throw new Exception("Not enough stock for " + product.ProductDescription);
                    }
                }
                else
                {
                    var warehouseProducts = await _context.WarehouseProducts.Where(p => p.WarehouseId == machineWarehouse.WarehouseId && p.ProductId == productionOrderLineDetail.ProductId).ToListAsync();
                    long reqQty = productionOrderLineDetail.ActualQuantity.Value;

                    long transferQty = 0;
                    foreach (var stockLine in warehouseProducts)
                    {
                        if (stockLine.OnHandQuantity > reqQty)
                        {
                            stockLine.OnHandQuantity -= reqQty;
                            transferQty = reqQty;
                            reqQty = 0;
                        }
                        else
                        {
                            reqQty -= stockLine.OnHandQuantity.Value;
                            transferQty = stockLine.OnHandQuantity.Value;
                            stockLine.OnHandQuantity = 0;

                            _context.Remove(stockLine);
                        }

                        if (stockLine.OnHandQuantity < 0)
                            throw new Exception("Stock cannot be minus");

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = productionOrder.CompanyId,
                            RefDocId = productionOrder.ProductionOrderId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                            RefDocNumber = productionOrder.DocNumber,
                            SrcWarehouseId = stockLine.WarehouseId,
                            ProductId = stockLine.ProductId,
                            LotNumber = stockLine.LotNumber,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            Quantity = -transferQty
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                        #endregion

                        reducedTotalCost += transferQty * (stockLine.UnitCost ?? 0);

                        if (reqQty == 0)
                            break;
                    }
                    if (reqQty > 0)
                    {
                        throw new Exception("Not enough stock for " + product.ProductDescription);
                    }
                }
            } 
            #endregion

            _context.ProductionOrderLineDetails.UpdateRange(productionOrderLineDetails);

            await _context.SaveChangesAsync();
            transactionScope.Complete();

            return reducedTotalCost;
        }
    }
}
