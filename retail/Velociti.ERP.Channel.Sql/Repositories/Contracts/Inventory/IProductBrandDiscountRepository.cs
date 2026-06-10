using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IProductBrandDiscountRepository
    {
        Task<ProductBrandDiscount> GetProductBrandDisountByProductIdAsync(int productBrandId, int companyId);
        Task<IEnumerable<ProductBrandDiscount>> GetProductBrandDisountsAsync(int companyId);
        Task<bool> UpdateProductBrandDiscount(ProductBrandDiscount productBrandDiscount);
    }
}
