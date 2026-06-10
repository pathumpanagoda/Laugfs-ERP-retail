using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IPasswordPolicyService
    {
        Task SaveAsync(PasswordPolicy passwordPolicy);
        Task<PasswordPolicy> GetByCompanyIdAsync(int companyId);
    }
}
