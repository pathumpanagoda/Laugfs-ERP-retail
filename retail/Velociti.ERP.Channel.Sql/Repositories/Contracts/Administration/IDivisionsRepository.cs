using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IDivisionsRepository
    {
        Task<Division> FindByCodeAsync(string code);
        Task<Division> FindByIdAsync(int divisionId);
        Task<IEnumerable<Division>> GetActiveAllAsync(); 
        Task<IEnumerable<Division>> GetForAssignUserAsync(int userId, int departmentId);
        Task SaveAsync(Division division);
        Task ToggleActivationAsync(int divisionId, int? modifiedUserId);
    }
}
