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
    public class GroupRoleService : IGroupRoleService
    {
        private readonly IGroupRoleRepository _groupRoleRepository;
        private readonly IMapper _mapper;

        public GroupRoleService(IGroupRoleRepository repository, IMapper mapper)
        {
            _groupRoleRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GroupRole>> GetAllAsync()
        {
            var items = await _groupRoleRepository.GetAllAsync();
            var dataItems = _mapper.Map<IEnumerable<GroupRole>>(items);

            return dataItems;
        }

        public async Task SaveAsync(List<GroupRole> groupRoles)
        {
            foreach(var groupRole in groupRoles)
            {
                await _groupRoleRepository.SaveAsync(_mapper.Map<Model.GroupRole>(groupRole));
            }
        }

        public async Task DeleteAsync(GroupRole groupRole)
        {
            await _groupRoleRepository.DeleteAsync(_mapper.Map<Model.GroupRole>(groupRole));
        }
    }
}
