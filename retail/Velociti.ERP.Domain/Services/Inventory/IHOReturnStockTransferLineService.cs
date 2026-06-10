using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IHOReturnStockTransferLineService
    {
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine>> LoadProducts(int consignmentStockTransferId);
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnPurchaseOrderLines>> LoadPOLines(int consignmentStockTransferId);
        Task SaveAsync(IEnumerable<HOReturnStockTransferLine> stockTransferLines, int stockTransferId);
        Task<IEnumerable<HOReturnStockTransferLine>> GetAsync(int stockTransferId, int companyId);
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId);

    }
}
