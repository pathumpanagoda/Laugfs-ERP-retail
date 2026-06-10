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
    public class ProductPackingMethodService : IProductPackingMethodService
    {
        private readonly IProductPackingMethodRepository _productPackingMethodRepository;
        private readonly IMapper _mapper;

        public ProductPackingMethodService(IProductPackingMethodRepository productPackingMethodRepository, IMapper mapper)
        {
            _productPackingMethodRepository = productPackingMethodRepository;
            _mapper = mapper;
        }

        public async Task SaveAsync(ProductPackingMethod productPackingMethod)
        {
            productPackingMethod.CreationDate = DateTime.Now;

            await _productPackingMethodRepository.SaveAsync(_mapper.Map<Model.ProductPackingMethod>(productPackingMethod));
        } 

        public async Task<IEnumerable<ProductPackingMethod>> GetByProductIdAsync(int productId)
        {
            return _mapper.Map<IEnumerable<ProductPackingMethod>>(await _productPackingMethodRepository.GetAllByProductId(productId));
        }

        public async Task ToggleActivationAsync(ProductPackingMethod productPackingMethod)
        {
            await _productPackingMethodRepository.ToggleActivationAsync(productPackingMethod.ProductPackingMethodId, productPackingMethod.ModifiedUserId);
        } 
    }
}
