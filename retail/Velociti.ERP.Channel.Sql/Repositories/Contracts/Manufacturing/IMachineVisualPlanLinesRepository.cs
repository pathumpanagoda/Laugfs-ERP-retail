using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IMachineVisualPlanLinesRepository
    {
        Task<IEnumerable<Domain.Entities.Manufacturing.MachineVisualPlanLine>> GetActiveAllAsync(DateTime startDate, DateTime endDate, int companyId);
        Task SaveAsync(MachineVisualPlanLine machineVisualPlanLine);
        Task DeleteAsync(int salesOrderLineId);  
        Task<IEnumerable<SalesOrderLine>> GetHeadersAsync(int companyId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<MachineVisualPlanLine>> GetByOrderLineIdAsync(int salesOrderLineId);
        Task<MachineVisualPlanLine> GetByProductionPlanLineAsync(int productionPlanLineId);
        Task ProcessMachineAvailabilityAsync(DateTime date, int userId);
        Task ChangeToSecondaryMachineAsync(MachineVisualPlanLine productionPlanLine);
    }
}
