using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IMachineService
    {
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetMachinesShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetProcessShortListAsync(int companyId);  
        Task<Machine> FindByIdAsync(int id);
        Task<IEnumerable<Machine>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<Machine>> GetAllAsync(int companyId, int userId);  
        Task SaveAsync(Machine machine);
        Task ToggleActivationAsync(int machineId, int modifiedUserId, int companyId);
        Task<IEnumerable<ShortList>> GetMachinesByTypeShortListAsync(int companyId, byte type);
        Task<IEnumerable<Machine>> GetMachinesByTypeAsync(int companyId, byte type);
        Task<IEnumerable<Machine>> GetMachinesByPressLineAsync(int companyId, int pressLineId);  
        Task<IEnumerable<MachineMould>> GetMachinesMouldsListAsync();
        Task<IEnumerable<Machine>> GetMachinesByTypeAsync(int companyId, byte type, bool isBarcodePrinting);
        Task<IEnumerable<ShortList>> GetProfileMachinesShortListAsync(int companyId);
        Task<IEnumerable<Machine>> GetMachinesByTypeWithoutProfileAsync(int companyId, byte type);
    }
}
