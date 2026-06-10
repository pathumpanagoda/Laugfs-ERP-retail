using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ProductHierarchyService : IProductHierarchyService
    {
        private readonly IProductHierarchyRepository _productHierarchyRepository;
        private readonly IMapper _mapper;

        public ProductHierarchyService(IProductHierarchyRepository productHierarchyRepository, IMapper mapper)
        {
            _productHierarchyRepository = productHierarchyRepository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<ProductHierarchy>>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.ProductHierarchy> items = await _productHierarchyRepository.GetAllAsync(companyId);
            IEnumerable<ProductHierarchy> dataItems = _mapper.Map<IEnumerable<ProductHierarchy>>(items);

            return new Response<IEnumerable<ProductHierarchy>>() { Data = dataItems };
        }

        public async Task<Response<IEnumerable<ProductHierarchy>>> FindByParentAsync(int parentId, int companyId)
        {
            int? parentProductHierarchyId = parentId == default ? (int?)null : parentId;

            IEnumerable<Model.ProductHierarchy> items = await _productHierarchyRepository.FindByParentAsync(parentProductHierarchyId, companyId);
            IEnumerable<ProductHierarchy> dataItems = _mapper.Map<IEnumerable<ProductHierarchy>>(items);

            return new Response<IEnumerable<ProductHierarchy>>() { Data = dataItems };
        }

        public async Task<Response<IEnumerable<ProductHierarchy>>> FindByIdAsync(int productHierarchyId)
        {
            int? parentProductHierarchyId = productHierarchyId == default ? (int?)null : productHierarchyId;

            IEnumerable<Model.ProductHierarchy> items = await _productHierarchyRepository.FindByIdAsync(parentProductHierarchyId);
            IEnumerable<ProductHierarchy> dataItems = _mapper.Map<IEnumerable<ProductHierarchy>>(items);

            return new Response<IEnumerable<ProductHierarchy>>() { Data = dataItems };
        }

        public async Task<Response<IEnumerable<ProductHierarchy>>> FindByLevelEnumAsync(int levelId, int companyId)
        {
            IEnumerable<Model.ProductHierarchy> items = await _productHierarchyRepository.FindByLevelEnumAsync(levelId, companyId);
            IEnumerable<ProductHierarchy> dataItems = _mapper.Map<IEnumerable<ProductHierarchy>>(items);

            return new Response<IEnumerable<ProductHierarchy>>() { Data = dataItems };
        }

        public async Task<IEnumerable<ShortList>> GetShorListByLevelEnumAsync(int levelId, int companyId)
        {
            IEnumerable<Model.ProductHierarchy> items = await _productHierarchyRepository.FindByLevelEnumAsync(levelId, companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task SaveAsync(ProductHierarchy productHierarchy)
        {
            bool isCodeExists = await _productHierarchyRepository.GetAsync(productHierarchy.ProductHierarchyId, productHierarchy.Code, (int)productHierarchy.CompanyId) != null;

            if (isCodeExists)
                throw new Exception("Code already exists.");

            await _productHierarchyRepository.SaveAsync(_mapper.Map<Model.ProductHierarchy>(productHierarchy));
        }

        public async Task ToggleActivationAsync(int productHierarchyId, int? modifiedUserId)
        {
            await _productHierarchyRepository.ToggleActivationAsync(productHierarchyId, modifiedUserId);
        }
    }
}
