using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IInternalServiceInvoiceLinesRepository  
    {
        Task<IEnumerable<InternalServiceInvoiceLine>> GetAsync(int internalServiceInvoiceId);  
        Task<IEnumerable<InternalServiceInvoiceLine>> GetSubmittedLinesAsync(int companyId);
        Task<IEnumerable<InternalServiceInvoiceLine>> GetSelectedLinesAsync(List<int> internalServiceInvoiceLineIds);  
    }
}
