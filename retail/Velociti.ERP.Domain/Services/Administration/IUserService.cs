using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<Response<User>> FindByIdAsync(int userId);
        Task<Response<IEnumerable<User>>> GetAllByDesignationAsync(int designationId, int userId, int companyId);
        Task<Response<IEnumerable<ShortList>>> GetParentUsersShortListAsync(int designationId);
        Task<User> SaveAsync(User user);
        Task ToggleActivationAsync(int id);
    }
}
