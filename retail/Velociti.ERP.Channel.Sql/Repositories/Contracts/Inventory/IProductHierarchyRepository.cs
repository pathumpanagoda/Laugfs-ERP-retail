using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IProductHierarchyRepository
    {
        Task<IEnumerable<ProductHierarchy>> GetAllAsync(int companyId);
        Task<ProductHierarchy> GetAsync(int productHierarchyId, string code, int companyId);
        Task<IEnumerable<ProductHierarchy>> FindByParentAsync(int? parentId, int companyId);
        Task<IEnumerable<ProductHierarchy>> FindByIdAsync(int? parentProductHierarchyId);
        Task<IEnumerable<ProductHierarchy>> FindByLevelEnumAsync(int levelEnum, int companyId);
        Task SaveAsync(ProductHierarchy productHierarchy);
        Task ToggleActivationAsync(int productHierarchyId, int? modifiedUserId);
    }
}

