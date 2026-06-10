using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class RawMaterialPlanningService : IRawMaterialPlanningService
    {
        private readonly IRawMaterialPlanningsRepository _rawMaterialPlanningRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;


        public async Task<IEnumerable<RawMaterialPlanning>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _rawMaterialPlanningRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }
        public async Task SaveAsync(int companyId, bool isMonth, DateTime date, int modifiedUserId)
        {
            await _rawMaterialPlanningRepository.SaveAsync(companyId, isMonth, date, modifiedUserId);
        }
        public async Task<IEnumerable<IRawMaterialPlanning>> GetAllUploadedProductsAsync(int userId)
        {
            var items = await _rawMaterialPlanningRepository.GetAllUploadedroductsAsync(userId);
            return items;

        }
        public void UploadSaveAsync(List<RawMaterialPlanning> rawMaterialPlanningsList)
        {
            _rawMaterialPlanningRepository.UploadSaveAsync(rawMaterialPlanningsList);
        }
        public async Task<IEnumerable<RawMaterialPlanning>> GetActiveProductsAsync(int companyId)  
        {
            IEnumerable<Model.Product> items = await _productRepository.GetActiveAllAsync(companyId);
            IEnumerable<RawMaterialPlanning> dataItems = _mapper.Map<IEnumerable<RawMaterialPlanning>>(items);

            return dataItems;
        }

    }
}
