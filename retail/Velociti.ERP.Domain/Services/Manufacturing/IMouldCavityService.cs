using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IMouldCavityService
    {
        Task<IEnumerable<MouldCavity>> GetAllAsync(int mouldId);
        Task SaveAsync(MouldCavity mouldCavity, int companyId);
        Task DeleteAsync(int id, int companyId, int userId);
        Task<IEnumerable<ShortList>> GetShortListByMachineAsync(int machineId);
        Task<IEnumerable<ShortList>> GetShortListByMachineAndDayLightAsync(int machineId, int dayLightNo);

    }
}
