using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class MachineService : IMachineService
    {
        private readonly IMachinesRepository _machinesRepository;
        private readonly IMapper _mapper;

        public MachineService(IMachinesRepository machinesRepository, IMapper mapper)
        {
            _machinesRepository = machinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetMachinesShortListAsync(int companyId)  
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveMachinesAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetProcessShortListAsync(int companyId)  
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveProcessesAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetMachinesByTypeShortListAsync(int companyId, byte type)
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveMachinesByTypeAsync(companyId, type);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetProfileMachinesShortListAsync(int companyId)
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveMachinesAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items.Where(p => p.IsProfile == true));

            return dataItems;
        }

        public async Task<IEnumerable<Machine>> GetMachinesByTypeAsync(int companyId, byte type)
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveMachinesByTypeAsync(companyId, type);
            IEnumerable<Machine> dataItems = _mapper.Map<IEnumerable<Machine>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<Machine>> GetMachinesByTypeAsync(int companyId, byte type, bool isBarcodePrinting)
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveMachinesByTypeAsync(companyId, type);
            IEnumerable<Machine> dataItems = _mapper.Map<IEnumerable<Machine>>(items.Where(p => p.IsBarcodePrinting == isBarcodePrinting && (p.IsProfile == null || p.IsProfile == false)));

            return dataItems;
        }

        public async Task<IEnumerable<Machine>> GetMachinesByTypeWithoutProfileAsync(int companyId, byte type)
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveMachinesByTypeAsync(companyId, type);
            IEnumerable<Machine> dataItems = _mapper.Map<IEnumerable<Machine>>(items.Where(p => p.IsProfile == null || p.IsProfile == false));

            return dataItems;
        }

        public async Task<IEnumerable<Machine>> GetMachinesByPressLineAsync(int companyId, int pressLineId)
        {
            IEnumerable<Model.Machine> items = await _machinesRepository.GetActiveMachinesByPressLineAsync(companyId, pressLineId);
            IEnumerable<Machine> dataItems = _mapper.Map<IEnumerable<Machine>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<MachineMould>> GetMachinesMouldsListAsync()
        {
            IEnumerable<Model.MachineMould> items = await _machinesRepository.GetMachinesMouldsListAsync();
            IEnumerable<MachineMould> dataItems = _mapper.Map<IEnumerable<MachineMould>>(items);

            return dataItems;
        }

        public async Task<Machine> FindByIdAsync(int id)
        {
            var item = await _machinesRepository.FindByIdAsync(id);
            item.StandardRate = item.StandardRate ?? 0;
            item.LabourRate = item.LabourRate ?? 0;
            var dataItem = _mapper.Map<Machine>(item);

            return dataItem;
        }
        public async Task<IEnumerable<Machine>> GetActiveAllAsync(int companyId)
        {
            var items = await _machinesRepository.GetActiveAllAsync(companyId);
            var dataItems = _mapper.Map<IEnumerable<Machine>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<Machine>> GetAllAsync(int companyId, int userId)  
        {
            var items = await _machinesRepository.GetAllAsync(companyId, userId);
            var dataItems = _mapper.Map<IEnumerable<Machine>>(items);

            return dataItems;
        }
        public async Task SaveAsync(Machine machine)  
        {
            Model.Machine dataItem = _mapper.Map<Model.Machine>(machine);

            await _machinesRepository.SaveAsync(dataItem);
        }

        public async Task ToggleActivationAsync(int machineId, int modifiedUserId, int companyId)
        {
            await _machinesRepository.ToggleActivationAsync(machineId, modifiedUserId, companyId);
        }
    }
}
