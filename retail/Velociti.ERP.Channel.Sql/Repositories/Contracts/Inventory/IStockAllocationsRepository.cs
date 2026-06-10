using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockAllocationsRepository
    {
        Task AllocateStockAsync(StockAllocation stockAllocation);
        Task DeallocateStockAsync(List<StockAllocation> stockAllocations);
    }
}
