using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IInternalOrderService
    {
        Task<InternalOrder> FindByIdAsync(int id);
        Task<IEnumerable<InternalOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(InternalOrder internalOrder);  
        Task CancelAsync(int internalOrderId, int modifiedUserId);
        Task SubmitAsync(int internalOrderId, int modifiedUserId);
        Task ConvertAsync(int internalOrderId, int modifiedUserId);
    }
}
