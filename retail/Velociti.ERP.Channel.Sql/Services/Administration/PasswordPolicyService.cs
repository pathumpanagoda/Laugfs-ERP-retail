using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class PasswordPolicyService : IPasswordPolicyService
    {
        private readonly IMapper _mapper;
        private readonly IPasswordPolicyRepository _passwordPolicyRepository;

        public PasswordPolicyService(IMapper mapper, IPasswordPolicyRepository passwordPolicyRepository)
        {
            _mapper = mapper;
            _passwordPolicyRepository = passwordPolicyRepository;
        }

        public async Task<PasswordPolicy> GetByCompanyIdAsync(int companyId)
        {
            return _mapper.Map<PasswordPolicy>(await _passwordPolicyRepository.GetByCompanyIdAsync(companyId));
        }

        public async Task SaveAsync(PasswordPolicy passwordPolicy)
        {
            await _passwordPolicyRepository.SaveAsync(_mapper.Map<Model.PasswordPolicy>(passwordPolicy));
        }
    }
}
