using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IUserDivisionService
    {
        Task<Response<IEnumerable<UserDivision>>> GetAssignedDivisionsAsync(int userId);
        Task SaveAsync(IEnumerable<UserDivision> userDivisions);
        Task ToggleDefaultAsync(int userDivisionId);
        Task ToggleActivationAsync(int userDivisionId);
    }
}
