using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class PressLineService : IPressLineService
    {
        private readonly IPressLinesRepository _pressLinesRepository;
        private readonly IMapper _mapper;

        public PressLineService(IPressLinesRepository pressLinesRepository, IMapper mapper)
        {
            _pressLinesRepository = pressLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PressLine>> GetAllAsync(int companyId)
        {
            var items = await _pressLinesRepository.GetAllAsync(companyId);
            var dataItems = _mapper.Map<IEnumerable<PressLine>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<PressLine>> GetActiveAllAsync(int companyId)
        {
            var items = await _pressLinesRepository.GetActiveAllAsync(companyId);
            var dataItems = _mapper.Map<IEnumerable<PressLine>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            var items = await _pressLinesRepository.GetActiveAllAsync(companyId);
            var dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<int> GetMaxWorkerCountAsync(int id)
        {
            var record = await _pressLinesRepository.FindByIdAsync(id);

            var maxWorkerCount = record.Machines.Max(p => p.MaxNumberWorkers);

            return maxWorkerCount ?? 0;
        }
    }
}
