using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IShipmentQualityControlsRepository
    {
        Task<ShipmentQualityControl> FindByIdAsync(int id);
        Task<ShipmentQualityControl> GetByDocNumberAsync(int companyId, string docNumber);
        Task<ShipmentQualityControl> GetByIdWithLinesAsync(int id);
        Task<IEnumerable<Domain.Entities.Inventory.ShipmentQualityControl>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(ShipmentQualityControl shipmentQualityControl);
        Task SubmitAsync(ShipmentQualityControl shipmentQC , bool isZeroCost);
        Task CancelAsync(int id, int modifiedUserId);
        Task ReverseAsync(int id, int modifiedUserId);
        Task ReverseForCostingAsync(int id, int modifiedUserId);
        Task<ShipmentQualityControl> GetByIdToConvertAsync(int shipmentQualityControlId);
        Task ConvertAsync(ShipmentQualityControl shipmentQualityControl);
        Task SubmitForCostingAsync(int id, int userId);
        Task<IEnumerable<ShipmentQualityControl>> GetByIds(IEnumerable<int> ids);
        Task<IEnumerable<ShipmentQualityControl>> GetBySalesReturnDocNumbersAsync(IEnumerable<string> docNumbers, int companyId);
        Task<IEnumerable<ShipmentQualityControl>> GetByGRNIdsAsync(IEnumerable<int?> grnIds);
    }
}
