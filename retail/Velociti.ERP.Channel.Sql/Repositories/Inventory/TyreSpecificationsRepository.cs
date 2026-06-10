using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public  class TyreSpecificationsRepository : ITyreSpecificationsRepository
    {
        private readonly MarangoniERPContext _context;
        public TyreSpecificationsRepository(MarangoniERPContext context)
        {
            this._context = context;
        }
        public async Task<TyreSpecification> FindByIdAsync(int id)
        {
            return await _context.TyreSpecifications.FirstOrDefaultAsync(c => c.TyreSpecificationId == id);
        }

        public async Task<TyreSpecification> FindByProductIdAsync(int productId)
        {
            return await _context.TyreSpecifications.FirstOrDefaultAsync(c => c.ProductId == productId);
        }

        public async Task<IEnumerable<TyreSpecification>> GetAllAsync(int companyId)
        {
            return  await this._context.TyreSpecifications.Include(c=>c.Product).Where(p=> p.CompanyId == companyId).ToListAsync();
        }

        public async Task SaveAsync(TyreSpecification specification)
        {
            if (specification.TyreSpecificationId == default)
            {
                if (_context.TyreSpecifications.Any(l => l.ProductId == specification.ProductId))
                {
                    throw new Exception("This product already add specification.");
                }
                else
                {
                    specification.CreationDate = DateTime.Now;
                    await _context.TyreSpecifications.AddAsync(specification);
                }
                
            }
            else
            {
                _context.TyreSpecifications.Attach(specification);
                _context.Entry(specification).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int tyreSpecificationId, int modifiedUserId)
        {
            TyreSpecification tyreSpecification = await _context.TyreSpecifications.FirstAsync(c => c.TyreSpecificationId == tyreSpecificationId);

            tyreSpecification.ExpiryDate = tyreSpecification.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            tyreSpecification.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
