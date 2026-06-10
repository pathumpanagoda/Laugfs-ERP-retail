using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockTransferReceiptsRepository  
    {
        Task<StockTransferReceipt> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferReceipt>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(StockTransferReceipt stockTransferReceipt);  
        Task CancelAsync(int stockTransferReceiptId, int modifiedUserId);  
        Task SubmitAsync(StockTransferReceipt stockTransferReceipt);      
    }
   
}
