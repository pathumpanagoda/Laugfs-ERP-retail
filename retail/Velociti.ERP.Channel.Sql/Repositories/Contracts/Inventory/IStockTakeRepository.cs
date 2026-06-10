using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockTakeRepository  
    {
        Task<StockTake> GetByIdWithLinesAsync(int stockTakeId);
        Task<IEnumerable<Domain.Entities.Inventory.StockTake>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<WarehouseProduct>> GetAllWarehouseProductsAsync(int warehouseId);
        Task SaveAsync(int companyId, int warehouseId, int modifiedUserId);
        Task CancelAsync(int stockTakeId, int modifiedUserId);
        Task SubmitAsync(StockTake stockTake);
        Task SendForApprovalAsync(int stockTakeId, int companyId, int userId);
        Task<IEnumerable<Domain.Entities.Inventory.StockTake>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId);
    }
}
