using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class InternalServiceInvoiceLinesRepository : IInternalServiceInvoiceLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public InternalServiceInvoiceLinesRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLine>> GetAsync(int internalServiceInvoiceId)
        {
            var result = await _context.InternalServiceInvoiceLines
                            .Include(p => p.Product)
                            .Include(p => p.InternalServiceInvoiceLineDetails)
                            .Where(p => p.InternalServiceInvoiceId == internalServiceInvoiceId).ToListAsync();  

            return result;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLine>> GetSubmittedLinesAsync(int companyId)
        {
            var result = await _context.InternalServiceInvoiceLines
                            .Include(p => p.Product)
                            .Include(p => p.InternalServiceInvoice)
                            .Where(p => p.InternalServiceInvoice.SubmittedDate != null && p.InternalServiceInvoice.CompanyId == companyId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLine>> GetSelectedLinesAsync(List<int> internalServiceInvoiceIds)  
        {
            var result = await _context.InternalServiceInvoiceLines
                            .Include(p => p.Product)
                            .Include(p => p.InternalServiceInvoice)
                            .Where(p => internalServiceInvoiceIds.Contains(p.InternalServiceInvoiceId.Value)).ToListAsync();

            return result;
        }
    }
}
