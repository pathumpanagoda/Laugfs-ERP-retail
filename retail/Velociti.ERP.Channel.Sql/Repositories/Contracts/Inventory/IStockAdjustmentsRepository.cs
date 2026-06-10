using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockAdjustmentsRepository  
    {
        Task<StockAdjustment> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Inventory.StockAdjustment>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(StockAdjustment stockAdjustment);  
        Task CancelAsync(int stockAdjustmentId, int modifiedUserId);  
        Task SubmitAsync(StockAdjustment stockAdjustment);
        Task SendForApprovalAsync(int stockAdjustmentId, int companyId, int userId);
        Task<IEnumerable<Domain.Entities.Inventory.StockAdjustment>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId);
    }
   
}
