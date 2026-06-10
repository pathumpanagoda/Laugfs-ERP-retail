using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class HoldingService : IHoldingService
    {
        private readonly IHoldingsRepository _holdingsRepository;
        private readonly IMapper _mapper;

        public HoldingService(IHoldingsRepository repository, IMapper mapper)
        {
            _holdingsRepository = repository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListAsync()
        {
            IEnumerable<Model.Holding> items = await _holdingsRepository.GetActiveAllAsync();
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }
    }
}
