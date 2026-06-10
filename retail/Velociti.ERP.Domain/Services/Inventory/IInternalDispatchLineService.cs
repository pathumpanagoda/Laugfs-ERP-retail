using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IInternalDispatchLineService
    {
        Task<IEnumerable<InternalDispatchLine>> GetByHeaderIdAsync(int internalDispatchId);
        Task SaveAsync(InternalDispatchLine internalDispatchLine);
        Task DeleteAsync(InternalDispatchLine internalDispatchLine);
        Task<IEnumerable<InternalDispatchLineSummary>> GetByLineIdAsync(int internalDispatchId);
    }
}
