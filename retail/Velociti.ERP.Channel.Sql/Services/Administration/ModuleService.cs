using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class ModuleService : IModuleService
    {
        private readonly IModuleRepository _moduleRepository;
        private readonly IMapper _mapper;

        public ModuleService(IModuleRepository repository, IMapper mapper)
        {
            _moduleRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync()
        {
            var items = await _moduleRepository.GetAllAsync();
            var dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }
    }
}
