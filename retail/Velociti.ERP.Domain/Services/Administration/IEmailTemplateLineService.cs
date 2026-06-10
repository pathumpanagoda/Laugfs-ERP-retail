using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IEmailTemplateLineService
    {
        Task<IEnumerable<EmailTemplateLine>> GetByHeaderIdAsync(int emailTemplateId);
        Task ToggleActivationAsync(int id, int loggedInUserId);
    }
}
