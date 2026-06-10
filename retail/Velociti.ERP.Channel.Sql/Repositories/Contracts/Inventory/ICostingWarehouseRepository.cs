using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface ICostingWarehouseRepository
    {
        Task UpdateRangeAsync(IEnumerable<CostingWarehous> costingWarehouses, int? modifiedUserId);
        Task<IEnumerable<CostingWarehous>> GetByHeaderAsync(int shipmentCostId);
    }
}
