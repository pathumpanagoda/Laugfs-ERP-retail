using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IShipmentCostLineService
    {
        Task<IEnumerable<ShipmentCostLine>> GetByHeaderAsync(int shipmentCostId);
        Task<ShipmentCost> SaveAsync(ShipmentCostLine shipmentCostLine);
        Task<ShipmentCost> RemoveAsync(ShipmentCostLine shipmentCostLine);
    }
}
