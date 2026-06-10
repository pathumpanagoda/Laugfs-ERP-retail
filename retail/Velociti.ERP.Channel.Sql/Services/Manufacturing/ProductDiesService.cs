using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class ProductDiesService : IProductDieService
    {
        private readonly IProductDiesRepository _productDiesRepository;
        private readonly IMapper _mapper;

        public ProductDiesService(IProductDiesRepository repository
            , IMapper mapper)
        {
            _productDiesRepository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDy>> GetAllAsync(int companyId)
        {
            var records = await _productDiesRepository.GetAllAsync(companyId);

            return _mapper.Map<IEnumerable<ProductDy>>(records);
        }

        public async Task SaveAsync(ProductDy productDy)
        {
            await _productDiesRepository.SaveAsync(productDy.DieId.Value, productDy.ProductIds, productDy.CompanyId.Value, productDy.ModifiedUserId.Value);
        }

        public async Task DeleteAsync(int id)
        {
            await _productDiesRepository.DeleteAsync(id);
        }
    }
}
