using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Velociti.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Velociti.ERP.Domain.Entities.Common;
using Velociti.ERP.Domain.Services.Administration;

namespace Velociti.ERP.Channel.Sql.Services.Administration
{
    public class TaxGroupService : ITaxGroupService
    {
        private readonly ITaxGroupRepository _taxGroupRepository;
        private readonly IMapper _mapper;

        public TaxGroupService(ITaxGroupRepository repository, IMapper mapper)
        {
            _taxGroupRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync()
        {
            var items = await _taxGroupRepository.GetAllAsync();
            var dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }
    }
}
