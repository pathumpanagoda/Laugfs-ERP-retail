using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
   public interface IStockTransferLineRepository
    {
        Task SaveAsync(IEnumerable<Domain.Entities.Inventory.StockTransferLine> stockTransferLines,int stockTransferId);
        Task<IEnumerable<StockTransferLine>> GetAsync(int stockTransferId, int companyId);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferLine>> LoadProducts(int stockTransferId);
        Task<IEnumerable<Domain.Entities.Inventory.StockAllocationLine>> GetForStockAllocationAsync(int companyId);
    }
}
