using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IInternalReturnRepository  
    {
        Task<InternalReturn> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Inventory.InternalReturn>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<InternalReturn>> GetAllByInternalDispatchAsync(string refDocNumber);
        Task SaveAsync(InternalReturn internalReturn);  
        Task CancelAsync(int internalReturnId, int modifiedUserId);
        Task SubmitAsync(InternalReturn internalReturn);
        Task ReverseAsync(int internalReturnId, int modifiedUserId);
    }
   
}
