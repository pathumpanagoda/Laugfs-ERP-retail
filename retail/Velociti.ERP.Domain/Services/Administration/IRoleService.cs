using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IRoleService
    {
        Task<Role> FindByIdAsync(int roleId);
        Task<IEnumerable<Role>> GetAllAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task SaveAsync(Role role);
        Task DeleteAsync(int id);
    }
}
