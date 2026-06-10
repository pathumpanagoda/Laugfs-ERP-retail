using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface ITransactionTypesRepository
    {
        Task<IEnumerable<Domain.Entities.Common.ShortList>> GetShortListAsync(bool isAll);
    }
}
