using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class BundleProductLineService : IBundleProductLineService
    {
        private readonly IMapper _mapper;
        private readonly IBundleProductLineRepository _bundleProductLineRepository;

        public BundleProductLineService(IMapper mapper
                                        , IBundleProductLineRepository bundleProductLineRepository)
        {
            _mapper = mapper;
            _bundleProductLineRepository = bundleProductLineRepository;
        }

        public async Task<IEnumerable<BundleProductLine>> GetByBundleProductIdAsync(int bundleProductId)
        {
            return _mapper.Map<IEnumerable<BundleProductLine>>(await _bundleProductLineRepository.GetByBundleProductIdAsync(bundleProductId));
        }
    }
}
