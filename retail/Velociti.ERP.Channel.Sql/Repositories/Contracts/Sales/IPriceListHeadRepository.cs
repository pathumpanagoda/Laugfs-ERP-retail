using Retail.ERP.Channel.Sql.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Sales
{
    public interface IPriceListHeadRepository
    {
        Task<IEnumerable<PriceListHead>> GetActiveAllByTypeAsync(int companyId);
    }
}
