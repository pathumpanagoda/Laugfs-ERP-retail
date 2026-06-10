using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IInternalDispatchLineDetailRepository
    {
        Task<IEnumerable<InternalDispatchLineDetail>> GetByHeaderIdAsync(int lineId);
        Task DeleteByIdsAsync(IEnumerable<int> lineDetailIds);
        Task UpdateRangeAsync(IEnumerable<InternalDispatchLineDetail> internalDispatchLineDetails);
        Task RemoveRangeAsync(IEnumerable<InternalDispatchLineDetail> internalDispatchLineDetails);
        Task SaveAsync(InternalDispatchLineDetail internalDispatchLineDetail);
    }
}
