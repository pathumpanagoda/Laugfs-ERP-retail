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
    public class ServiceInvoiceSalesInvoicesRepository : IServiceInvoiceSalesInvoicesRepository  
    {
        private readonly MarangoniERPContext _context;

        public ServiceInvoiceSalesInvoicesRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceInvoiceSalesInvoice>> GetAll(int serviceInvoiceId)  
        {
            return await this._context.ServiceInvoiceSalesInvoices.Where(c => c.ServiceInvoiceId == serviceInvoiceId).ToListAsync();
        }

        public async Task SaveAsync(IEnumerable<ServiceInvoiceSalesInvoice> serviceInvoiceSalesInvoices)  
        {

            if (serviceInvoiceSalesInvoices.Count() > 0)
            {  
                var serviceInvoiceId = serviceInvoiceSalesInvoices.FirstOrDefault().ServiceInvoiceId;
                if (serviceInvoiceId > 0)
                {
                    foreach (var item in serviceInvoiceSalesInvoices)
                    {
                        item.CreationDate = DateTime.Now;
                        item.ModifiedUserId = item.ModifiedUserId;
                    }

                    var records = await _context.ServiceInvoiceSalesInvoices.Where(c => c.ServiceInvoiceId == serviceInvoiceId).ToListAsync();
                    _context.ServiceInvoiceSalesInvoices.RemoveRange(records);

                    await this._context.AddRangeAsync(serviceInvoiceSalesInvoices);
                    await this._context.SaveChangesAsync();
                }

            }

        }
    }
}
