using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IInternalDispatchService
    {
        Task<IEnumerable<InternalDispatch>> GetAllAsync(int companyId, int userId, DateTime start, DateTime end);
        Task SubmitAsync(InternalDispatch internalDispatch);
        Task AcceptAsync(InternalDispatch internalDispatch);
        Task CancelAsync(InternalDispatch internalDispatch);
        Task<InternalDispatch> GetByIdAsync(int internalDispatchId);
        Task SaveAsync(InternalDispatch internalDispatch);
        Task ReverseAsync(InternalDispatch internalDispatch);
        Task<IEnumerable<InternalDispatchSummary>> GetShortListAsync(int companyId);
        Task SendForApprovalAsync(InternalDispatch internalDispatch);
        Task SendForApprovalAsync(int internalDispatchId, int companyId, int userId);
        Task<IEnumerable<InternalDispatch>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task UpdateWorkFlowStatusAsync(InternalDispatch purchaseOrder);

    }
}
