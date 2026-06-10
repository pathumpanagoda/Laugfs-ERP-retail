using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IPermissionService
    {
        Task<IEnumerable<Permission>> GetAllAsync(int companyId);
        Task SaveAsync(List<Permission> permissions);
        Task DeleteAsync(int id);
    }
}
