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
    public class SemiFinishedGoodsQCScanningLineService : ISemiFinishedGoodsQCScanningLineService
    {
        private readonly ISemiFinishedGoodsQCScanningLinesRepository _semiFinishedGoodsQCScanningLinesRepository;  
        private readonly IMapper _mapper;

        public SemiFinishedGoodsQCScanningLineService(ISemiFinishedGoodsQCScanningLinesRepository semiFinishedGoodsQCScanningLinesRepository
            , IMapper mapper)
        {
            _semiFinishedGoodsQCScanningLinesRepository = semiFinishedGoodsQCScanningLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SemiFinishedGoodsQCScanningLine>> GetAsync(int semiFinishedGoodsQCScanningId, int companyId)
        {
            IEnumerable<SemiFinishedGoodsQCScanningLine> dataItems = await _semiFinishedGoodsQCScanningLinesRepository.GetAsync(semiFinishedGoodsQCScanningId);

            return dataItems;
        }

        public async Task<IEnumerable<SemiFinishedGoodsQCScanningLine>> GetAllAsync(int semiFinishedGoodsQCScanningId, int productId, int companyId)
        {
            IEnumerable<SemiFinishedGoodsQCScanningLine> dataItems = await _semiFinishedGoodsQCScanningLinesRepository.GetAllAsync(semiFinishedGoodsQCScanningId, productId, companyId);  

            return dataItems;
        }
    }
}
