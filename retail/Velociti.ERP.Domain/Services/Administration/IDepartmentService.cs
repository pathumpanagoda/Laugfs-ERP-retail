using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IDepartmentService
    {
        Task<Response<IEnumerable<ShortList>>> GetShortListForAssignUserAsync(int userId, int companyId);
        Task<Response<IEnumerable<ShortList>>> GetShortListAsync(int companyId);
        Task<Department> FindByIdAsync(int departmentId);
        Task<Department> GetDefaultDepartmentAsync(int userId, int companyId);
    }
}
