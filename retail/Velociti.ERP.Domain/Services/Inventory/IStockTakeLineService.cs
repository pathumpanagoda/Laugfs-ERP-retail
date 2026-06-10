using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockTakeLineService  
    {
        Task<IEnumerable<StockTakeLine>> GetAsync(int stockTakeLineId, int companyId);
    }
}
