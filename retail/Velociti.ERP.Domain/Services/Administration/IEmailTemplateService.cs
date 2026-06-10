using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using static Retail.ERP.Domain.Entities.Administration.EmailTemplate;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IEmailTemplateService
    {
        Task<EmailTemplate> FindByIdAsync(int emailTemplateId);    
        Task<Response<IEnumerable<EmailTemplate>>> GetAllAsync(int companyId);
        Task SaveAsync(EmailTemplate emailTemplate);
        Task ToggleActivationAsync(int id, int loggedInUserId);
    }
}
