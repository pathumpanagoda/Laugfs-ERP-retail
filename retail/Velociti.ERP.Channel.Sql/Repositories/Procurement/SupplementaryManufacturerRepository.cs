using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class SupplementaryManufacturerRepository : ISupplementaryManufacturerRepository
    {
        private readonly MarangoniERPContext _context;

        public SupplementaryManufacturerRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SupplementaryManufacturer>> GetAllAsync()
        {
            return await _context.SupplementaryManufacturers.Include(sm => sm.Category).AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<SupplementaryManufacturer>> GetAllAsync(int companyId)
        {
            return await _context.SupplementaryManufacturers.Where(c => c.CompanyId == companyId).AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<SupplementaryManufacturer>> GetActiveAllAsync(int companyId)
        {
            return await _context.SupplementaryManufacturers.Where(c => c.CompanyId == companyId && c.ExpiryDate == null).AsNoTracking().ToListAsync();
        }


        public async Task SaveAsync(SupplementaryManufacturer supplementaryManufacturer)
        {
            if (supplementaryManufacturer.SupplementaryManufacturerId == default)
            {
                supplementaryManufacturer.CreationDate = DateTime.Now;
                await _context.SupplementaryManufacturers.AddAsync(supplementaryManufacturer);
            }
            else
            {
                _context.SupplementaryManufacturers.Attach(supplementaryManufacturer);
                _context.Entry(supplementaryManufacturer).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int supplementaryManufacturerId, int modifiedUserId)
        {
            SupplementaryManufacturer supplementaryManufacturer = await _context.SupplementaryManufacturers.FirstAsync(sp => sp.SupplementaryManufacturerId == supplementaryManufacturerId);

            supplementaryManufacturer.ExpiryDate = supplementaryManufacturer.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            supplementaryManufacturer.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
