using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IPasswordPolicyRepository
    {
        Task SaveAsync(PasswordPolicy passwordPolicy);
        Task<PasswordPolicy> GetByCompanyIdAsync(int companyId);
    }
}
