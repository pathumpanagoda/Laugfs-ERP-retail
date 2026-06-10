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
    public class PressLinesRepository : IPressLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public PressLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PressLine>> GetAllAsync(int companyId)
        {
            return await _context.PressLines.Where(m => m.CompanyId == companyId)
                                        .AsNoTracking()
                                        .ToListAsync();
        }

        public async Task<IEnumerable<PressLine>> GetActiveAllAsync(int companyId)
        {
            return await _context.PressLines.Where(m => m.CompanyId == companyId && m.ExpiryDate == null)
                                        .AsNoTracking()
                                        .ToListAsync();
        }

        public async Task<PressLine> FindByIdAsync(int id)
        {
            return await _context.PressLines.Include(p => p.Machines).FirstAsync(m => m.PressLineId == id);
        }
    }
}
