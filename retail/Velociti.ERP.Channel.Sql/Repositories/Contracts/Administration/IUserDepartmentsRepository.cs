using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IUserDepartmentsRepository
    {
        Task<IEnumerable<UserDepartment>> GetAssignedDepartmentsAsync(int userId);
        Task<UserDepartment> GetDefaultDepartmentAsync(int userId);
        Task SaveAsync(int companyId, IEnumerable<UserDepartment> userDepartments);
        Task ToggleDefaultAsync(int userDepartmentId);
        Task ToggleActivationAsync(int userDepartmentId);
    }
}
