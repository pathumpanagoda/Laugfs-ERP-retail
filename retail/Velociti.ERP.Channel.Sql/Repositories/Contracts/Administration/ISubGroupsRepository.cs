using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface ISubGroupsRepository
    {
        Task<SubGroup> FindByCodeAsync(string code);
        Task<SubGroup> FindByIdAsync(int subGroupId);
        Task<IEnumerable<SubGroup>> GetActiveAllAsync();
        Task SaveAsync(SubGroup subGroup);
    }
}
