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
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;

        public UserRoleService(IUserRoleRepository repository, IMapper mapper)
        {
            _userRoleRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserRole>> GetAllAsync(int companyId)
        {
            return await _userRoleRepository.GetAllAsync(companyId);
        }

        public async Task<IEnumerable<UserRole>> GetAllAsync()
        {
            var items = await _userRoleRepository.GetAllAsync();
            var dataItems = _mapper.Map<IEnumerable<UserRole>>(items);

            return dataItems;
        }

        public async Task SaveAsync(List<UserRole> userRoles)
        {
            foreach (var userRole in userRoles)
            {
                await _userRoleRepository.SaveAsync(_mapper.Map<Model.UserRole>(userRole));
            }
        }

        public async Task DeleteAsync(UserRole userRole)
        {
            await _userRoleRepository.DeleteAsync(_mapper.Map<Model.UserRole>(userRole));
        }
    }
}
