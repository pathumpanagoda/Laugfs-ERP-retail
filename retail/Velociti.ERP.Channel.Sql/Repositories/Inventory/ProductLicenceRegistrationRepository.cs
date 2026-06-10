using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using static Retail.ERP.Domain.Entities.Inventory.Product;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class ProductLicenceRegistrationRepository : IProductLicenceRegistrationRepository
    {
        private readonly MarangoniERPContext _context;

        public ProductLicenceRegistrationRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductLicenceRegistration>> GetAllAsync(int companyId)
        {
            return await _context.ProductLicenceRegistrations.AsNoTracking().Where(p => p.CompanyId == companyId)
                                                                            .Include(p => p.Product)
                                                                            .ToListAsync();
        }

        public async Task<ProductLicenceRegistration> GetProductLicenceByProductIdAsync(int productId)
        {
            return await _context.ProductLicenceRegistrations.Where(p => p.ProductId == productId && p.LicenseTypeEnum == (byte)LicenseType.Licence).Include(p => p.Product).FirstOrDefaultAsync();
        }
        public async Task SaveAsync(ProductLicenceRegistration productLicenceRegistration)
        {
            if (productLicenceRegistration.LicenceRegistrationId == default)
            {
                productLicenceRegistration.CreationDate = DateTime.Now;
                await _context.ProductLicenceRegistrations.AddAsync(productLicenceRegistration);
            }
            else
            {
                productLicenceRegistration.ModifiedUserId = productLicenceRegistration.CreatedUserId;
                _context.ProductLicenceRegistrations.Attach(productLicenceRegistration);
                _context.Entry(productLicenceRegistration).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}
