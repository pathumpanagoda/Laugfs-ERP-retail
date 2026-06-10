using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IProductionOrderLineDetailService
    {
        Task<IEnumerable<ProductionOrderLineDetail>> GetProductLinesAsync(int productionOrderLineId);
        Task<IEnumerable<MachineOverhead>> GetMachineOverheadsAsync(int productionOrderLineId);
        Task<IEnumerable<MachineOverhead>> GetMachineOverheadsForSemiFinishedAsync(int productionOrderLineId);
        Task<IEnumerable<AllocatedEmployee>> GetAllocatedEmployeesAsync(int productionOrderLineId);
        Task<IEnumerable<ProductionOrderLineDetail>> GetByProductionOrderAndMachineAsync(int productionOrderId, int machineId, byte productCategoryEnum);
        Task UpdateBarcodeAndQtyAsync(List<ProductionOrderLineDetail> productionOrderLineDetails);
    }
}
