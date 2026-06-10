using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IInternalServiceInvoicesRepository  
    {
        Task<InternalServiceInvoice> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Procurement.InternalServiceInvoice >> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<int> SaveAsync(InternalServiceInvoice internalServiceInvoice);  
        Task CancelAsync(int internalServiceInvoiceId, int modifiedUserId);
        Task SubmitAsync(int internalServiceInvoiceId, int modifiedUserId);
        Task ReverseAsync(int internalServiceInvoiceId, int modifiedUserId);
    }
}
