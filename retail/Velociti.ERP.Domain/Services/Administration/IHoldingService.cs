using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IHoldingService
    {
        Task<Response<IEnumerable<ShortList>>> GetShortListAsync();
    }
}
