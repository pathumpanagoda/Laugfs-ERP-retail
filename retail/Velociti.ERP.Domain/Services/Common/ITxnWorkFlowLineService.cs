using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Domain.Services.Common
{
    public interface ITxnWorkFlowLineService
    {
        Task<IEnumerable<Domain.Entities.Common.TxnWorkFlowLine>> GetWithPendingLinesAsync(int txnWorkFlowId);
    }
}
