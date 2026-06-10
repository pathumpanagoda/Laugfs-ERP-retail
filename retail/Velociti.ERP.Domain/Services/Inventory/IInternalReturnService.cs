using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IInternalReturnService
    {
        Task<InternalReturn> FindByIdAsync(int id);
        Task<IEnumerable<InternalReturn>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(InternalReturn internalReturn);  
        Task CancelAsync(int internalReturnId, int modifiedUserId);
        Task SubmitAsync(int internalReturnId, int modifiedUserId);
        Task ReversedAsync(int internalReturnId, int modifiedUserId);
    }
}
