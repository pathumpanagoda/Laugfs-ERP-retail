using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ProductLicenceRegistrationService : IProductLicenceRegistrationService
    {
        private readonly IProductLicenceRegistrationRepository _productLicenceRegistrationRepository;
        private readonly IMapper _mapper;

        public ProductLicenceRegistrationService(IProductLicenceRegistrationRepository productLicenceRegistrationRepository, IMapper mapper)
        {
            _productLicenceRegistrationRepository = productLicenceRegistrationRepository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<ProductLicenceRegistration>>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.ProductLicenceRegistration> items = await _productLicenceRegistrationRepository.GetAllAsync(companyId);
            IEnumerable<ProductLicenceRegistration> dataItems = _mapper.Map<IEnumerable<ProductLicenceRegistration>>(items);

            return new Response<IEnumerable<ProductLicenceRegistration>>() { Data = dataItems };
        }

        public async Task<Response<ProductLicenceRegistration>> GetProductLicenceByProductIdAsync(int productId)
        {
            Model.ProductLicenceRegistration items = await _productLicenceRegistrationRepository.GetProductLicenceByProductIdAsync(productId);
            ProductLicenceRegistration dataItems = _mapper.Map<ProductLicenceRegistration>(items);

            return new Response<ProductLicenceRegistration>() { Data = dataItems };
        }

        public async Task SaveAsync(ProductLicenceRegistration productLicenceRegistration)
        {
            await _productLicenceRegistrationRepository.SaveAsync(_mapper.Map<Model.ProductLicenceRegistration>(productLicenceRegistration));
        }
    }
}
