using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing  
{
    public class BillOfOperationLineDetailService : IBillOfOperationLineDetailService
    {
        private readonly IBillOfOperationLineDetailsRepository _billOfOperationLineDetailsRepository;
        private readonly IProductRepository _productRepository;  
        private readonly IMapper _mapper;

        public BillOfOperationLineDetailService(IBillOfOperationLineDetailsRepository billOfOperationLineDetailsRepository
            , IProductRepository productRepository
            , IMapper mapper)
        {
            _billOfOperationLineDetailsRepository = billOfOperationLineDetailsRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BillOfOperationLineDetail>> GetAsync(int billOfOperationLineId)  
        {
            var items = await _billOfOperationLineDetailsRepository.GetAsync(billOfOperationLineId);
            return items;  
        }

        public async Task<BillOfOperationLineDetail> AddBillOfOperationLineDetailAsync(BillOfOperationLineDetail billOfOperationLineDetail)    
        {
            var product = await _productRepository.FindByIdAsync(billOfOperationLineDetail.ProductId.Value);
            billOfOperationLineDetail.ProductCode = product.ProductCode;
            billOfOperationLineDetail.ProductName = product.ProductDescription;

            return billOfOperationLineDetail;
        }

        public async Task SaveAsync(BillOfOperationLineDetail billOfOperationLineDetail)
        {
            await _billOfOperationLineDetailsRepository.SaveAsync(_mapper.Map<Model.BillOfOperationLineDetail>(billOfOperationLineDetail));
        }

        public async Task DeleteAsync(int id)
        {
            await _billOfOperationLineDetailsRepository.DeleteAsync(id);
        }

    }
}
