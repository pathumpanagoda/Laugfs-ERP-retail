using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Sales;

namespace Retail.ERP.Domain.Services.Sales
{
    public interface IPriceListHeadService
    {
        Task<Response<IEnumerable<ShortList>>> GetShortListAsync(int companyId);
    }
}
