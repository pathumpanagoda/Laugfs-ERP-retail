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
    public class ProductPackingMethodRepository : IProductPackingMethodRepository
    {
        private readonly MarangoniERPContext _context;

        public ProductPackingMethodRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(ProductPackingMethod productPackingMethod)
        {
            ProductPackingMethod productPackingMethodInDb = await _context.ProductPackingMethods.FirstOrDefaultAsync(ppm => ppm.ShipmentPackingMethodId == productPackingMethod.ShipmentPackingMethodId
                                                                                                                         && ppm.ProductId == productPackingMethod.ProductId);

            if (productPackingMethodInDb == null)
            {
                await _context.ProductPackingMethods.AddAsync(productPackingMethod);
            }
            else
            {
                productPackingMethodInDb.UnitQty = productPackingMethod.UnitQty;
                productPackingMethodInDb.ModifiedUserId = productPackingMethod.ModifiedUserId;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProductPackingMethod>> GetAllByProductId(int? productId)
        {
            return await _context.ProductPackingMethods.Include(ppm => ppm.ShipmentPackingMethod)
                                                       .Where(ppm => ppm.ProductId == productId)
                                                       .ToListAsync();
        }

        public async Task ToggleActivationAsync(int productPackingMethodId, int? modifiedUserId)
        {
            ProductPackingMethod productPackingMethod = await _context.ProductPackingMethods.FirstAsync(ppm => ppm.ProductPackingMethodId == productPackingMethodId);

            productPackingMethod.ExpiryDate = productPackingMethod.ExpiryDate == null ? DateTime.Now : (DateTime?) null;
            productPackingMethod.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
