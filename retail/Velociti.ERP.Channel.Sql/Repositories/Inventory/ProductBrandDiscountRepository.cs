using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Collections.Generic;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Repositories.Sales
{
    public class ProductBrandDiscountRepository : IProductBrandDiscountRepository
    {
        private readonly MarangoniERPContext _context;

        public ProductBrandDiscountRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<ProductBrandDiscount> GetProductBrandDisountByProductIdAsync(int productBrandId, int companyId)
        {
            return await _context.ProductBrandDiscounts.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.ProductBrandId == productBrandId);
        }

        public async Task<IEnumerable<ProductBrandDiscount>> GetProductBrandDisountsAsync(int companyId)
        {
            return await _context.ProductBrandDiscounts.Where(c => c.CompanyId == companyId).ToListAsync();
        }

        public async Task<bool> UpdateProductBrandDiscount(ProductBrandDiscount productBrandDiscount)
        {
            if (productBrandDiscount.ProductBrandDiscountId == default)
            {
                await _context.ProductBrandDiscounts.AddAsync(productBrandDiscount);
                await _context.SaveChangesAsync();
            }
            else
            {
                _context.ProductBrandDiscounts.Attach(productBrandDiscount);
                _context.Entry(productBrandDiscount).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            return true;
        }
    }
}
