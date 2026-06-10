using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class GroupService : IGroupService
    {
        private readonly IGroupsRepository _groupsRepository;
        private readonly IMapper _mapper;

        public GroupService(IGroupsRepository repository, IMapper mapper)
        {
            _groupsRepository = repository;
            _mapper = mapper;
        }

        public async Task<Group> FindByIdAsync(int groupId)
        {
            var item = await _groupsRepository.FindByIdAsync(groupId);
            var dataItem = _mapper.Map<Group>(item);

            return dataItem;
        }

        public async Task<IEnumerable<Group>> GetAllAsync()
        {
            var items = await _groupsRepository.GetAllAsync();
            var dataItems = _mapper.Map<IEnumerable<Group>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync()
        {
            var items = await _groupsRepository.GetAllAsync();
            var dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task SaveAsync(Group group)
        {
            await _groupsRepository.SaveAsync(_mapper.Map<Model.Group>(group));
        }

        public async Task DeleteAsync(int id)
        {
            await _groupsRepository.DeleteAsync(id);
        }
    }
}
