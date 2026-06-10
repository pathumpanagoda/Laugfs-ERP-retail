using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Repositories.Administration
{
    public class DivisionsRepository : IDivisionsRepository
    {
        private readonly MarangoniERPContext _context;

        public DivisionsRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<Division> FindByCodeAsync(string code)
        {
            return await _context.Divisions.FirstOrDefaultAsync(c => c.DivisionCode == code);
        }

        public async Task<Division> FindByIdAsync(int divisionId)
        {
            return await _context.Divisions.FirstOrDefaultAsync(c => c.DivisionId == divisionId);
        }

        public async Task<IEnumerable<Division>> GetActiveAllAsync()
        {
            return await _context.Divisions.Where(p => p.ExpiryDate == null).ToListAsync();
        }
        
        public async Task<IEnumerable<Division>> GetForAssignUserAsync(int userId, int departmentId)
        {
            var result = from c in _context.Divisions
                         join uc in _context.UserDivisions on new { A = c.DivisionId, B = userId } equals new { A = uc.DivisionId, B = uc.UserId } into uc_join
                         from uc in uc_join.DefaultIfEmpty()
                         where uc == null
                            && c.DepartmentId == departmentId
                            && c.ExpiryDate == null
                         select c;

            return await result.ToListAsync();
        }

        public async Task SaveAsync(Division division)
        {
            if (division.DivisionId == default)
            {
                division.CreationDate = DateTime.Now;
                await _context.Divisions.AddAsync(division);
            }
            else
            {
                _context.Divisions.Attach(division);
                _context.Entry(division).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int divisionId, int? modifiedUserId)
        {
            Division division = await _context.Divisions.FirstAsync(d => d.DivisionId == divisionId);

            division.ExpiryDate = division.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            division.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
