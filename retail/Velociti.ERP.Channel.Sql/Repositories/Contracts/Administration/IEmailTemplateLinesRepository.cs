using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IEmailTemplateLinesRepository  
    {
        Task<IEnumerable<Domain.Entities.Administration.EmailTemplateLine>> GetByHeaderIdAsync(int emailTemplateId);
        Task AddRangeAsync(IEnumerable<EmailTemplateLine> emailTemplateLines);
        Task RemoveRangeAsync(IEnumerable<EmailTemplateLine> emailTemplateLines);
        Task ToggleActivationAsync(int id, int loggedInUserId);
    }
}
