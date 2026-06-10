using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing  
{
    public interface IMachineMouldService
    {
        Task<Response<IEnumerable<MachineMould>>> GetAllAsync(int companyId, int machineId);    
        Task ToggleActivationAsync(int machineId, int mouldId, int loggedInUserId);
        Task SaveAsync(List<MachineMould> machineMoulds, int userId);
        Task RemoveMouldAsync(int id, int userId);
    }
}
