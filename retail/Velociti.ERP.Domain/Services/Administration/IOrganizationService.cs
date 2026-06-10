using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IOrganizationService
    {
        Task<Response<IEnumerable<HierarchyTemplate>>> GetHierarchyAsync();
        Task<Response<OrganizationUnit>> FindByIdAsync(string key);
        Task<Response<IEnumerable<ShortList>>> GetShortListByTypeAsync(OrganizationUnit.TypeEnum typeEnum);
        Task SaveAsync(OrganizationUnit organizationUnit);
        Task ToggleActivationAsync(HierarchyTemplate hierarchyTemplate);
    }
}
