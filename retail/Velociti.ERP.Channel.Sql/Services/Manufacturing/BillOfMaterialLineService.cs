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
    public class BillOfMaterialLineService : IBillOfMaterialLineService
    {
        private readonly IBillOfMaterialLinesRepository _billOfMaterialLinesRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public BillOfMaterialLineService(IBillOfMaterialLinesRepository billOfMaterialLinesRepository 
            , IProductRepository productRepository
            , IMapper mapper)
        {
            _billOfMaterialLinesRepository = billOfMaterialLinesRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BillOfMaterialLine>> GetAsync(int billOfMaterialId)
        {
            var items = await _billOfMaterialLinesRepository.GetAsync(billOfMaterialId);
            return items;  
        }

        public async Task<BillOfMaterialLine> GetRawMaterialsByBOMAsync(int billOfMaterialId, int productId)
        {
            var billOfMaterialLine = await _billOfMaterialLinesRepository.GetRawMaterialsByBOMAsync(billOfMaterialId, productId);
            return _mapper.Map<BillOfMaterialLine>(billOfMaterialLine);
        }

        public async Task<BillOfMaterialLine> AddBillOfMaterialLineAsync(BillOfMaterialLine billOfMaterialLine)  
        {
            var product = await _productRepository.FindByIdAsync(billOfMaterialLine.ProductId.Value);
            billOfMaterialLine.ProductCode = product.ProductCode;
            billOfMaterialLine.ProductName = product.ProductDescription;
            return billOfMaterialLine;
        }
    }
}
