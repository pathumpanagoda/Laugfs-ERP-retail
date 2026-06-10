using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement  
{
    public interface IInternalServiceInvoiceService  
    {
        Task<InternalServiceInvoice> FindByIdAsync(int id);
        Task<IEnumerable<InternalServiceInvoice>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<int> SaveAsync(InternalServiceInvoice internalServiceInvoice);  
        Task CancelAsync(int internalServiceInvoiceId, int modifiedUserId);  
        Task SubmitAsync(int internalServiceInvoiceId, int modifiedUserId);
        Task ReverseAsync(int internalServiceInvoiceId, int modifiedUserId);
    }
}
