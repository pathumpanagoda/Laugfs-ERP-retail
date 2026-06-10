using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockTransferReceiptService
    {
        Task<StockTransferReceipt> FindByIdAsync(int id);
        Task<IEnumerable<StockTransferReceipt>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(StockTransferReceipt stockTransferReceipt);  
        Task CancelAsync(int stockTransferReceiptId, int modifiedUserId);
        Task SubmitAsync(int stockTransferReceiptId, int modifiedUserId);    
    }
}
