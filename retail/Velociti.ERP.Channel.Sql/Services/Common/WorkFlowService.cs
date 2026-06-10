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
    public class WorkFlowService : IWorkFlowService
    {
        private readonly IWorkFlowRepository _workFlowRepository;
        private readonly IMapper _mapper;

        public WorkFlowService(IWorkFlowRepository workFlowRepository, IMapper mapper)
        {
            _workFlowRepository = workFlowRepository;
            _mapper = mapper;
        }

        public async Task<WorkFlow> FindByIdAsync(int workFlowId)
        {
            return _mapper.Map<WorkFlow>(await _workFlowRepository.FindByIdAsync(workFlowId));
        }

        public async Task<IEnumerable<WorkFlow>> GetAllAsync(int companyId, int userId)
        {
            var items = await _workFlowRepository.GetAllAsync(companyId, userId);
            IEnumerable<WorkFlow> dataItems = _mapper.Map<IEnumerable<WorkFlow>>(items);

            return dataItems;
        }

        public async Task SaveAsync(WorkFlow workFlow)
        {
            await _workFlowRepository.SaveAsync(_mapper.Map<Model.WorkFlow>(workFlow));
        }

        public async Task ToggleActivationAsync(int customerId, int modifiedUserId)
        {
            await _workFlowRepository.ToggleActivationAsync(customerId, modifiedUserId);
        }

        public async Task SubmitAsync(int id, int modifiedUserId)
        {
            await _workFlowRepository.SubmitAsync(id, modifiedUserId);
        }
    }
}
