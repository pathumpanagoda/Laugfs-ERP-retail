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
    public class RoleService : IRoleService
    {
        private readonly IRolesRepository _rolesRepository;
        private readonly IMapper _mapper;

        public RoleService(IRolesRepository repository, IMapper mapper)
        {
            _rolesRepository = repository;
            _mapper = mapper;
        }

        public async Task<Role> FindByIdAsync(int roleId)
        {
            var item = await _rolesRepository.FindByIdAsync(roleId);
            var dataItem = _mapper.Map<Role>(item);

            return dataItem;
        }

        public async Task<IEnumerable<Role>> GetAllAsync(int companyId)
        {
            var items = await _rolesRepository.GetAllAsync(companyId);
            var dataItems = _mapper.Map<IEnumerable<Role>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            var items = await _rolesRepository.GetAllAsync(companyId);
            var dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task SaveAsync(Role role)
        {
            await _rolesRepository.SaveAsync(_mapper.Map<Model.Role>(role));
        }

        public async Task DeleteAsync(int id)
        {
            await _rolesRepository.DeleteAsync(id);
        }
    }
}
