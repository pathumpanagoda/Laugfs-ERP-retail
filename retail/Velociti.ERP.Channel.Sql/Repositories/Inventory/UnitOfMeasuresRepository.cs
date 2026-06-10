using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class UnitOfMeasuresRepository : IUnitOfMeasuresRepository
    {
        private readonly MarangoniERPContext _context;

        public UnitOfMeasuresRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UnitOfMeasure>> GetAActivellAsync(int companyId)
        {
            return await _context.UnitOfMeasures.AsNoTracking().Where(p => p.CompanyId == companyId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<UnitOfMeasure> FindByIdAsync(int id)
        {
            return await _context.UnitOfMeasures.FirstOrDefaultAsync(c => c.UnitOfMeasureId == id);
        }

        public async Task<IEnumerable<UnitOfMeasure>> GetAActivellByProductAsync(int productId)
        {
            var result = from uom in _context.UnitOfMeasures
                         where uom.ExpiryDate == null
                         select new UnitOfMeasure
                         {
                             UnitOfMeasureId = uom.UnitOfMeasureId,
                             UnitOfMeasure1 = uom.UnitOfMeasure1
                         };

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<UnitOfMeasure>> GetAllAsync(int companyId)
        {
            return await _context.UnitOfMeasures.AsNoTracking().Where(p =>  p.CompanyId == companyId).ToListAsync();
        }

        public async Task ToggleActivationAsync(int unitOfMeasureId, int modifiedUserId)
        {
            UnitOfMeasure unitOfMeasure = await _context.UnitOfMeasures.FirstAsync(c => c.UnitOfMeasureId == unitOfMeasureId);

            unitOfMeasure.ExpiryDate = unitOfMeasure.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            unitOfMeasure.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync(UnitOfMeasure unitOfMeasure)
        {
            if (unitOfMeasure.UnitOfMeasureId == default)
            {
                unitOfMeasure.CreationDate = DateTime.Now;
                await _context.UnitOfMeasures.AddAsync(unitOfMeasure);
            }
            else
            {
                _context.UnitOfMeasures.Attach(unitOfMeasure);
                _context.Entry(unitOfMeasure).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}
