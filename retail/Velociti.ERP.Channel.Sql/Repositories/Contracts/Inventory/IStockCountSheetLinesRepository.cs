using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockCountSheetLinesRepository
    {
        Task<IEnumerable<StockCountSheetLine>> GetLastSubmittedStockAsync(int warehouseId, int companyId);
        Task<IList<StockCountSheetLine>> GetStockCountSheetLinesByStockCountSheetIdAsync(int stockCountSheetId);
    }
}
