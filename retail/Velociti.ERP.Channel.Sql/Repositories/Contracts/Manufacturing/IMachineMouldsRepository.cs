using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using static Retail.ERP.Domain.Entities.Manufacturing.MachineMould;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IMachineMouldsRepository
    {
        Task<IEnumerable<Domain.Entities.Manufacturing.MachineMould>> GetAllAsync(int companyId, int machineId);    
        Task ToggleActivationAsync(int machineId, int mouldId, int loggedInUserId);
        Task SaveAsync(List<MachineMould> machineMoulds, int userId);
        Task RemoveMouldAsync(int id, int userId);
    }
}
