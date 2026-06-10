using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IUserSupervisorService
    {
        Task<IEnumerable<UserSupervisor>> GetAsync(int userId, int companyId);
        Task SaveAsync(IEnumerable<UserSupervisor> userSupervisors);
        Task<IEnumerable<UserSupervisor>> GetAllAsync();
    }
}
