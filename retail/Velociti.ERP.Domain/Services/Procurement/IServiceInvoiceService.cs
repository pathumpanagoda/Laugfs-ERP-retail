using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IServiceInvoiceService
    {
        Task<IEnumerable<ServiceInvoice>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int supplierId);
        Task SubmitAsync(ServiceInvoice serviceInvoice);
        Task CancelAsync(ServiceInvoice serviceInvoice);
        Task<ServiceInvoice> GetByIdAsync(int serviceInvoiceId);
        Task SaveAsync(ServiceInvoice serviceInvoice);
        Task ReverseAsync(ServiceInvoice serviceInvoice);
    }
}
