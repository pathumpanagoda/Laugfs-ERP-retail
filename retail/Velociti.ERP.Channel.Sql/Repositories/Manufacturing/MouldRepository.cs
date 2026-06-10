using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class MouldRepository : IMouldRepository
    {
        private readonly MarangoniERPContext _context;

        public MouldRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(Mould mould)
        {
            if (mould.MouldId == default)
            {
                var dupMuould = await _context.Moulds.FirstOrDefaultAsync(p => p.CompanyId == mould.CompanyId && p.MouldCode == mould.MouldCode);
                if (dupMuould != null)
                    throw new Exception("Mould code already exists.");

                mould.CreationDate = DateTime.Now;
                
                await _context.Moulds.AddAsync(mould);
            }
            else
            {
                var dupMuould = await _context.Moulds.FirstOrDefaultAsync(p => p.CompanyId == mould.CompanyId && p.MouldId != mould.MouldId && p.MouldCode == mould.MouldCode);
                if (dupMuould != null)
                    throw new Exception("Mould code already exists.");

                _context.Moulds.Attach(mould);

                var entry = _context.Entry(mould);
                entry.State = EntityState.Modified;
                entry.Property(p => p.CreationDate).IsModified = false;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Mould>> GetAllAsync(int companyId)
        {
            return await _context.Moulds.Where(m => m.CompanyId == companyId)
                                        .Include(m => m.Category)
                                        .AsNoTracking()
                                        .ToListAsync();
        }

        public async Task<IEnumerable<Mould>> GetActiveAllAsync(int companyId)
        {
            return await _context.Moulds.Include(p => p.Category) 
                                        .Where(m => m.CompanyId == companyId && m.ExpiryDate == null)
                                        .AsNoTracking()
                                        .ToListAsync();
        }

        public async Task ToggleActivationAsync(int mouldId, int? modifiedUserId)
        {
            Mould mould = await _context.Moulds.FirstAsync(m => m.MouldId == mouldId);
            mould.ExpiryDate = mould.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            mould.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
