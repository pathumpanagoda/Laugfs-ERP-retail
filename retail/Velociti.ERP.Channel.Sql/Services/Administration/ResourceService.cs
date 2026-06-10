using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class ResourceService : IResourceService
    {
        private readonly IResourceRepository _resourceRepository;
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;

        public ResourceService(IResourceRepository repository, IPermissionRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _resourceRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int moduleId)
        {
            var items = await _resourceRepository.GetAllAsync(moduleId);
            var dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<Permission>> GetForAssignAsync(int companyId, int moduleId, int roleId)
        {
            var resources = await _resourceRepository.GetAllAsync(moduleId);
            var permissions = await _permissionRepository.GetAllAsync(companyId, roleId);

            var list = new List<Permission>();
            foreach (var resource in resources)
            {
                var permission = permissions.SingleOrDefault(p => p.CompanyId == companyId && p.ModuleId == moduleId && p.ResourceId == resource.ResourceId && p.RoleId == roleId);

                var newResource = new Permission
                {
                    PermissionId = permission != null ? permission.PermissionId : 0,
                    CompanyId = companyId,
                    ModuleId = moduleId,
                    ResourceId = resource.ResourceId,
                    ResourceName = resource.ResourceName,
                    RoleId = roleId,
                    CrudPermission = permission != null ? permission.CrudPermission : 0,
                    Insert = permission != null ? ((int)Permission.PermissionEnum.Create & permission.CrudPermission) > 0 ? true : false : false,
                    Update = permission != null ? ((int)Permission.PermissionEnum.Update & permission.CrudPermission) > 0 ? true : false : false,
                    Delete = permission != null ? ((int)Permission.PermissionEnum.Delete & permission.CrudPermission) > 0 ? true : false : false,
                    Retrieve = permission != null ? ((int)Permission.PermissionEnum.Retrieve & permission.CrudPermission) > 0 ? true : false : false,
                    Approve = permission != null ? ((int)Permission.PermissionEnum.Approve & permission.CrudPermission) > 0 ? true : false : false
                };

                list.Add(newResource);
            }

            return list;
        }
    }
}
