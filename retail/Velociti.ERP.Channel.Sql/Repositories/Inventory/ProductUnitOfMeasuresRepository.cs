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
   public class ProductUnitOfMeasuresRepository : IProductUnitOfMeasuresRepository
    {
        private readonly MarangoniERPContext _context;

        public ProductUnitOfMeasuresRepository(MarangoniERPContext context)
        {
            this._context = context;
        }
        public Task<ProductUnitOfMeasure> FindByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ProductUnitOfMeasure>> GetActiveAllByProductAsync(int productId)
        {
            return await _context.ProductUnitOfMeasures.Include(pum => pum.UnitOfMeasure)
                                                       .AsNoTracking()
                                                       .Where(pum => pum.ProductId == productId && pum.ExpiryDate == null)
                                                       .ToListAsync();
        }

        public async Task<IEnumerable<ProductUnitOfMeasure>> GetAllByProductAsync(int productId)
        {
            var result = await _context.ProductUnitOfMeasures.Include(c=>c.UnitOfMeasure).AsNoTracking().Where(p => p.ProductId == productId).ToListAsync();
            
            return result;
        }

        public async Task<ProductUnitOfMeasure> GetProductSecondaryUnitOfMeasure(int productId, int baseUOMId)
        {
            var record =  await _context.ProductUnitOfMeasures.Include(c => c.UnitOfMeasure).AsNoTracking()
                            .Where(p => p.ProductId == productId && p.UnitOfMeasureId != baseUOMId).FirstOrDefaultAsync();

            if(record == default)
                record = await _context.ProductUnitOfMeasures.Include(c => c.UnitOfMeasure).AsNoTracking()
                            .Where(p => p.ProductId == productId && p.UnitOfMeasureId == baseUOMId).FirstOrDefaultAsync();

            return record;
        }

        public async Task<ProductUnitOfMeasure> GetProductSecondaryUnitOfMeasure(int productId)
        {
            return await _context.ProductUnitOfMeasures.Include(c => c.UnitOfMeasure).AsNoTracking()
                            .Where(p => p.ProductId == productId && p.Conversion > 1).FirstOrDefaultAsync();
        }

        public async Task<ProductUnitOfMeasure> GetAsync(int productId, int uomId)
        {
            var result = await _context.ProductUnitOfMeasures.Include(c => c.UnitOfMeasure).AsNoTracking()
                            .Where(p => p.ProductId == productId && p.UnitOfMeasureId == uomId).SingleOrDefaultAsync();

            if (result == default)
                throw new Exception("UOM conversion factor not found.");

            return result;
        }

        public ProductUnitOfMeasure Get(int productId, int uomId)
        {
            var result = _context.ProductUnitOfMeasures.Include(c => c.UnitOfMeasure).AsNoTracking()
                            .Where(p => p.ProductId == productId && p.UnitOfMeasureId == uomId).SingleOrDefault();

            if (result == default)
                throw new Exception("UOM conversion factor not found.");

            return result;
        }

        public async Task SaveAsync(ProductUnitOfMeasure unitOfMeasure)
        {
            try
            {
                if (unitOfMeasure.Conversion == null || unitOfMeasure.Conversion == 0)
                    throw new Exception("Invalid conversion factor.");

                var productUnitOfMeasure = await this._context.ProductUnitOfMeasures.FirstOrDefaultAsync(c => c.ProductId == unitOfMeasure.ProductId && c.UnitOfMeasureId == unitOfMeasure.UnitOfMeasureId);
                if (productUnitOfMeasure == null)
                {
                    unitOfMeasure.CreationDate = DateTime.Now;
                    await _context.ProductUnitOfMeasures.AddAsync(unitOfMeasure);
                }
                else
                {
                    productUnitOfMeasure.Conversion = unitOfMeasure.Conversion;
                    productUnitOfMeasure.UnitOfMeasureId = unitOfMeasure.UnitOfMeasureId;
                    productUnitOfMeasure.ModifiedUserId = unitOfMeasure.ModifiedUserId;
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
           
        }

        public async Task ToggleActivationAsync(int productId, int unitOfMeasureId, int modifiedUserId)
        {
            ProductUnitOfMeasure unitOfMeasure = await _context.ProductUnitOfMeasures.FirstAsync(c => c.UnitOfMeasureId == unitOfMeasureId && c.ProductId == productId);

            unitOfMeasure.ExpiryDate = unitOfMeasure.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            unitOfMeasure.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
