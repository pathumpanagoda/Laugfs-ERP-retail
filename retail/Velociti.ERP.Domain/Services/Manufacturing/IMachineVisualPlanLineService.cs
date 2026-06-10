using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IMachineVisualPlanLineService
    {
        Task<IEnumerable<MachineVisualPlanLine>> GetActiveAllAsync(DateTime startDate, DateTime endDate, int companyId);
        Task SaveAsync(MachineVisualPlanLine machineVisualPlanLine);
        Task<IEnumerable<MachineVisualPlanLine>> GetByOrderLineIdAsync(int salesOrderLineId);
        Task ProcessMachineAvailabilityAsync(DateTime date, int userId);
        Task ChangeToSecondaryMachineAsync(MachineVisualPlanLine productionPlanLine);
    }
}
