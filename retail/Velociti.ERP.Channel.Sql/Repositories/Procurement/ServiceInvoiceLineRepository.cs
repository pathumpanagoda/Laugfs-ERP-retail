using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class ServiceInvoiceLineRepository : IServiceInvoiceLineRepository
    {
        private readonly MarangoniERPContext _context;

        public ServiceInvoiceLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(ServiceInvoiceLine serviceInvoiceLine)
        {
            _context.ServiceInvoiceLines.Attach(serviceInvoiceLine);

            var invoiceLineEntry = _context.Entry(serviceInvoiceLine);

            invoiceLineEntry.Property(il => il.ModifiedUserId).IsModified = true;
            invoiceLineEntry.Property(il => il.GrossValue).IsModified = true;
            invoiceLineEntry.Property(il => il.NetValue).IsModified = true;
            invoiceLineEntry.Property(il => il.Price).IsModified = true;
            invoiceLineEntry.Property(il => il.ServiceDate).IsModified = true;
            invoiceLineEntry.Property(il => il.TaxGroupId).IsModified = true;
            invoiceLineEntry.Property(il => il.TaxValue).IsModified = true;
            invoiceLineEntry.Property(il => il.DiscountValue).IsModified = true;
            invoiceLineEntry.Property(il => il.DiscountPct).IsModified = true;
            invoiceLineEntry.Property(il => il.Quantity).IsModified = true;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int serviceInvoiceLineId)
        {
            ServiceInvoiceLine serviceInvoiceLine = await _context.ServiceInvoiceLines.FirstAsync(il => il.ServiceInvoiceLineId == serviceInvoiceLineId);

            _context.Remove(serviceInvoiceLine);

            await _context.SaveChangesAsync();
        }
    }
}
