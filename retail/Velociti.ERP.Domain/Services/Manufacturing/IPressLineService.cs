using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IPressLineService
    {
        Task<IEnumerable<PressLine>> GetAllAsync(int companyId);
        Task<IEnumerable<PressLine>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<int> GetMaxWorkerCountAsync(int id);
    }
}
