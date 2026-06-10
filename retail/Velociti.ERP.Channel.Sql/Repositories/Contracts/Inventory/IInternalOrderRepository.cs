using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IInternalOrderRepository  
    {
        Task<InternalOrder> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Inventory.InternalOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(InternalOrder internalOrder);  
        Task CancelAsync(int internalOrderId, int modifiedUserId);  
        Task SubmitAsync(int internalOrderId, int modifiedUserId);
        Task ConvertAsync(int internalOrderId, int modifiedUserId);
    }
   
}
