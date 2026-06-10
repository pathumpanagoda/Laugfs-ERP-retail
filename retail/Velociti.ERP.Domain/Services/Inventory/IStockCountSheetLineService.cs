using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockCountSheetLineService
    {
        Task<IEnumerable<StockCountSheetLine>> GetLinesGridInformation(int warehouseId, int companyId, int priceListId, int stockCountSheetId);
    }
}
