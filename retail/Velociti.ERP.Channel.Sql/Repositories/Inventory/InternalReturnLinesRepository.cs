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
    public class InternalReturnLinesRepository : IInternalReturnLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public InternalReturnLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InternalReturnLine>> GetAsync(int internalReturnId)
        {
            var result = await _context.InternalReturnLines
                            .Include(p => p.Product)
                            .Include(p => p.Warehouse)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Where(p => p.InternalReturnId == internalReturnId).ToListAsync();

            return result;
        }

        public async Task SaveAsync(InternalReturnLine internalReturnLine)  
        {
            var line = await _context.InternalReturnLines.Include(ql => ql.InternalReturn).FirstAsync(ql => ql.InternalReturnLineId == internalReturnLine.InternalReturnLineId);

            line.ModifiedUserId = internalReturnLine.ModifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var line = await _context.InternalReturnLines.FirstAsync(p => p.InternalReturnLineId == id);
            _context.InternalReturnLines.Remove(line);
            await _context.SaveChangesAsync();
        }
    }
}
