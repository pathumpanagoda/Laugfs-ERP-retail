using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ISupplierProductRepository _supplierProductRepository;
        private readonly IWarehouseProductsRepository _warehouseProductRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IGoodsReceivedNoteLinesRepository _goodsReceivedNoteLinesRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , ISupplierProductRepository supplierProductRepository
            , IWarehouseProductsRepository warehouseProductRepository
            , IGoodsReceivedNoteLinesRepository goodsReceivedNoteLinesRepository
            , IPurchaseOrderLinesRepository purchaseOrderLinesRepository
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _supplierProductRepository = supplierProductRepository;
            _warehouseProductRepository = warehouseProductRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _goodsReceivedNoteLinesRepository = goodsReceivedNoteLinesRepository;
            _mapper = mapper;
        }

        public async Task<Product> FindByIdAsync(int productId)
        {
            var product = _mapper.Map<Product>(await _productRepository.FindByIdAsync(productId));
            //var lastPurchaseDetails = await _purchaseOrderLinesRepository.GetLastPurchaseDetailsByProductAsync(productId);
            product.LastPurchasePrice = 100;
            return product;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.Product> items = await _productRepository.GetAllAsync(companyId);
            IEnumerable<Product> dataItems = _mapper.Map<IEnumerable<Product>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<Product>> GetActiveAllAsync(int companyId)  
        {
            IEnumerable<Model.Product> items = await _productRepository.GetActiveAllAsync(companyId);
            IEnumerable<Product> dataItems = _mapper.Map<IEnumerable<Product>>(items);

            return dataItems;
        }
        public async Task<IEnumerable<Product>> GetFilteredProductsAsync(int companyId, List<int> categoryEnum)
        {
            IEnumerable<Model.Product> items = await _productRepository.GetFilteredProductsAsync(companyId, categoryEnum);
            IEnumerable<Product> dataItems = _mapper.Map<IEnumerable<Product>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetComponentProductShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum == (byte)Product.Category.Component));
        }

        public async Task<IEnumerable<ShortList>> GetNonServiceProductShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum.HasValue && !Product.ServiceProductCategories.Contains(p.CategoryEnum.Value)));
        }

        public async Task<IEnumerable<ShortList>> GetNonServiceProductShortListByGRN(int companyId, int grnId)
        {
            if (grnId > 0)
            {
                IEnumerable<Model.GoodsReceiveNoteLine> grnLines = await _goodsReceivedNoteLinesRepository.GetAsync(grnId);
                var productIds = grnLines.Select(p => p.ProductId).ToList();
                IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

                return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum.HasValue && !Product.ServiceProductCategories.Contains(p.CategoryEnum.Value) && productIds.Contains(p.ProductId)));

            }
            else
            {
                IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

                return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum.HasValue && !Product.ServiceProductCategories.Contains(p.CategoryEnum.Value)));
            }
        }

        public async Task<IEnumerable<ShortList>> GetFinishedAndSemiFinishedProductShortListAsync(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum == (byte)Product.Category.FinishedGoods || p.CategoryEnum == (byte)Product.Category.SemiFinishedGoods));
        }

        public async Task<IEnumerable<ShortList>> GetNonServiceProductsByWarehouseShortList(int companyId, int warehouseId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllByWarehouseAsync(companyId, warehouseId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum != (byte)Product.Category.Service));
        }

        public async Task<IEnumerable<ShortList>> GetServiceProductShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);


            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum.HasValue
                                                                        && Product.ServiceProductCategories.Contains(p.CategoryEnum.Value)));
        }

        public async Task<IEnumerable<ShortList>> GetFinishedGoodsShortList(int companyId, int categoryEnum)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum == categoryEnum));
        }

        public async Task<IEnumerable<ShortList>> GetManufacturedGoodsShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetManufacturedGoodsActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products);
        }

        public async Task<IEnumerable<ShortList>> GetRawMaterialsShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum == (byte)Product.Category.RawMaterials));
        }

        public async Task<IEnumerable<ShortList>> GetRawMaterialsByBOMShortList(int companyId, int billOfMaterialId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllByBOMAsync(companyId, billOfMaterialId);

            return _mapper.Map<IEnumerable<ShortList>>(products);
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.Product> items = await _productRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int categoryId, int brandId)
        {
            IEnumerable<Model.Product> items = await _productRepository.GetActiveAllAsync(companyId);
            items = items.Where(p => categoryId == 0 || p.CategoryEnum == categoryId);
            items = items.Where(p => brandId == 0 || p.BrandId == brandId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int categoryId, int brandId, int productHierarchyId2)
        {
            IEnumerable<Model.Product> items = await _productRepository.GetActiveAllAsync(companyId);
            items = items.Where(p => categoryId == 0 || p.CategoryEnum == categoryId);
            items = items.Where(p => brandId == 0 || p.BrandId == brandId);
            items = items.Where(p => productHierarchyId2 == 0 || p.ProductHierarchyId2 == productHierarchyId2);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListBySupplierAsync(int companyId, int supplierId)
        {
            IEnumerable<Model.Product> items = await _productRepository.GetActiveAllBySupplierIdAsync(companyId, supplierId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetLicensedAndRegisteredShortListAsync(int companyId)
        {
            IEnumerable<Model.Product> items = await _productRepository.GetLicensedAndRegisteredActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetStockTransferProductsShortListAsync(int stockTransferId)
        {
            IEnumerable<Model.Product> items = await _productRepository.GetStockTransferProductsAsync(stockTransferId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }


        //public async Task SaveAsync(Product product)
        //{
        //    using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        //    Model.Product productModel = _mapper.Map<Model.Product>(product);

        //    if (product.ProductId == default)
        //    {
        //        productModel.ProductCode = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.Product, product.CompanyId.Value);
        //        await _productRepository.SaveAsync(productModel);
        //    }
        //    else
        //    {
        //        productModel.SupplierProducts = new List<Model.SupplierProduct>();

        //        await _productRepository.SaveAsync(productModel);

        //        await _supplierProductRepository.DeleteAsync(await _supplierProductRepository.GetByProductIdAsync(product.ProductId));
        //        await _supplierProductRepository.SaveAsync(_mapper.Map<IEnumerable<Model.SupplierProduct>>(product.SupplierProducts));
        //    }

        //    transactionScope.Complete();
        //}

        public async Task<int> SaveProduct(Product product)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.Product productModel = _mapper.Map<Model.Product>(product);

            if (product.ProductId == default)
            {
                if (String.IsNullOrEmpty(productModel.ProductCode))
                    productModel.ProductCode = await _docCodeConfigRepository.GetNextSequenceNumberForProductAsync(DocumentType.Product, product.CompanyId.Value, product.CategoryId.Value);

                product.ProductId = await _productRepository.SaveProductAsync(productModel);
            }
            else
            {
                productModel.SupplierProducts = new List<Model.SupplierProduct>();
                var getProduct = await _productRepository.FindByIdAsync(product.ProductId);
                productModel.ProductCode = getProduct.ProductCode;
                await _productRepository.SaveProductAsync(productModel);

                await _supplierProductRepository.DeleteAsync(await _supplierProductRepository.GetByProductIdAsync(product.ProductId));
                await _supplierProductRepository.SaveAsync(_mapper.Map<IEnumerable<Model.SupplierProduct>>(product.SupplierProducts));

            }
            transactionScope.Complete();
            return product.ProductId;
        }

        public async Task ToggleActivationAsync(int productId, int modifiedUserId)
        {
            var product = await _productRepository.FindByIdAsync(productId);

            if(product.ExpiryDate is null)
            {
                IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetByProductAsync(productId);

                bool isProductInWarehouse = warehouseProducts.Count() > 0;

                if (isProductInWarehouse)
                {
                    throw new Exception("Cannot deactivate! product available in the warehouse.");
                }
            }
            
            await _productRepository.ToggleActivationAsync(productId, modifiedUserId);
        }

        public async Task<IEnumerable<Product>> FindStockTransferProductByIdAsync(int stockTransferId, int productId)
        {
            return await _productRepository.FindStockTransferProductByIdAsync(stockTransferId, productId);
        }

        public async Task<Product> GetByBarcodeAsync(string barcode, int companyId)
        {
            var item = await _productRepository.GetByBarcodeAsync(barcode, companyId);
            var dataItem = _mapper.Map<Product>(item);

            return dataItem;
        }

        public async Task<IEnumerable<ShortList>> FinishedProductShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum == (byte)Product.Category.FinishedGoods));
        }

        public async Task<IEnumerable<ShortList>> FinishedProductNonCabinTypeShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);
            products = products.Where(p => (p.CategoryEnum == (byte)Product.Category.FinishedGoods || p.CategoryEnum == (byte)Product.Category.Voucher) && (p.ProductTypeId == null || p.ProductType.SupportDataCode != "PT001"));
            return _mapper.Map<IEnumerable<ShortList>>(products);
        }

        public async Task<IEnumerable<ShortList>> NonFinishedNonServiceProductShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum != (byte)Product.Category.FinishedGoods && p.CategoryEnum != (byte)Product.Category.Service));
        }

        public async Task<IEnumerable<ShortList>> FinishedAndServiceProductShortList(int companyId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(products.Where(p => p.CategoryEnum == (byte)Product.Category.FinishedGoods || p.CategoryEnum == (byte)Product.Category.Service));
        }

        public async Task<IEnumerable<ShortList>> GetShortListByCategoryAsync(int companyId, byte categoryEnum)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllByCategoryAsync(companyId, categoryEnum);

            return _mapper.Map<IEnumerable<ShortList>>(products);
        }

        public async Task<IEnumerable<ShortList>> GetShortListByCategoryAndBrandAsync(int companyId, byte categoryEnum, int brandId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllByCategoryAndBrandAsync(companyId, categoryEnum, brandId);

            return _mapper.Map<IEnumerable<ShortList>>(products);
        }

        public async Task<IEnumerable<ShortList>> GetShortListByCategoryAndDivisionAsync(int companyId, byte categoryEnum, int divisionId)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllByCategorAndDivisionIdyAsync(companyId, categoryEnum, divisionId);

            return _mapper.Map<IEnumerable<ShortList>>(products);
        }

        public async Task<IEnumerable<ShortList>> GetForDieAssignAsync(int companyId)
        {
            var records = await _productRepository.GetForDieAssignAsync(companyId);

            return _mapper.Map<IEnumerable<ShortList>>(records);
        }

        public async Task<IEnumerable<ShortList>> GetShortListByProductNatureAsync(int companyId, byte natureEnum)
        {
            IEnumerable<Model.Product> products = await _productRepository.GetActiveAllByNatureAsync(companyId, natureEnum);

            return _mapper.Map<IEnumerable<ShortList>>(products);
        }

        public async Task<IEnumerable<ViewForm>> GetProductCategoriesShortListAsync(bool isAll)
        {
            return await _productRepository.GetProductCategoriesShortListAsync(isAll);
        }

        public async Task<IEnumerable<ViewForm>> GetProductShortListByCategoriesAsync(bool isAll, string[] categoryEnumList)
        {
            return await _productRepository.GetProductShortListAsync(isAll, categoryEnumList);
        }
    }
}
