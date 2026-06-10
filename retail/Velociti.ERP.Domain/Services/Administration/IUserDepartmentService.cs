using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IUserDepartmentService
    {
        Task<Response<IEnumerable<UserDepartment>>> GetAssignedDepartmentsAsync(int userId);
        Task<Response<IEnumerable<ShortList>>> GetAssignedDepartmentsShortListAsync(int userId, int companyId);
        Task SaveAsync(IEnumerable<UserDepartment> userDepartments);
        Task ToggleDefaultAsync(int userDepartmentId);
        Task ToggleActivationAsync(int userDepartmentId);
    }
}
