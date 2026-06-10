using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IServiceInvoiceLineService
    {
        Task SaveAsync(ServiceInvoiceLine serviceInvoiceLine);
        Task DeleteAsync(ServiceInvoiceLine serviceInvoiceLine);
    }
}
