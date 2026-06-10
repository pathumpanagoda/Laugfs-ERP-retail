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
    public class InternalOrderLinesRepository : IInternalOrderLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public InternalOrderLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InternalOrderLine>> GetAsync(int internalOrderId)
        {
            var result = await _context.InternalOrderLines
                            .Include(p => p.Product)
                            .Include(p => p.Warehouse)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Include(p => p.BillOfMaterial)
                            .Where(p => p.InternalOrderId == internalOrderId).AsNoTracking().ToListAsync();

            return result;
        }

        public async Task<InternalOrderLine> GetByIdAsync(int internalOrderLineId)
        {
            return await _context.InternalOrderLines.AsNoTracking().FirstAsync(li => li.InternalOrderLineId == internalOrderLineId);
        }

        public async Task SaveAsync(InternalOrderLine internalOrderLine)
        {
            if (internalOrderLine.InternalOrderLineId == default)
            {
                internalOrderLine.CreationDate = DateTime.Now;

                await _context.InternalOrderLines.AddAsync(internalOrderLine);
            }
            else
            {
                _context.InternalOrderLines.Attach(internalOrderLine);

                var entry = _context.Entry(internalOrderLine);

                entry.Property(p => p.BalanceQuantity).IsModified = true;
                entry.Property(p => p.ModifiedUserId).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var line = await _context.InternalOrderLines.FirstAsync(p => p.InternalOrderLineId == id);
            _context.InternalOrderLines.Remove(line);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<InternalOrderLine>> GetSelectedLinesAsync(List<int> internalOrderLineIds)
        {
            return await _context.InternalOrderLines
                                 .Where(li => internalOrderLineIds.Contains(li.InternalOrderLineId))
                                 .Include(li => li.Product)
                                 .Include(li => li.InternalOrder)
                                 .AsNoTracking()
                                 .ToListAsync();
        }
    }
}
