using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Services.Sales;
using System;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Sales;
using Retail.ERP.Channel.Sql.Repositories.Common;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Sales;
using Retail.ERP.Domain.Entities;

namespace Retail.ERP.Channel.Sql.Services.Sales
{
    public class PriceListHeadService : IPriceListHeadService
    {
        private readonly IPriceListHeadRepository _priceListHeadRepository;
        private readonly IChargeInfoChargeGroupsRepository _chargeInfoChargeGroupsRepository;
        private readonly IMapper _mapper;

        public PriceListHeadService(IPriceListHeadRepository repository
            , IChargeInfoChargeGroupsRepository chargeInfoChargeGroupsRepository
            , IMapper mapper)
        {
            _priceListHeadRepository = repository;
            _chargeInfoChargeGroupsRepository = chargeInfoChargeGroupsRepository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.PriceListHead> items = await _priceListHeadRepository.GetActiveAllByTypeAsync(companyId);
            List<ShortList> dataItems = _mapper.Map<List<ShortList>>(items);

            
            
                dataItems.Insert(0, new ShortList
                {
                    Id = 0,
                    Description = "-"
                });
            
            return new Response<IEnumerable<ShortList>>() { Data = dataItems};
        }
    }
}
