using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using System.Transactions;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class InternalServiceInvoiceLineDetailsRepository : IInternalServiceInvoiceLineDetailsRepository
    {
        private readonly MarangoniERPContext _context;

        public InternalServiceInvoiceLineDetailsRepository(MarangoniERPContext context)  
        {
            _context = context;
        }  

        public async Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetAsync(int invoiceLineId)    
        {
            var result = await _context.InternalServiceInvoiceLineDetails
                            .Include(p => p.UnitOfMeasure)
                            .Include(p => p.Product)
                            .Where(p => p.InternalServiceInvoiceLineId == invoiceLineId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetSubmittedLineDetailsAsync(int companyId)
        {
            var result = await _context.InternalServiceInvoiceLineDetails
                            .Include(p => p.Product)
                            .Include(p => p.InternalServiceInvoiceLine.InternalServiceInvoice)
                            .Where(p => p.InternalServiceInvoiceLine.InternalServiceInvoice.SubmittedDate != null && p.InternalServiceInvoiceLine.InternalServiceInvoice.CompanyId == companyId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetSelectedLineDetailsAsync(List<int> internalServiceInvoiceLineIds)  
        {
            var result = await _context.InternalServiceInvoiceLineDetails
                            .Include(p => p.Product)
                            .Include(p => p.InternalServiceInvoiceLine)
                            .Where(p => internalServiceInvoiceLineIds.Contains(p.InternalServiceInvoiceLineId.Value)).ToListAsync();

            return result;
        }

        public async Task SaveAsync(InternalServiceInvoiceLineDetail internalServiceInvoiceLineDetail)
        {
            try
            {
                internalServiceInvoiceLineDetail.CreatedUserId = internalServiceInvoiceLineDetail.ModifiedUserId;
                internalServiceInvoiceLineDetail.CreationDate = DateTime.Now;

                _context.InternalServiceInvoiceLineDetails.Add(internalServiceInvoiceLineDetail);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.InternalServiceInvoiceLineDetails.SingleAsync(p => p.InternalServiceInvoiceLineDetailId == id);
            _context.InternalServiceInvoiceLineDetails.Remove(record);
            await _context.SaveChangesAsync();
        }
    }
}
