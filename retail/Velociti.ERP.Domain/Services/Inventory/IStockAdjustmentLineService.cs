using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockAdjustmentLineService
    {
        Task<IEnumerable<StockAdjustmentLine>> GetAsync(int stockAdjustmentId, int companyId);
        Task<StockAdjustmentLine> AddStockAdjustmentLineAsync(int warehouseProductId, int companyId, int warehouseId, StockAdjustmentLine stockAdjustmentLine);  
    }
}
