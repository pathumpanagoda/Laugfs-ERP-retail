using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class SupplierProductRepository : ISupplierProductRepository
    {
        private readonly MarangoniERPContext _context;

        public SupplierProductRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SupplierProduct>> GetByProductIdAsync(int productId)
        {
            return await _context.SupplierProducts.Where(sp => sp.ProductId == productId).ToListAsync();
        }

        public async Task SaveAsync(IEnumerable<SupplierProduct> supplierProducts)
        {
            _context.ChangeTracker.Clear();

            await _context.SupplierProducts.AddRangeAsync(supplierProducts);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(IEnumerable<SupplierProduct> supplierProducts)
        {
            _context.SupplierProducts.RemoveRange(supplierProducts);

            await _context.SaveChangesAsync();
        }
    }
}
