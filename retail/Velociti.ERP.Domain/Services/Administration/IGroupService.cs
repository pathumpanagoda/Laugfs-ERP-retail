using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IGroupService
    {
        Task<Group> FindByIdAsync(int groupId);
        Task<IEnumerable<Group>> GetAllAsync();
        Task<IEnumerable<ShortList>> GetShortListAsync();
        Task SaveAsync(Group group);
        Task DeleteAsync(int id);
    }
}
