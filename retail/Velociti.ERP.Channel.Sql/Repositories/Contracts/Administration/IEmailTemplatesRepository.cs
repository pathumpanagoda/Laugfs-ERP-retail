using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using static Retail.ERP.Domain.Entities.Administration.AgingBucket;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IEmailTemplatesRepository  
    {
        Task<EmailTemplate> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Administration.EmailTemplate>> GetAllAsync(int companyId);  
        Task<EmailTemplate> FindByCodeAsync(int companyId, string code);
        Task SaveAsync(EmailTemplate emailTemplate);
        Task ToggleActivationAsync(int id, int loggedInUserId);
    }
}
