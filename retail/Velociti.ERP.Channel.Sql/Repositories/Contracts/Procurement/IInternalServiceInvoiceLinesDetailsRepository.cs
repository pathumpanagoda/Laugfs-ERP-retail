using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IInternalServiceInvoiceLineDetailsRepository     
    {
        Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetAsync(int invoiceLineId);
        Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetSubmittedLineDetailsAsync(int companyId);
        Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetSelectedLineDetailsAsync(List<int> internalServiceInvoiceLineDetailIds);
        Task SaveAsync(InternalServiceInvoiceLineDetail internalServiceInvoiceLineDetail);
        Task DeleteAsync(int id);
    }
}
