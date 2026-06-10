using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IInternalOrderLinesRepository  
    {
        Task<IEnumerable<InternalOrderLine>> GetAsync(int internalOrderId);
        Task<InternalOrderLine> GetByIdAsync(int internalOrderLineId);
        Task SaveAsync(InternalOrderLine internalOrderLine);  
        Task DeleteAsync(int id);
        Task<IEnumerable<InternalOrderLine>> GetSelectedLinesAsync(List<int> internalOrderLineIds);
    }
}
