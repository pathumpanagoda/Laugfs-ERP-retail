using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IUserSupervisorsRepository
    {
        Task<IEnumerable<UserSupervisor>> GetAsync(int userId, int companyId);
        Task SaveAsync(IEnumerable<UserSupervisor> userSupervisors);
        Task<IEnumerable<UserSupervisor>> GetAllAsync();

    }
}
