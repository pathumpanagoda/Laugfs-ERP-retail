using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class ExchangeOrderLineRepository : IExchangeOrderLineRepository
    {
        private readonly MarangoniERPContext _context;

        public ExchangeOrderLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task AddRangeAsync(IEnumerable<ExchangeOrderLine> exchangeOrderLines)
        {
            await _context.AddRangeAsync(exchangeOrderLines);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ExchangeOrderLine>> GetByHeaderIdAsync(int exchangeOrderId)
        {
            return await _context.ExchangeOrderLines
                                 .Include(ol => ol.Product)
                                    .ThenInclude(p => p.DefaultUnitOfMeasure)
                                 .Include(ol => ol.Reason)
                                 .Include(ol => ol.DocUnitOfMeasure)
                                 .Where(ol => ol.ExchangeOrderId == exchangeOrderId)
                                 .ToListAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<int> exchangeOrderLineIds)
        {
            IEnumerable<ExchangeOrderLine> exchangeOrderLines = await _context.ExchangeOrderLines.Where(eol => exchangeOrderLineIds.Contains(eol.ExchangeOrderLineId)).ToListAsync();
            
            _context.ExchangeOrderLines.RemoveRange(exchangeOrderLines) ;

            await _context.SaveChangesAsync();
        }
    }
}
