using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IPermissionRepository
    {
        Task<IEnumerable<Domain.Entities.Administration.Permission>> GetAllAsync(int companyId);
        Task<IEnumerable<Domain.Entities.Administration.Permission>> GetAllAsync(int companyId, int roleId);
        Task<IEnumerable<Domain.Entities.Administration.Permission>> GetPermissionsByUserAsync(int userId);
        Task SaveAsync(List<Permission> permissions);
        Task DeleteAsync(int id);
    }
}
