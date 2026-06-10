using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Finance
{
    public class EmailTemplateLineService : IEmailTemplateLineService  
    {
        private readonly IMapper _mapper;
        private readonly IEmailTemplateLinesRepository _emailTemplateLinesRepository;

        public EmailTemplateLineService(IMapper mapper, IEmailTemplateLinesRepository emailTemplateLinesRepository)
        {
            _mapper = mapper;
            _emailTemplateLinesRepository = emailTemplateLinesRepository;
        }

        public async Task<IEnumerable<EmailTemplateLine>> GetByHeaderIdAsync(int emailTemplateId)
        {
            return _mapper.Map<IEnumerable<EmailTemplateLine>>(await _emailTemplateLinesRepository.GetByHeaderIdAsync(emailTemplateId));
        }
        public async Task ToggleActivationAsync(int id, int loggedInUserId)
        {
            await _emailTemplateLinesRepository.ToggleActivationAsync(id, loggedInUserId);
        }
    }
}
