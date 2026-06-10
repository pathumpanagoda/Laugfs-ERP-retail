using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IHOReturnStockTransferLineRepository
    {
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine>> LoadProducts(int consignmentStockTransferId);
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnPurchaseOrderLines>> LoadPOLines(int consignmentStockTransferId);
        Task SaveAsync(IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine> stockTransferLines, int stockTransferId);
        Task<IEnumerable<HoreturnStockTransferLine>> GetAsync(int stockTransferId, int companyId);
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId);
        Task<IEnumerable<Domain.Entities.Inventory.StockAllocationLine>> GetForStockAllocationAsync(int companyId);
        Task<IEnumerable<HoreturnStockTransferDetail>> GetByStockTransferLineIdsAsync(IEnumerable<int> stockTansferLineIds);

    }
}
