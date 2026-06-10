using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockTakeService  
    {
        Task<IEnumerable<StockTake>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(int companyId, int warehouseId, int modifiedUserId);
        Task SubmitAsync(int stockTakeId, int modifiedUserId);
        Task CancelAsync(int stockTakeId, int modifiedUserId);
        Task SendForApprovalAsync(int stockTakeId, int companyId, int userId);
        Task<IEnumerable<StockTake>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(StockTake stockTake);
    }
}
