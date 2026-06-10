using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IConsignmentStockTransferLineRepository
    {
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferLine>> LoadProducts(int consignmentStockTransferId);
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentPurchaseOrderLines>> LoadPOLines(int consignmentStockTransferId);
        Task SaveAsync(IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferLine> stockTransferLines, int stockTransferId);
        Task<IEnumerable<ConsignmentStockTransferLine>> GetAsync(int stockTransferId, int companyId);
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId);
        Task<IEnumerable<Domain.Entities.Inventory.StockAllocationLine>> GetForStockAllocationAsync(int companyId);
        Task<IEnumerable<ConsignmentStockTransferDetail>> GetByStockTransferLineIdsAsync(IEnumerable<int> stockTansferLineIds);

    }
}
