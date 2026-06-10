using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class TransactionTypeService : ITransactionTypeService
    {
        private readonly ITransactionTypesRepository _transactionTypesRepository;

        public TransactionTypeService(ITransactionTypesRepository transactionTypesRepository)
        {
            _transactionTypesRepository = transactionTypesRepository;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(bool isAll)
        {
            return await _transactionTypesRepository.GetShortListAsync(isAll);
        }
    }
}
