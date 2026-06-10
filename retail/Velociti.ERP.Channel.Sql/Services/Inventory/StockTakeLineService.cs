using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockTakeLineService : IStockTakeLineService
    {
        private readonly IStockTakeLinesRepository _stockTakeLinesRepository;  
        private readonly IMapper _mapper;

        public StockTakeLineService(IStockTakeLinesRepository stockTakeLinesRepository
            , IMapper mapper)
        {
            _stockTakeLinesRepository = stockTakeLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StockTakeLine>> GetAsync(int stockTakeId, int companyId)
        {
            IEnumerable<StockTakeLine> items = await _stockTakeLinesRepository.GetAsync(stockTakeId);

            IEnumerable<StockTakeLine> dataItems = _mapper.Map<IEnumerable<StockTakeLine>>(items);
            return dataItems;
        }
    }
}
