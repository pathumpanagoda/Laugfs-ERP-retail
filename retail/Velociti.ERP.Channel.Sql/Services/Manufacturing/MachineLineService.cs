using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing  
{
    public class MachineLineService : IMachineLineService
    {
        private readonly IMachineLinesRepository _machineLinesRepository;
        private readonly ISupportDataRepository _supportDataRepository;
        private readonly IMapper _mapper;

        public MachineLineService(IMachineLinesRepository machineLinesRepository 
            , ISupportDataRepository supportDataRepository
            , IMapper mapper)
        {
            _machineLinesRepository = machineLinesRepository;
            _supportDataRepository = supportDataRepository;
            _mapper = mapper;
        }

        public async Task<MachineLine> AddMachineLineAsync(MachineLine machineLine)  
        {
            var overheadInformation = await _supportDataRepository.FindByIdAsync(machineLine.OverheadInformationId.Value);
            machineLine.OverheadInformationName = overheadInformation.SupportDataDescription;
            return machineLine;
        }

        public async Task<IEnumerable<MachineLine>> GetAsync(int machineId)
        {
            var items = await _machineLinesRepository.GetAsync(machineId);
            IEnumerable<MachineLine> dataItems = _mapper.Map<IEnumerable<MachineLine>>(items);

            return dataItems;  
        }
    }
}
