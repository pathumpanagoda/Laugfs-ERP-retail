using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using AutoMapper;
using Retail.ERP.Domain.Entities.Inventory;
using System.Collections.Generic;
using Retail.ERP.Domain.Services.Inventory;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using static Retail.ERP.Domain.Entities.Common.SupportData;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ProductBrandDiscountService : IProductBrandDiscountService
    {
        private readonly IProductBrandDiscountRepository _productBrandDiscountRepository;
        private readonly ISupportDataRepository _supportDataRepository;
        private readonly IMapper _mapper;

        public ProductBrandDiscountService(IMapper mapper
            , IProductBrandDiscountRepository productBrandDiscountRepository
            , ISupportDataRepository supportDataRepository)
        {
            _mapper = mapper;
            _supportDataRepository = supportDataRepository;
            _productBrandDiscountRepository = productBrandDiscountRepository;
        }

        public async Task<IEnumerable<ProductBrandDiscount>> GetProductBrandDisountsAsync(int companyId)
        {
            IList<ProductBrandDiscount> productBrandDiscounts = new List<ProductBrandDiscount>();

            var productBrands = await _supportDataRepository.GetActiveAllByTypeAsync(companyId, TypeEnum.ProductBrand);
            var brandDiscounts = await _productBrandDiscountRepository.GetProductBrandDisountsAsync(companyId);

            foreach (var item in productBrands)
            {
                var existingItem = brandDiscounts.FirstOrDefault(b => b.ProductBrandId == item.SupportDataId);
                if (existingItem == null)
                {
                    productBrandDiscounts.Add(new ProductBrandDiscount()
                    {
                        CompanyId = companyId,
                        BrandName = item.SupportDataDescription,
                        ProductBrandDiscountId = 0,
                        ProductBrandId = item.SupportDataId,
                        StockCountSheetDiscountPct = 0
                    });
                }
                else
                {
                    productBrandDiscounts.Add(new ProductBrandDiscount()
                    {
                        CompanyId = companyId,
                        BrandName = item.SupportDataDescription,
                        ProductBrandDiscountId = existingItem.ProductBrandDiscountId,
                        ProductBrandId = item.SupportDataId,
                        StockCountSheetDiscountPct = existingItem.StockCountSheetDiscountPct
                    });
                }
            }
            return productBrandDiscounts;
            
        }

        public async Task<bool> UpdateProductBrandDiscount(ProductBrandDiscount productBrandDiscount)
        {
            Model.ProductBrandDiscount item = _mapper.Map<Model.ProductBrandDiscount>(productBrandDiscount);
            return await _productBrandDiscountRepository.UpdateProductBrandDiscount(item);
        }
    }
}
