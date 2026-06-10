using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IUserRoleRepository
    {
        Task<IEnumerable<UserRole>> GetAllAsync();
        Task SaveAsync(UserRole userRole);
        Task DeleteAsync(UserRole userRole);
        Task<IEnumerable<Domain.Entities.Administration.UserRole>> GetAllAsync(int companyId);
    }
}
