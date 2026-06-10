using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IInternalServiceInvoiceLineDetailService  
    {
        Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetAsync(int grnLineId);
        Task<InternalServiceInvoiceLineDetail> AddInternalServiceInvoiceLineDetailAsync(InternalServiceInvoiceLineDetail internalServiceInvoiceLineDetail);
        Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetSubmittedLineDetailsAsync(int companyId);
        Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetSelectedLineDetailsAsync(List<int> internalServiceInvoiceLineIds, int companyId);
        Task SaveAsync(InternalServiceInvoiceLineDetail internalServiceInvoiceLineDetail);
        Task DeleteAsync(int id);
    }
}
