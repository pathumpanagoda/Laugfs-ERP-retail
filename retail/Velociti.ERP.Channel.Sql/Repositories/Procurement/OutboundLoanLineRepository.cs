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
    public class OutboundLoanLineRepository : IOutboundLoanLineRepository
    {
        private readonly MarangoniERPContext context;

        public OutboundLoanLineRepository(MarangoniERPContext context)
        {
            this.context = context;
        }
        public async Task AddRangeAsync(IEnumerable<LoanOrderLine> loanOrderLines)
        {
            await this.context.AddRangeAsync(loanOrderLines);
            await this.context.SaveChangesAsync();
        }

        public async Task<IEnumerable<LoanOrderLine>> GetByHeaderIdAsync(int loanOrderId)
        {
            return await this.context.LoanOrderLines
                                .Include(ol => ol.Product)
                                   .ThenInclude(p => p.DefaultUnitOfMeasure)
                                   .Include(ol => ol.Reason)
                                .Include(ol => ol.DocUnitOfMeasure)
                                .Where(ol => ol.LoanOrderId == loanOrderId)
                                .ToListAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<int> loanOrderLineIds)
        {
            IEnumerable<LoanOrderLine> loanOrderLines = await this.context.LoanOrderLines.Where(eol => loanOrderLineIds.Contains(eol.LoanOrderLineId)).ToListAsync();

            this.context.LoanOrderLines.RemoveRange(loanOrderLines);

            await this.context.SaveChangesAsync();
        }
    }
}
