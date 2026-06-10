using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IConsignmentStockTransferLineService
    {
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferLine>> LoadProducts(int consignmentStockTransferId);
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentPurchaseOrderLines>> LoadPOLines(int consignmentStockTransferId);
        Task SaveAsync(IEnumerable<ConsignmentStockTransferLine> stockTransferLines, int stockTransferId);
        Task<IEnumerable<ConsignmentStockTransferLine>> GetAsync(int stockTransferId, int companyId);
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId);

    }
}
