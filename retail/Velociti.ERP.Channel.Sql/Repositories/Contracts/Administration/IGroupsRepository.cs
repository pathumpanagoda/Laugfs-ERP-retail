using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IGroupsRepository
    {
        Task<Group> FindByIdAsync(int roleId);
        Task<IEnumerable<Group>> GetAllAsync();
        Task SaveAsync(Group role);
        Task DeleteAsync(int id);
    }
}
