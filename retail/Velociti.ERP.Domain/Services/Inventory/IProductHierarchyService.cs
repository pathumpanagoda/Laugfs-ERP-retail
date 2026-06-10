using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IProductHierarchyService
    {
        Task<Response<IEnumerable<ProductHierarchy>>> GetAllAsync(int companyId); 
        Task<Response<IEnumerable<ProductHierarchy>>> FindByParentAsync(int parentId, int companyId);
        Task<Response<IEnumerable<ProductHierarchy>>> FindByIdAsync(int productHierarchyId);
        Task<Response<IEnumerable<ProductHierarchy>>> FindByLevelEnumAsync(int levelId, int companyId);
        Task SaveAsync(ProductHierarchy productHierarchy);
        Task ToggleActivationAsync(int productHierarchyId, int? modifiedUserId);
        Task<IEnumerable<ShortList>> GetShorListByLevelEnumAsync(int levelId, int companyId);
    }
}
