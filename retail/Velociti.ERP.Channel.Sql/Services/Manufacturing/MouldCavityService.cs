using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class MouldCavityService : IMouldCavityService
    {
        private readonly IMapper _mapper;
        private readonly IMouldCavitiesRepository _mouldCavitiesRepository;

        public MouldCavityService(IMapper mapper, IMouldCavitiesRepository mouldCavitiesRepository)
        {
            _mapper = mapper;
            _mouldCavitiesRepository = mouldCavitiesRepository;
        }

        public async Task<IEnumerable<MouldCavity>> GetAllAsync(int mouldId)
        {
            return _mapper.Map<IEnumerable<MouldCavity>>(await _mouldCavitiesRepository.GetAllAsync(mouldId));
        }

        public async Task SaveAsync(MouldCavity mouldCavity, int companyId)
        {
            await _mouldCavitiesRepository.SaveAsync(_mapper.Map<Model.MouldCavity>(mouldCavity), companyId);
        }

        public async Task DeleteAsync(int id, int companyId, int userId)
        {
            await _mouldCavitiesRepository.DeleteAsync(id, companyId, userId);
        }

        public async Task<IEnumerable<ShortList>> GetShortListByMachineAsync(int machineId)
        {
            return _mapper.Map<IEnumerable<ShortList>>(await _mouldCavitiesRepository.GetAllByMachineAsync(machineId));
        }

        public async Task<IEnumerable<ShortList>> GetShortListByMachineAndDayLightAsync(int machineId, int dayLightNo)
        {
            return _mapper.Map<IEnumerable<ShortList>>(await _mouldCavitiesRepository.GetAllByMachineAndDayLightAsync(machineId, dayLightNo));
        }
    }
}
