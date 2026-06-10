using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Repositories.Administration
{
    public class DesignationsRepository : IDesignationsRepository
    {
        private readonly MarangoniERPContext _context;

        public DesignationsRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Designation>> GetHierarchyAsync(int companyId)
        {
            var records = await _context.Designations.Where(p=> p.CompanyId == companyId).ToListAsync();

            return records;
        }

        public async Task<IEnumerable<Designation>> GetActiveAllAsync(int companyId)
        {
            var records = await _context.Designations.Where(p => p.CompanyId == companyId && p.ExpiryDate == null).ToListAsync();

            return records;
        }

        public async Task<Designation> FindByCodeAsync(string code)
        {
            return await _context.Designations.FirstOrDefaultAsync(d => d.DesignationCode == code);
        }

        public async Task SaveAsync(Designation designation)
        {
            if (designation.DesignationId == default)
            {
                designation.CreationDate = DateTime.Now;
                await _context.Designations.AddAsync(designation);
            }
            else
            {
                _context.Designations.Attach(designation);
                _context.Entry(designation).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int id)
        {
            Designation designation = await _context.Designations.FirstAsync(c => c.DesignationId == id);

            designation.ExpiryDate = designation.ExpiryDate == null ? DateTime.Now : (DateTime?)null;

            await _context.SaveChangesAsync();
        }
    }
}
