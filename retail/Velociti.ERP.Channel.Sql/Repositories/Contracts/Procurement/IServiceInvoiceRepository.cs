using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IServiceInvoiceRepository
    {
        Task<ServiceInvoice> GetByIdAsync(int serviceInvoiceId);
        Task<IEnumerable<ServiceInvoice>> GetByIds(IEnumerable<int> ids);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int supplierId);
        Task SaveAsync(ServiceInvoice serviceInvoice);
        Task<IEnumerable<ServiceInvoice>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate);
        Task SubmitAsync(ServiceInvoice serviceInvoice);
        Task CancelAsync(int serviceInvoiceId, int modifiedUserId);
        Task ReverseAsync(int serviceInvoiceId, int? modifiedUserId);
        Task<IEnumerable<ServiceInvoice>> GetByOrderIdAsync(int serviceOrderId);
    }
}
