using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;
using static Retail.ERP.Domain.Entities.Administration.EmailTemplate;

namespace Retail.ERP.Channel.Sql.Services.Administration  
{
    public class EmailTemplateService : IEmailTemplateService
    {
        private readonly IEmailTemplatesRepository _emailTemplatesRepository;  
        private readonly IMapper _mapper;

        public EmailTemplateService(IEmailTemplatesRepository repository  
            , IMapper mapper)
        {
            _emailTemplatesRepository = repository;
            _mapper = mapper;
        }

        public async Task<EmailTemplate> FindByIdAsync(int emailTemplateId)    
        {
            return _mapper.Map<EmailTemplate>(await _emailTemplatesRepository.FindByIdAsync(emailTemplateId));
        }
        public async Task<Response<IEnumerable<EmailTemplate>>> GetAllAsync(int companyId)
        {
            IEnumerable<EmailTemplate> dataItems = await _emailTemplatesRepository.GetAllAsync(companyId);

            return new Response<IEnumerable<EmailTemplate>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(EmailTemplate emailTemplate)
        {
            if (emailTemplate.EmailTemplateId == 0)
            {               
                bool isCodeExists = emailTemplate.EmailTemplateId == default && await _emailTemplatesRepository.FindByCodeAsync(emailTemplate.CompanyId.Value, emailTemplate.TemplateCode) != null;

                if (isCodeExists)
                    throw new Exception("Code already exists.");
            }

            await _emailTemplatesRepository.SaveAsync(_mapper.Map<Model.EmailTemplate>(emailTemplate));
        }

        public async Task ToggleActivationAsync(int id, int loggedInUserId)
        {
            await _emailTemplatesRepository.ToggleActivationAsync(id, loggedInUserId);
        }

    }
}
