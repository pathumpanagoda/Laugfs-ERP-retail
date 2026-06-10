using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IProductPackingMethodService
    {
        Task SaveAsync(ProductPackingMethod productPackingMethod);
        Task<IEnumerable<ProductPackingMethod>> GetByProductIdAsync(int productId);
        Task ToggleActivationAsync(ProductPackingMethod productPackingMethod);
    }
}
