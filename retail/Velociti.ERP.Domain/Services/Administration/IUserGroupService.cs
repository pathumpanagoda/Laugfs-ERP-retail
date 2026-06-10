using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IUserGroupService
    {
        Task<IEnumerable<UserGroup>> GetAllAsync();
        Task SaveAsync(List<UserGroup> userGroups);
        Task DeleteAsync(UserGroup userGroup);
    }
}
