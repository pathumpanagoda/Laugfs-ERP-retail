using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IProductBrandDiscountService
    {
        Task<IEnumerable<ProductBrandDiscount>> GetProductBrandDisountsAsync(int companyId);
        Task<bool> UpdateProductBrandDiscount(ProductBrandDiscount productBrandDiscount);
    }
}
