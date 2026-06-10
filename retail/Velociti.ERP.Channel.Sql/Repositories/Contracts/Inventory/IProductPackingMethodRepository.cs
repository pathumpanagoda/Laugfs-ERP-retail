using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IProductPackingMethodRepository
    {
        Task SaveAsync(ProductPackingMethod productPackingMethod);
        Task<IEnumerable<ProductPackingMethod>> GetAllByProductId(int? productId);
        Task ToggleActivationAsync(int productPackingMethodId, int? modifiedUserId);
    }
}
