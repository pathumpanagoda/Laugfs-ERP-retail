using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface ITransactionTypeService
    {
        Task<IEnumerable<ShortList>> GetShortListAsync(bool isAll);
    }
}
