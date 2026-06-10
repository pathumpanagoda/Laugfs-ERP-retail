using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IInternalDispatchRepository
    {
        Task<IEnumerable<InternalDispatch>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(InternalDispatch internalDispatch);
        Task SubmitAsync(InternalDispatch internalDispatch);
        Task CancelAsync(int internalDispatchId, int? modifiedUserId);
        Task AcceptAsync(int internalDispatchId, int? modifiedUserId);
        Task<InternalDispatch> GetByIdAsync(int internalDispatchId);
        Task<InternalDispatch> GetByIdWithLinesAsync(int internalDispatchId);
        Task<InternalDispatch> GetByDocNumberWithLinesAsync(string docNumber, int companyId);
        Task ReverseAsync(int internalDispatchId, int? modifiedUserId);
        Task<IEnumerable<InternalDispatch>> GetShortListAsync(int companyId);
        Task<List<InternalDispatch>> GetByRefDocNumberAsync(string refDocNumber);
        Task SendForApprovalAsync(int internalDispatchId, int companyId, int userId);
        Task<IEnumerable<Domain.Entities.Inventory.InternalDispatch>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate, int typeEnum);
        Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId);
    }
}
