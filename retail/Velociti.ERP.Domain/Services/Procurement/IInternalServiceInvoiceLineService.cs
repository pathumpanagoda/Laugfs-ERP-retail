using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IInternalServiceInvoiceLineService  
    {
        Task<IEnumerable<InternalServiceInvoiceLine>> GetAsync(int internalServiceInvoiceId);
        Task<InternalServiceInvoiceLine> AddInternalServiceInvoiceLineAsync(InternalServiceInvoiceLine internalServiceInvoiceLine);    
        Task<IEnumerable<InternalServiceInvoiceLine>> GetSubmittedLinesAsync(int companyId);
        Task<IEnumerable<InternalServiceInvoiceLine>> GetSelectedLinesAsync(List<int> internalServiceInvoiceIds, int companyId);  
    }
}
