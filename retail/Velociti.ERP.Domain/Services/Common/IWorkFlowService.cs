using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Common
{
    public interface IWorkFlowService
    {
        Task<WorkFlow> FindByIdAsync(int workFlowId);
        Task<IEnumerable<WorkFlow>> GetAllAsync(int companyId, int userId);
        Task SaveAsync(WorkFlow workFlow);
        Task ToggleActivationAsync(int customerId, int modifiedUserId);
        Task SubmitAsync(int id, int modifiedUserId);
    }
}
