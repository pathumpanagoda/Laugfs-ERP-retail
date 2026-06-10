using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IShipmentQualityControlReturnsRepository
    {
        Task<ShipmentQualityControlReturn> FindByIdAsync(int id);
        Task<ShipmentQualityControlReturn> GetByDocNumberAsync(int companyId, string docNumber);
        Task<IEnumerable<Domain.Entities.Inventory.ShipmentQualityControlReturn>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SubmitAsync(ShipmentQualityControlReturn shipmentQCReturn);
        Task CancelAsync(int id, int modifiedUserId);
        Task SaveAsync(ShipmentQualityControlReturn shipmentQualityControlReturn);
        Task GenerateAsync(int shipmentQualityControlId, int userId);
    }
}
