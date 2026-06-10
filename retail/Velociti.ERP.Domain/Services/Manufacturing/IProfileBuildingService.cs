using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IProfileBuildingService
    {
        Task<IEnumerable<ProfileBuilding>> GetAllAsync(int companyId, int machineId, DateTime startDate, DateTime endDate);
        Task StockValidationForProfileBuildingAsync(int profileBuildingId, int productionQty);
        Task UpdateEndDateAsync(int profileBuildingId, int productionQty);
        Task<IEnumerable<ProfileBuildingLine>> GetForBarcodePrintAsync(int profileBuildingId, int count);
        Task UpdateBarcodePrintedAsync(List<int> profileBuildingLineIds);
        Task SaveSemifinishedGoodsSequenceAsync(List<ProfileBuildingWarehouseProduct> profileBuildingWarehouseProducts);
    }
}
