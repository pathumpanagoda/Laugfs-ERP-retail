using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IInternalOrderLineService  
    {
        Task<IEnumerable<InternalOrderLine>> GetAsync(int internalOrderId, int companyId);
        Task<InternalOrderLine> AddInternalOrderLineAsync(InternalOrderLine internalOrderLine);
    }
}
