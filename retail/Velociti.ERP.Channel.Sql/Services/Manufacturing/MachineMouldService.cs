using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.HR  
{
    public class MachineMouldService : IMachineMouldService
    {
        private readonly IMachineMouldsRepository _machineMouldsRepository;  
        private readonly IMapper _mapper;

        public MachineMouldService(IMachineMouldsRepository repository  
            , IMapper mapper)
        {
            _machineMouldsRepository = repository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<MachineMould>>> GetAllAsync(int companyId, int machineId)  
        {
            IEnumerable<MachineMould> dataItems = await _machineMouldsRepository.GetAllAsync(companyId, machineId);

            return new Response<IEnumerable<MachineMould>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(List<MachineMould> machineMoulds, int userId)
        {
            await _machineMouldsRepository.SaveAsync(_mapper.Map<List<Model.MachineMould>>(machineMoulds), userId);
        }

        public async Task ToggleActivationAsync(int machineId, int mouldId, int loggedInUserId)
        {
            await _machineMouldsRepository.ToggleActivationAsync(machineId, mouldId, loggedInUserId);
        }

        public async Task RemoveMouldAsync(int id, int userId)
        {
            await _machineMouldsRepository.RemoveMouldAsync(id, userId);
        }
    }
}
