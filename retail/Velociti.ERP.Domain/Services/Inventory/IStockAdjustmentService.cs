using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockAdjustmentService
    {
        Task<StockAdjustment> FindByIdAsync(int id);
        Task<IEnumerable<StockAdjustment>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(StockAdjustment stockAdjustment);  
        Task CancelAsync(int stockAdjustmentId, int modifiedUserId);
        Task SubmitAsync(int stockAdjustmentId, int modifiedUserId);
        Task SendForApprovalAsync(int stockAdjustmentId, int companyId, int userId);
        Task<IEnumerable<StockAdjustment>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(StockAdjustment stockAdjustment);
    }
}
