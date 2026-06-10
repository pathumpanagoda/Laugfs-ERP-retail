using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class StockAllocationsRepository : IStockAllocationsRepository
    {
        private readonly MarangoniERPContext _context;

        public StockAllocationsRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task AllocateStockAsync(StockAllocation stockAllocation)
        {
            var stockAllocations = new List<StockAllocation>() { stockAllocation };
            await DeallocateStockAsync(stockAllocations);

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            //var saLines = _context.StockAllocations.Where(p => p.TxnLineId == stockAllocation.TxnLineId && p.DocTypeEnum == stockAllocation.DocTypeEnum);

            //foreach (var line in saLines)
            //{
            //    var warehouseProduct = await _context.WarehouseProducts.FindAsync(line.WarehouseProductId);
            //    warehouseProduct.AllocatedQuantity -= line.AllocatedQuantity;
            //    warehouseProduct.OnHandQuantity += line.AllocatedQuantity;
            //    warehouseProduct.ModifiedUserId = stockAllocation.ModifiedUserId;
            //}

            //_context.StockAllocations.RemoveRange(saLines);

            var saLines = await _context.StockAllocations.Where(p => p.TxnLineId == stockAllocation.TxnLineId && p.DocTypeEnum == stockAllocation.DocTypeEnum).ToListAsync();
            var alreadyAllocatedQty = saLines.Sum(p => p.AllocatedQuantity);

            var warehouseProducts = _context.WarehouseProducts.Where(p => p.WarehouseId == stockAllocation.WarehouseId 
                                        && p.ProductId == stockAllocation.ProductId
                                        && p.OnHandQuantity > 0);

            if (warehouseProducts.Count() == 0)
                throw new Exception("Not enough stock to allocate.");

            long? balanceQty = stockAllocation.AllocatedQuantity - alreadyAllocatedQty;
            foreach(var warehouseProduct in warehouseProducts)
            {
                var allocation = await _context.StockAllocations.FirstOrDefaultAsync(p => p.WarehouseId == stockAllocation.WarehouseId
                                    && p.WarehouseProductId == warehouseProduct.WarehouseProductId
                                    && p.TxnLineId == stockAllocation.TxnLineId
                                    && p.ProductId == stockAllocation.ProductId);

                if(allocation == null)
                {
                    allocation = new StockAllocation
                    {
                        CompanyId = stockAllocation.CompanyId,
                        WarehouseId = stockAllocation.WarehouseId,
                        WarehouseProductId = warehouseProduct.WarehouseProductId,
                        TxnLineId = stockAllocation.TxnLineId,
                        DocTypeEnum = stockAllocation.DocTypeEnum,
                        ProductId = stockAllocation.ProductId,
                        OnHandQuantity = Convert.ToInt32(warehouseProduct.OnHandQuantity),
                        CreatedUserId = stockAllocation.ModifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    _context.StockAllocations.Add(allocation);
                }
                
                if (warehouseProduct.OnHandQuantity > balanceQty)
                {
                    allocation.AllocatedQuantity = balanceQty;
                    warehouseProduct.AllocatedQuantity += balanceQty;
                    warehouseProduct.OnHandQuantity -= balanceQty;
                    balanceQty = 0;
                }
                else
                {
                    balanceQty = balanceQty - warehouseProduct.OnHandQuantity;

                    allocation.AllocatedQuantity = warehouseProduct.OnHandQuantity;
                    warehouseProduct.AllocatedQuantity += warehouseProduct.OnHandQuantity;
                    warehouseProduct.OnHandQuantity = 0;
                }

                if (warehouseProduct.OnHandQuantity < 0)
                    throw new Exception("Stock cannot be minus");

                if (balanceQty == 0)
                    break;
            }

            //if (txnLineQty > 0)
            //    throw new Exception("Not enough stock to allocate.");

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }

        public async Task DeallocateStockAsync(List<StockAllocation> stockAllocations)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach(var stockAllocation in stockAllocations)
            {
                var saLines = await _context.StockAllocations.Where(p => p.TxnLineId == stockAllocation.TxnLineId && p.DocTypeEnum == stockAllocation.DocTypeEnum).ToListAsync();

                foreach(var line in saLines)
                {
                    var warehouseProduct = await _context.WarehouseProducts.FindAsync(line.WarehouseProductId);
                    warehouseProduct.AllocatedQuantity -= line.AllocatedQuantity;
                    warehouseProduct.OnHandQuantity += line.AllocatedQuantity;
                    warehouseProduct.ModifiedUserId = stockAllocation.ModifiedUserId;
                }

                _context.StockAllocations.RemoveRange(saLines);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }
    }
}
