using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IGroupRoleRepository
    {
        Task<IEnumerable<GroupRole>> GetAllAsync();
        Task SaveAsync(GroupRole groupRole);
        Task DeleteAsync(GroupRole groupRole);
    }
}
