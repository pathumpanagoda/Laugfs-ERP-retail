using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IDepartmentsRepository
    {
        Task<Department> FindByCodeAsync(string code);
        Task<Department> FindByIdAsync(int departmentId);
        Task<IEnumerable<Department>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<Department>> GetForAssignUserAsync(int userId, int companyId);
        Task SaveAsync(Department department);
        Task ToggleActivationAsync(int departmentId, int? modifiedUserId);
        Task<Department> GetDefaultDepartmentAsync(int userId, int companyId);
    }
}
