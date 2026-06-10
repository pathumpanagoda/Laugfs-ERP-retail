using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Common
{
    public interface ITxnWorkFlowLineRepository
    {
        Task<IEnumerable<Domain.Entities.Common.TxnWorkFlowLine>> GetWithPendingLinesAsync(int txnWorkFlowId);
    }
}
