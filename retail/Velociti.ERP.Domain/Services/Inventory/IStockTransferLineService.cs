using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockTransferLineService
    {
        Task SaveAsync(IEnumerable<StockTransferLine> stockTransferLines, int stockTransferId);
        Task<IEnumerable<StockTransferLine>> GetAsync(int stockTransferId, int companyId);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferLine>> LoadProducts(int stockTransferId);
    }
}
