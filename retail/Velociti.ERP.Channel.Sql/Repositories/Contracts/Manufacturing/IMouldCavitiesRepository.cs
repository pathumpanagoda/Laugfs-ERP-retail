using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IMouldCavitiesRepository
    {
        Task<IEnumerable<MouldCavity>> GetAllAsync(int mouldId);
        Task SaveAsync(MouldCavity mouldCavity, int companyId);
        Task DeleteAsync(int id, int companyId, int userId);
        Task<IEnumerable<MouldCavity>> GetAllByMachineAsync(int machineId);
        Task<IEnumerable<MouldCavity>> GetAllByMachineAndDayLightAsync(int machineId, int dayLightNo);
        Task<MouldCavity> GetByIdAsync(int cavityId);
    }
}
