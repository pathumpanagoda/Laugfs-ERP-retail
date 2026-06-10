using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IShipmentCostLineRepository
    {
        Task SaveAsync(ShipmentCostLine shipmentCostLine);
        Task<IEnumerable<ShipmentCostLine>> GetByHeaderIdAsync(int shipmentCostId);
        Task RemoveAsync(ShipmentCostLine shipmentCostLine);
        Task<IEnumerable<ShipmentCostLine>> GetByShipmentCostLineIds(IEnumerable<int> shipmentCostLineIds);
    }
}
