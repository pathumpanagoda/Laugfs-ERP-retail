using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IUserCompanyService
    {
        Task<UserCompany> GetAsync(int userId, int companyId);
        Task<Response<IEnumerable<UserCompany>>> GetAssignedCompaniesAsync(int userId);
        Task<Response<IEnumerable<ShortList>>> GetAssignedCompaniesShortListAsync(int userId);
        Task<int> SaveAsync(UserCompany userCompany);
        Task ToggleDefaultAsync(int userCompanyId);
        Task ToggleActivationAsync(int userCompanyId);
    }
}
