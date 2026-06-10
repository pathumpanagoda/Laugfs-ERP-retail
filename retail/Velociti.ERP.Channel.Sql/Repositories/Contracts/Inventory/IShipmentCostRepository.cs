using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IShipmentCostRepository
    {
        Task SaveAsync(ShipmentCost shipmentCost);
        Task<ShipmentCost> GetByIdAsync(int shipmentCostId);
        Task<ShipmentCost> GetByIdWithLinesAsync(int shipmentCostId);
        Task<IEnumerable<ShipmentCost>> GetAllAsync(int companyId, int userId, DateTime start, DateTime end);
        Task<ShipmentCost> GetByShipmentQualityControlIdAsync(int shipmentQualityControlId);
        Task UpdateHeaderAsync(ShipmentCost shipmentCost);
        Task CancelAsync(ShipmentCost shipmentCost);
        Task SubmitAsync(ShipmentCost shipmentCost);
        Task ReverseAsync(int id, int modifiedUserId);
    }
}
