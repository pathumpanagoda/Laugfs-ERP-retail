using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IShipmentQualityControlReturnService
    {
        Task<ShipmentQualityControlReturn> FindByIdAsync(int id);
        Task<IEnumerable<ShipmentQualityControlReturn>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SubmitAsync(int id, int modifiedUserId);
        Task CancelAsync(int id, int modifiedUserId);
    }
}
