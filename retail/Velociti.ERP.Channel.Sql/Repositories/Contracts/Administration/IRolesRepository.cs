using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IRolesRepository
    {
        Task<Role> FindByIdAsync(int roleId);
        Task<IEnumerable<Role>> GetAllAsync(int companyId);
        Task SaveAsync(Role role);
        Task DeleteAsync(int id);
    }
}
