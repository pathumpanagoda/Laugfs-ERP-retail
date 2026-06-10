using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IUserRoleService
    {
        Task<IEnumerable<UserRole>> GetAllAsync(int companyId);
        Task<IEnumerable<UserRole>> GetAllAsync();
        Task SaveAsync(List<UserRole> userRoles);
        Task DeleteAsync(UserRole userRole);
    }
}
