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
    public class UserGroupService : IUserGroupService
    {
        private readonly IUserGroupsRepository _userGroupsRepository;
        private readonly IMapper _mapper;

        public UserGroupService(IUserGroupsRepository repository, IMapper mapper)
        {
            _userGroupsRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserGroup>> GetAllAsync()
        {
            var items = await _userGroupsRepository.GetAllAsync();
            var dataItems = _mapper.Map<IEnumerable<UserGroup>>(items);

            return dataItems;
        }

        public async Task SaveAsync(List<UserGroup> userGroups)
        {
            foreach (var userGroup in userGroups)
            {
                await _userGroupsRepository.SaveAsync(_mapper.Map<Model.UserGroup>(userGroup));
            }
        }

        public async Task DeleteAsync(UserGroup userGroup)
        {
            await _userGroupsRepository.DeleteAsync(_mapper.Map<Model.UserGroup>(userGroup));
        }
    }
}
