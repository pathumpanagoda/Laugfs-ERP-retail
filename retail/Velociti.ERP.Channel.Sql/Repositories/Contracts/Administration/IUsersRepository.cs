using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IUsersRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<IEnumerable<User>> GetActiveAllAsync(int companyId);
        Task<User> FindByIdAsync(int id);
        Task<User> GetIsDepartmentFilterByUserIdAsync(int userId);
        Task<User> FindByCodeAsync(string code);
        Task<IEnumerable<User>> GetAllByDesignationAsync(int designationId, int userId, int companyId);
        Task<IEnumerable<User>> GetParentUsersOfDesignationAsync(int designationId);
        Task<User> SaveAsync(User user);
        Task ToggleActivationAsync(int id);
    }
}
