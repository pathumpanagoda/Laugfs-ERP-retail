using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IShipmentCostService
    {
        Task<ShipmentCost> GetByIdAsync(int shipmentCostId);
        Task SaveAsync(ShipmentCost shipmentCost);
        Task<IEnumerable<ShipmentCost>> GetAllAsync(int companyId, int userId, DateTime start, DateTime end);
        Task CancelAsync(ShipmentCost shipmentCost);
        Task SubmitAsync(ShipmentCost shipmentCost);
        Task ReverseAsync(int id, int modifiedUserId);
        Task<int> ConvertShipmentCostLinesToPaymentAdviceAsync(ShipmentCostLinesToConvert shipmentCostLinesToConvert);
    }
}
