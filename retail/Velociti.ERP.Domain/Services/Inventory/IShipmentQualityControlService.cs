using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IShipmentQualityControlService
    {
        Task<ShipmentQualityControl> FindByIdAsync(int id);
        Task<IEnumerable<ShipmentQualityControl>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(ShipmentQualityControl shipmentQualityControl);
        Task SubmitAsync(int id, int modifiedUserId);
        Task CancelAsync(int id, int modifiedUserId);
        Task ReverseAsync(int id, int modifiedUserId);
        Task ReverseForCostingAsync(int id, int modifiedUserId);
        Task<int> SubmitForCostingAsync(int id, int modifiedUserId);
    }
}
