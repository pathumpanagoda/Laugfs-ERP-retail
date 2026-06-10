using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IProductionOrderLinesRepository
    {
        Task<IEnumerable<ProductionOrderLine>> GetAsync(int productionOrderId);
        Task<ProductionOrderLine> GetByIdAsync(int productionOrderLineId);
        Task UpdateActualStartDateAsync(int productionOrderId, int machineId);
        Task UpdateActualStartDateWithWarehouseAsync(int productionOrderId, int machineId, string barcode);
        Task<IEnumerable<Domain.Entities.Manufacturing.AllocatedEmployee>> GetAllocatedEmployeesAsync(ProductionOrderLine productionOrderLine);
        Task<IEnumerable<Domain.Entities.Manufacturing.MachineOverhead>> GetMachineOverheadsAsync(ProductionOrderLine productionOrderLine);
        Task UpdateActualEndDateAsync(ProductionOrderLine productionOrderLine, string barcode);
        Task UpdateActualEndDateTS01Async(ProductionOrderLine productionOrderLine, string barcode);
    }
}
