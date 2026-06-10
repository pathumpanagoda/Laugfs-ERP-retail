using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class UserCompanyService : IUserCompanyService
    {
        private readonly IUserCompanyRepository _userCompanyRepository;
        private readonly IMapper _mapper;

        public UserCompanyService(IUserCompanyRepository repository, IMapper mapper)
        {
            _userCompanyRepository = repository;
            _mapper = mapper;
        }

        public async Task<UserCompany> GetAsync(int userId, int companyId)
        {
            var item = await _userCompanyRepository.GetAsync(userId, companyId);
            return _mapper.Map<UserCompany>(item);
        }

        public async Task<Response<IEnumerable<UserCompany>>> GetAssignedCompaniesAsync(int userId)
        {
            IEnumerable<Model.UserCompany> items = await _userCompanyRepository.GetAssignedCompaniesAsync(userId);
            IEnumerable<UserCompany> dataItems = _mapper.Map<IEnumerable<UserCompany>>(items);

            return new Response<IEnumerable<UserCompany>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Response<IEnumerable<ShortList>>> GetAssignedCompaniesShortListAsync(int userId)
        {
            IEnumerable<Model.UserCompany> items = await _userCompanyRepository.GetAssignedCompaniesAsync(userId);
            var companies = items.Select(p => p.Company).ToList();
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(companies);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task<int> SaveAsync(UserCompany userCompany)
        {
            try
            {
                var userCompanyId = await _userCompanyRepository.SaveAsync(_mapper.Map<Model.UserCompany>(userCompany));
                return userCompanyId;
            }
            catch
            {
                throw;
            }
        }

        public async Task ToggleDefaultAsync(int userCompanyId)
        {
            await _userCompanyRepository.ToggleDefaultAsync(userCompanyId);
        }

        public async Task ToggleActivationAsync(int userCompanyId)
        {
            await _userCompanyRepository.ToggleActivationAsync(userCompanyId);
        }
    }
}
