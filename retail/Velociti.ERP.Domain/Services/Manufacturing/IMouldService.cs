using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IMouldService
    {
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task SaveAsync(Mould mould);
        Task<IEnumerable<Mould>> GetAllAsync(int companyId);
        Task ToggleActivationAsync(Mould mould);
    }
}
