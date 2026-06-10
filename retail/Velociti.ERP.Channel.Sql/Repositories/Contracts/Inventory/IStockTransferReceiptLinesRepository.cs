using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockTransferReceiptLinesRepository  
    {
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferReceiptLine>> GetAsync(int stockTransferReceiptId);    
        Task SaveAsync(StockTransferReceiptLine stockTransferReceiptLine);    
        Task DeleteAsync(int id);
    }
}
