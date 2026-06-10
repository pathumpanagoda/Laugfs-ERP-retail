using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockAdjustmentLinesRepository
    {
        Task<IEnumerable<StockAdjustmentLine>> GetAsync(int stockAdjustmentId);  
        Task SaveAsync(StockAdjustmentLine stockAdjustmentLine);    
        Task DeleteAsync(int id);
    }
}
