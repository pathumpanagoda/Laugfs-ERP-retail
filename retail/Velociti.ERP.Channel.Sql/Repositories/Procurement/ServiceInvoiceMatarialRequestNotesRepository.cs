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
    public class ServiceInvoiceMatarialRequestNotesRepository : IServiceInvoiceMatarialRequestNotesRepository
    {
        private readonly MarangoniERPContext _context;
        public ServiceInvoiceMatarialRequestNotesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceInvoiceMatarialRequestNote>> GetAll(int InternalServiceInvoiceId)
        {
            return await this._context.ServiceInvoiceMatarialRequestNotes.Where(c => c.InternalServiceInvoiceId == InternalServiceInvoiceId).ToListAsync();
        }

        public async Task SaveAsync(IEnumerable<ServiceInvoiceMatarialRequestNote> serviceInvoiceMatarialRequestNotes)
        {
        
            if(serviceInvoiceMatarialRequestNotes.Count()> 0)
            {
                var serviceInvoiceId = serviceInvoiceMatarialRequestNotes.FirstOrDefault().InternalServiceInvoiceId;
                if(serviceInvoiceId > 0)
                {
                    foreach (var item in serviceInvoiceMatarialRequestNotes)
                    {
                        item.CreationDate = DateTime.Now;
                        item.CreatedUserId = item.ModifiedUserId;
                    }

                    var records = await _context.ServiceInvoiceMatarialRequestNotes.Where(c => c.InternalServiceInvoiceId == serviceInvoiceId).ToListAsync();
                     _context.ServiceInvoiceMatarialRequestNotes.RemoveRange(records);

                    await this._context.AddRangeAsync(serviceInvoiceMatarialRequestNotes);
                    await this._context.SaveChangesAsync();
                }

            }
            
        }
    }
}
