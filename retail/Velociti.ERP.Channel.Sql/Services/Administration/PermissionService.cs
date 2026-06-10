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
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;

        public PermissionService(IPermissionRepository repository, IMapper mapper)
        {
            _permissionRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Permission>> GetAllAsync(int companyId)
        {
            var items = await _permissionRepository.GetAllAsync(companyId);

            return items;
        }

        public async Task SaveAsync(List<Permission> permissions)
        {
            await _permissionRepository.SaveAsync(_mapper.Map<List<Model.Permission>>(permissions));
        }

        public async Task DeleteAsync(int id)
        {
            await _permissionRepository.DeleteAsync(id);
        }
    }
}
