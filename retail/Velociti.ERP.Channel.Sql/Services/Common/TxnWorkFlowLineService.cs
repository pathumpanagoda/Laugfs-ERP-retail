using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Services.Common;

namespace Retail.ERP.Channel.Sql.Services.Common
{
    public class TxnWorkFlowLineService : ITxnWorkFlowLineService
    {
        private readonly ITxnWorkFlowLineRepository _txnWorkFlowLineRepository;
        private readonly IMapper _mapper;

        public TxnWorkFlowLineService(ITxnWorkFlowLineRepository txnWorkFlowLineRepository, IMapper mapper)
        {
            _txnWorkFlowLineRepository = txnWorkFlowLineRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Domain.Entities.Common.TxnWorkFlowLine>> GetWithPendingLinesAsync(int txnWorkFlowId)
        {
            return await _txnWorkFlowLineRepository.GetWithPendingLinesAsync(txnWorkFlowId);
        }
    }
}
