using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IProfileBuildingRepository
    {
        Task<IEnumerable<Domain.Entities.Manufacturing.ProfileBuilding>> GetAllAsync(int companyId, int machineId, DateTime startDate, DateTime endDate);
        Task StockValidationForProfileBuildingAsync(int profileBuildingId, int productionQty);
        Task UpdateEndDateAsync(int profileBuildingId, int productionQty);
        Task<IEnumerable<Domain.Entities.Manufacturing.ProfileBuildingLine>> GetForBarcodePrintAsync(int profileBuildingId, int count);
        Task UpdateBarcodePrintedAsync(List<int> profileBuildingLineIds);
        Task SaveSemifinishedGoodsSequenceAsync(List<ProfileBuildingWarehouseProduct> profileBuildingWarehouseProducts);
    }
}
