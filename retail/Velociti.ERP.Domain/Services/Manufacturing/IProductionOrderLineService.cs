using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IProductionOrderLineService
    {
        Task<IEnumerable<ProductionOrderLine>> GetAsync(int productionOrderId);
        Task<IEnumerable<ProductionOrderLine>> GetForSemiFinishedAsync(int productionOrderId);
        Task UpdateActualStartDateAsync(int productionOrderId, int machineId);
        Task UpdateActualStartDateWithWarehouseAsync(int productionOrderId, int machineId, string barcode);
        Task UpdateActualEndDateAsync(ProductionOrderLine productionOrderLine);
        Task UpdateActualEndDateTS01Async(ProductionOrderLine productionOrderLine);
        Task UpdateActualEndDateAsync(int productionOrderId);
    }
}
