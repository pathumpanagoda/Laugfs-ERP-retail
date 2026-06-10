using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IInternalDispatchLineRepository
    {
        Task<IEnumerable<InternalDispatchLine>> GetByHeaderIdAsync(int internalDispatchId);
        Task DeleteAsync(InternalDispatchLine internalDispatchLine);
        Task SaveAsync(InternalDispatchLine internalDispatchLine);
        Task<IEnumerable<InternalDispatchLine>> GetLinesByHeaderIdToSubmitAsync(int internalDispatchId);
        Task<IEnumerable<InternalDispatchLine>> GetAllLinesRelatedToMRNByHeaderIdAsync(int internalDispatchId);
        Task<IEnumerable<Domain.Entities.Inventory.InternalDispatchLineSummary>> GetByLineIdAsync(int internalDispatchId);
        Task<IEnumerable<InternalDispatchLine>> GetAllLinesRelatedToMRNByMRNIdAsync(int mrnId);
    }
}
