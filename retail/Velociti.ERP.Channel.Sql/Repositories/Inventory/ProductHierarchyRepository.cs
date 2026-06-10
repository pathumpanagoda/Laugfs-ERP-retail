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
    public class ProductHierarchyRepository : IProductHierarchyRepository
    {
        private readonly MarangoniERPContext _context;

        public ProductHierarchyRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductHierarchy>> GetAllAsync(int companyId)
        {
            return await _context.ProductHierarchies.Where(p => p.CompanyId == companyId).AsNoTracking().ToListAsync();
        }

        public async Task<ProductHierarchy> GetAsync(int productHierarchyId, string code, int companyId)
        {
            return await _context.ProductHierarchies.Where(p => p.CompanyId == companyId).AsNoTracking()
                                                    .FirstOrDefaultAsync(ph => ph.ProductHierarchyId != productHierarchyId && ph.Code == code);
        }

        public async Task<IEnumerable<ProductHierarchy>> FindByParentAsync(int? parentId, int companyId)
        {
            return await _context.ProductHierarchies.Where(ph => ph.ParentProductHierarchyId == parentId && ph.CompanyId == companyId)
                                                    .AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<ProductHierarchy>> FindByIdAsync(int? parentProductHierarchyId)
        {
            return await _context.ProductHierarchies.Where(ph => ph.ProductHierarchyId == parentProductHierarchyId)
                                                    .AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<ProductHierarchy>> FindByLevelEnumAsync(int levelEnum, int companyId)
        {
            return await _context.ProductHierarchies.Where(ph => ph.LevelEnum == levelEnum && ph.CompanyId == companyId)
                                                    .AsNoTracking().ToListAsync();
        }

        public async Task SaveAsync(ProductHierarchy productHierarchy)
        {
            if (productHierarchy.ProductHierarchyId == default)
            {
                productHierarchy.CreationDate = DateTime.Now;

                await _context.ProductHierarchies.AddAsync(productHierarchy);
            }
            else
            {
                _context.ProductHierarchies.Attach(productHierarchy);

                _context.Entry(productHierarchy).Property(ph => ph.Description).IsModified = true;
                _context.Entry(productHierarchy).Property(ph => ph.ModifiedUserId).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int productHierarchyId, int? modifiedUserId)
        {
            ProductHierarchy productHierarchy = await _context.ProductHierarchies.FirstAsync(ph => ph.ProductHierarchyId == productHierarchyId);

            productHierarchy.ExpiryDate = productHierarchy.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            productHierarchy.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
