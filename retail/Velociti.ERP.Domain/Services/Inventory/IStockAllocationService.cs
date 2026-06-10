using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockAllocationService
    {
        Task<IEnumerable<StockAllocationLine>> GetTxnLinesForAllocationManager(int companyId);
        Task AllocateStockAsync(StockAllocation stockAllocation);
        Task DeallocateStockAsync(List<StockAllocation> stockAllocations);
    }
}
