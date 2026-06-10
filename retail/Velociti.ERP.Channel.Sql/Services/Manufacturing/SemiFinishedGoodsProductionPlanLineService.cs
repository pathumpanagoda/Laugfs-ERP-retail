using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing  
{
    public class SemiFinishedGoodsProductionPlanService : ISemiFinishedGoodsProductionPlanService
    {
        private readonly ISemiFinishedGoodsProductionPlansRepository _semiFinishedGoodsProductionPlansRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public SemiFinishedGoodsProductionPlanService(ISemiFinishedGoodsProductionPlansRepository semiFinishedGoodsProductionPlansRepository
            , IProductRepository productRepository
            , IMapper mapper)
        {
            _semiFinishedGoodsProductionPlansRepository = semiFinishedGoodsProductionPlansRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SemiFinishedGoodsProductionPlan>> GetActiveAllAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            var items = await _semiFinishedGoodsProductionPlansRepository.GetActiveAllAsync(startDate, endDate, companyId);

            return items;
        }

        public async Task<IEnumerable<SemiFinishedGoodsProductionPlanSummary>> GetActiveAllSummaryAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            var items = await _semiFinishedGoodsProductionPlansRepository.GetProductionPlanSummaryAsync(startDate, endDate, companyId);

            return items;
        }

        public async Task<IEnumerable<SemiFinishedGoodsProductionPlan>> GetActiveAllMRPAsync(DateTime startDate, DateTime endDate, int companyId)  
        {
            var items = await _semiFinishedGoodsProductionPlansRepository.GetActiveAllMRPAsync(startDate, endDate, companyId);  

            return items;
        }

        public async Task<IEnumerable<SemiFinishedGoodsProductionPlan>> GetForProductionAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            var items = await _semiFinishedGoodsProductionPlansRepository.GetForProductionAsync(startDate, endDate, companyId);

            return items;
        }

        public async Task<IEnumerable<SemiFinishedGoodsProductionPlan>> GetByTypeForProductionAsync(ProductionOrder.Type typeEnum
            , DateTime startDate, DateTime endDate, int companyId)
        {
            var items = await _semiFinishedGoodsProductionPlansRepository.GetByTypeForProductionAsync(typeEnum, startDate, endDate, companyId);

            return items;
        }

        public async Task SaveAsync(SemiFinishedGoodsProductionPlan semiFinishedGoodsProductionPlan)
        {
            Model.SemiFinishedGoodsProductionPlan dataItem = _mapper.Map<Model.SemiFinishedGoodsProductionPlan>(semiFinishedGoodsProductionPlan);

            await _semiFinishedGoodsProductionPlansRepository.SaveAsync(dataItem);
        }

        public async Task UpdateProductionQuantity(int id, string date, int qty)
        {
            await _semiFinishedGoodsProductionPlansRepository.UpdateProductionQuantity(id, date, qty);
        }
    }
}
