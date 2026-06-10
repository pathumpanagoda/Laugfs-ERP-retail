using AutoMapper;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Sales;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Sales;
using Retail.ERP.Domain.Entities.Sales;
using Retail.ERP.Channel.Sql.Repositories.Inventory;



namespace Retail.ERP.Channel.Sql.Services.Sales
{
    public class PriceListService : IPriceListService
    {
        private readonly IPriceListRepository _priceListRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public PriceListService(IPriceListRepository repository, IProductRepository productRepository
                               , IMapper mapper)
        {
            _priceListRepository = repository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PriceList>> GetByPriceListIdAsync(int priceListId, int companyId)
        {
            IEnumerable<Model.PriceList> priceLists = await _priceListRepository.GetAllByPriceListIdAsync(priceListId);
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            var dataList = from p in products
                           join pl in priceLists on p.ProductId equals pl.ProductId
                          
                           select new PriceList
                           {
                               Id = pl?.Id ?? 0,
                               Price = pl?.Price,
                               PriceListId = pl?.PriceListId,
                               ProductId = p.ProductId,
                               ProductName = p.ProductDescription,
                               //Provision = pl?.Provision,
                               ProductCode = p.ProductCode
                           };

            return dataList;
        }

        //public async Task<PriceList> GetByProductIdAsync(int priceListId, int productId)
        //{
        //    var item = await _priceListRepository.GetByProductIdAsync(priceListId, productId);
        //    var dataItem = _mapper.Map<PriceList>(item);

        //    return dataItem;
        //}
        public async Task<PriceList> GetByProductIdAsync(int priceListId, int productId)
        {
            var item = await _priceListRepository.GetByProductIdAsync(priceListId, productId);

            if (item == null)
                return null;

            var dataItem = new PriceList
            {
                Id = item.Id,
                Price = item.Price,
                // Add only the properties you want to expose
            };

            return dataItem;
        }


        public async Task<IEnumerable<Domain.Entities.Common.SupportData>> GetByCustomerIdAsync(int customerId)
        {
            var item = await _priceListRepository.GetByCustomerIdAsync(customerId);
           // var dataItem = _mapper.Map<Domain.Entities.Common.SupportData>(item);

            return item;
        }

        public async Task SaveAsync(IEnumerable<PriceList> priceLists)
        {
            await _priceListRepository.SaveRangeAsync(_mapper.Map<IEnumerable<Model.PriceList>>(priceLists));
        }

        public async Task UploadAsync(IEnumerable<PriceList> priceLists, int companyId)
        {
            var selectedProductIds = priceLists.Select(p => p.ProductId).ToList();
            var allProducts = await _productRepository.GetAllAsync(companyId);
            var allProductCodes = allProducts.Select(p => p.ProductCode).ToList();
            var missingProductCodes = priceLists.Where(p => !allProductCodes.Contains(p.ProductCode)).Select(p => p.ProductCode);
            var expiredProductCodes = allProducts.Where(p => selectedProductIds.Contains(p.ProductId) && p.ExpiryDate != null).Select(p => p.ProductCode);

            if (missingProductCodes.Count() > 0)
            {
                var codes = String.Join(",", missingProductCodes);
                throw new Exception($"{codes} Product codes not found in the system.");
            }

            if (expiredProductCodes.Count() > 0)
            {
                var codes = String.Join(",", expiredProductCodes);
                throw new Exception($"{codes} Product codes expired in the system.");
            }

            //var products = await _productRepository.GetActiveAllByProductCodesAsync(companyId, priceLists.Select(pl => pl.ProductCode));

            //if (priceLists.Count() != products.Count())
            //    throw new Exception("Uploaded file contains invalid product codes.");

            var existingPriceLists = await _priceListRepository.GetByProductIdsAsync(priceLists.First().PriceListId.Value, allProducts.Select(p => p.ProductId));

            var mappedPriceLists = from pldto in priceLists
                                   join p in allProducts on pldto.ProductCode equals p.ProductCode
                                   join pl in existingPriceLists on p.ProductId equals pl.ProductId into pl_join
                                   from pl in pl_join.DefaultIfEmpty()
                                   select new Model.PriceList()
                                   {
                                       Id = pl != null ? pl.Id : default,
                                       ProductId = p.ProductId,
                                       PriceListId = pldto.PriceListId,
                                       ModifiedUserId = pldto.ModifiedUserId,
                                       Provision = pldto.Provision,
                                       Price = pldto.Price
                                   };

            await _priceListRepository.SaveRangeAsync(mappedPriceLists);
        }

        public async Task<IEnumerable<PriceList>> GetByPriceListId(int PriceListId)
        {
            return (IEnumerable<PriceList>)await _priceListRepository.GetByPriceListId(PriceListId);
        }

    }
}
