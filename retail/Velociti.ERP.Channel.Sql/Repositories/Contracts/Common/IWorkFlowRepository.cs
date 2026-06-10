using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Common
{
    public interface IWorkFlowRepository
    {
        Task<WorkFlow> FindByIdAsync(int workFlowId);
        Task<IEnumerable<WorkFlow>> GetAllAsync(int companyId, int userId);
        Task SaveAsync(WorkFlow workFlow);
        Task ToggleActivationAsync(int customerId, int modifiedUserId);
        Task SubmitAsync(int id, int modifiedUserId);
    }
}
