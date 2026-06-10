using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IUserCompanyRepository
    {
        Task<UserCompany> GetDefaultCompanyAsync(int userId);
        Task<IEnumerable<UserCompany>> GetAssignedCompaniesAsync(int userId);
        Task<UserCompany> GetAsync(int userId, int companyId);
        Task<int> SaveAsync(UserCompany userCompany);
        Task ToggleDefaultAsync(int userCompanyId);
        Task ToggleActivationAsync(int userCompanyId);
    }
}
