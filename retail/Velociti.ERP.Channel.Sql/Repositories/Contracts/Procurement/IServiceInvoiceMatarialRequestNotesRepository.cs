using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
   public interface IServiceInvoiceMatarialRequestNotesRepository
    {
        Task SaveAsync(IEnumerable<ServiceInvoiceMatarialRequestNote> serviceInvoiceMatarialRequestNotes);
        Task<IEnumerable<ServiceInvoiceMatarialRequestNote>> GetAll(int InternalServiceInvoiceId);
    }
}
