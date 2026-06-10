using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Common;

namespace Retail.ERP.Channel.Sql.Services.Common
{
    public class WorkFlowLineService : IWorkFlowLineService
    {
        private readonly IWorkFlowLineRepository _workFlowLineRepository;
        private readonly IMapper _mapper;

        public WorkFlowLineService(IWorkFlowLineRepository workFlowLineRepository, IMapper mapper)
        {
            _workFlowLineRepository = workFlowLineRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<WorkFlowLine>> GetAsync(int workFlowId)
        {
            var items = await _workFlowLineRepository.GetAsync(workFlowId);
            var dataItems = _mapper.Map<IEnumerable<WorkFlowLine>>(items);

            return dataItems;
        }
    }
}
