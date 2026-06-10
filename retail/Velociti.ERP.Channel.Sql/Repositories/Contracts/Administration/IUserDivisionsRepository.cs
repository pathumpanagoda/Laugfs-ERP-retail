using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IUserDivisionsRepository
    {
        Task<IEnumerable<UserDivision>> GetAssignedDivisionsAsync(int userId);
        Task SaveAsync(int departmentId, IEnumerable<UserDivision> userDivisions);
        Task ToggleDefaultAsync(int userDivisionId);
        Task ToggleActivationAsync(int userDivisionId);
    }
}
