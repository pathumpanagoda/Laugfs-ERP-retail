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
    public class UserSupervisorService : IUserSupervisorService
    {
        private readonly IUserSupervisorsRepository _userSupervisorsRepository;
        private readonly IMapper _mapper;

        public UserSupervisorService(IUserSupervisorsRepository repository, IMapper mapper)
        {
            _userSupervisorsRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserSupervisor>> GetAsync(int userId, int companyId)
        {
            var items = await _userSupervisorsRepository.GetAsync(userId, companyId);
            return _mapper.Map<IEnumerable<UserSupervisor>>(items);
        }

        public async Task SaveAsync(IEnumerable<UserSupervisor> userSupervisors)
        {
            try
            {
                await _userSupervisorsRepository.SaveAsync(_mapper.Map<IEnumerable<Model.UserSupervisor>>(userSupervisors));
            }
            catch
            {
                throw;
            }
        }
        
        public async Task<IEnumerable<UserSupervisor>> GetAllAsync()
        {
            var items = await _userSupervisorsRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserSupervisor>>(items);
        }


    }
}
