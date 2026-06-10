using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IGroupRoleService
    {
        Task<IEnumerable<GroupRole>> GetAllAsync();
        Task SaveAsync(List<GroupRole> groupRoles);
        Task DeleteAsync(GroupRole groupRole);
    }
}
