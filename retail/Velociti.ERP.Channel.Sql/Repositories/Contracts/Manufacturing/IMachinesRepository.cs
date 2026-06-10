using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IMachinesRepository
    {
        Task<Machine> FindByIdAsync(int id);
        Task<int> FindMaxWorkersPerShiftAsync(int pressLineId);
        Task<int> FindMaxWorkersPerShiftByPressLineAsync(int machineId);
        Task<IEnumerable<Machine>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<Machine>> GetActiveMachinesAsync(int companyId);
        Task<IEnumerable<Machine>> GetActiveProcessesAsync(int companyId);  
        Task<IEnumerable<Domain.Entities.Manufacturing.Machine>> GetAllAsync(int companyId, int userId);  
        Task SaveAsync(Machine machine);
        Task ToggleActivationAsync(int machineId, int modifiedUserId, int companyId);
        Task<IEnumerable<Machine>> GetActiveMachinesByTypeAsync(int companyId, byte type);
        Task<IEnumerable<Machine>> GetActiveMachinesByPressLineAsync(int companyId, int pressLineId);    
        Task<IEnumerable<MachineMould>> GetMachinesMouldsListAsync();
    }
}
