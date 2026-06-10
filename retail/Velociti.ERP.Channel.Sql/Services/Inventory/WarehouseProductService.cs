using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Inventory;
using Microsoft.Extensions.Logging;
using Retail.ERP.Channel.Sql.Repositories.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class WarehouseProductService : IWarehouseProductService
    {
        private readonly IWarehouseProductsRepository _warehouseProductRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<WarehouseProductService> _logger;

        

        public WarehouseProductService(IWarehouseProductsRepository warehouseProductRepository, IProductRepository productRepository
                                       , IPurchaseOrderLinesRepository purchaseOrderLineRepository, IMapper mapper, ILogger<WarehouseProductService> logger)
        {
            _warehouseProductRepository = warehouseProductRepository;
            _productRepository = productRepository;
            _purchaseOrderLinesRepository = purchaseOrderLineRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllByWarehouse(int companyId, int warehouseId)
        {
            IEnumerable<Model.WarehouseProduct> items = await this._warehouseProductRepository.GetAllByWarehouseAsync(companyId, warehouseId);
            IEnumerable<WarehouseProduct> dataItems = _mapper.Map<IEnumerable<WarehouseProduct>>(items);
            return dataItems;

        }

        public async Task<IEnumerable<WarehouseProduct>> GetStockDetailsAsync(int companyId, int warehouseId)
        {
            IEnumerable<Model.WarehouseProduct> items = await _warehouseProductRepository.GetAllByWarehouseAsync(companyId, warehouseId);
            IEnumerable<WarehouseProduct> dataItems = _mapper.Map<IEnumerable<WarehouseProduct>>(items.Where(wp => wp.OnHandQuantity > 0));

            return dataItems;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetByWarehouseProducts(int wareHouseId, int productId)
        {
            IEnumerable<Model.WarehouseProduct> items = await this._warehouseProductRepository.GetByWarehouseProducts(wareHouseId, productId);
            IEnumerable<WarehouseProduct> dataItems = _mapper.Map<IEnumerable<WarehouseProduct>>(items);
            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int warehouseId)
        {
            return await _warehouseProductRepository.GetShortListAsync(companyId, warehouseId);
        }

        public async Task<IEnumerable<ShortList>> GetUnitCostShortListAsync(int warehouseId, int productId)  
        {
            return await _warehouseProductRepository.GetUnitCostShortListAsync(warehouseId, productId);
        }

        public async Task<ShortList> GetUnitCostByProductIdShortListAsync(int productId)
        {
            return await _warehouseProductRepository.GetUnitCostByProductIdShortListAsync(productId);
        }

        public async Task<IEnumerable<ShortList>> GetUnitCostBySerialShortListAsync(int warehouseId, int productId, string serialNumber)
        {
            return await _warehouseProductRepository.GetUnitCostBySerialShortListAsync(warehouseId, productId, serialNumber);
        }

        public async Task<IEnumerable<ShortList>> GetUnitCostByBatchShortListAsync(int warehouseId, int productId, string batchNumber)
        {
            return await _warehouseProductRepository.GetUnitCostByBatchShortListAsync(warehouseId, productId, batchNumber);
        }

        public async Task<ProductQuantity> GetProductQuantity(int companyId, int productId)
        {
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetByProductAsync(companyId, productId);
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(new List<int> { productId });
            Model.Product product = await _productRepository.FindByIdAsync(productId);

            return new ProductQuantity
            {
                OnHandQuantityLong = warehouseProducts.Sum(wp => (long?)wp.OnHandQuantity ?? 0),
                OnShipmentQuantityLong = purchaseOrderLines.Sum(ol => (long?)ol.Quantity ?? 0),
                AllocatedQuantityLong = warehouseProducts.Sum(wp => (long?)wp.AllocatedQuantity ?? 0),
                UnitCost = warehouseProducts.OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0,
                BaseUOMId = product.DefaultUnitOfMeasureId,
                BaseUOMName = product.DefaultUnitOfMeasure?.UnitOfMeasure1,
                RegistrationName = product.RegistrationName
            };
        }

        public async Task<ProductQuantity> GetProductQuantityByWarehouseAndProduct(int warehouseId, int productId)
        {
            try
            {
                var product = await _productRepository.FindByIdAsync(productId);
                if (product == null)
                {
                    throw new Exception($"Product with ID {productId} not found");
                }

                var warehouseProducts = await _warehouseProductRepository.GetByWarehouseProducts(warehouseId, productId);
                var purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(new List<int?> { productId });

                return new ProductQuantity
                {
                    OnHandQuantity = warehouseProducts?.Sum(wp => wp.OnHandQuantity) ?? 0,
                    AllocatedQuantity = warehouseProducts?.Sum(wp => wp.AllocatedQuantity) ?? 0,
                    PhysicalQuantity = warehouseProducts?.Sum(wp => wp.PhysicalQuantity) ?? 0,
                    UnitCost = warehouseProducts?.OrderByDescending(p => p.CreationDate)
                                              .FirstOrDefault()?.UnitCost ?? 0,
                    OnShipmentQuantity = purchaseOrderLines?.Sum(ol => ol.Quantity) ?? 0,
                    BaseUOMId = product.DefaultUnitOfMeasureId ?? 1,
                    BaseUOMName = product.DefaultUnitOfMeasure?.UnitOfMeasure1 ?? "Each",
                    ProductCode = product.ProductCode ?? string.Empty
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting warehouse product quantities");
                throw;
            }
        }

        public async Task<List<string>> GetWarehouseProductSerials(int warehouseId, int productId, int companyId)
        {
            return await _warehouseProductRepository.GetWarehouseProductSerials(warehouseId, productId, companyId);
        }

        public async Task<ProductQuantity> GetSemiFinishedQCProductQuantityAsync(string barcode, int companyId)
        {
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetSemiFinishedQCProductQuantityAsync(barcode, companyId);

            return new ProductQuantity
            {
                OnHandQuantity = warehouseProducts.Sum(wp => wp.OnHandQuantity) ?? default,
                AllocatedQuantity = warehouseProducts.Sum(wp => wp.AllocatedQuantity) ?? default,
                PhysicalQuantity = warehouseProducts.Sum(wp => wp.PhysicalQuantity) ?? default,
                UnitCost = warehouseProducts.OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0,
            };
        }

        public async Task<WarehouseProduct> GetAsync(int warehouseId, string barcode)  
        {
            WarehouseProduct warehouseProduct = _mapper.Map<WarehouseProduct>(await _warehouseProductRepository.GetAsync(warehouseId, barcode));
            return warehouseProduct;
        }

        public async Task<List<WarehouseProduct>> GetByBarcodeAsync(int warehouseId, string barcode)
        {
            var records = await _warehouseProductRepository.GetByBarcodeAsync(warehouseId, barcode);
            var dataItems = _mapper.Map<List<WarehouseProduct>>(records);

            return dataItems;
        }

        public async Task<ProductQuantity> GetProductQuantityByWarehouseAndProductSerialNumber(int warehouseId, int productId, string serialNumber)
        {
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetWarehouseProductsBySerialNumber(warehouseId, productId, serialNumber);
            Model.Product product = await _productRepository.FindByIdAsync(productId);

            return new ProductQuantity
            {
                OnHandQuantity = warehouseProducts.Sum(wp => wp.OnHandQuantity) ?? default,
                AllocatedQuantity = warehouseProducts.Sum(wp => wp.AllocatedQuantity) ?? default,
                PhysicalQuantity = warehouseProducts.Sum(wp => wp.PhysicalQuantity) ?? default,
                UnitCost = warehouseProducts.OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0,
                BaseUOMId = product.DefaultUnitOfMeasureId,
                BaseUOMName = product.DefaultUnitOfMeasure?.UnitOfMeasure1,
                ProductCode = product.ProductCode
            };
        }

        public async Task<ProductQuantity> GetProductQuantityByWarehouseAndProductBatchNumber(int warehouseId, int productId, string batchNumber)
        {
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetWarehouseProductsByBatchNumber(warehouseId, productId, batchNumber);
            Model.Product product = await _productRepository.FindByIdAsync(productId);

            return new ProductQuantity
            {
                OnHandQuantity = warehouseProducts.Sum(wp => wp.OnHandQuantity) ?? default,
                AllocatedQuantity = warehouseProducts.Sum(wp => wp.AllocatedQuantity) ?? default,
                PhysicalQuantity = warehouseProducts.Sum(wp => wp.PhysicalQuantity) ?? default,
                UnitCost = warehouseProducts.OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0,
                BaseUOMId = product.DefaultUnitOfMeasureId,
                BaseUOMName = product.DefaultUnitOfMeasure?.UnitOfMeasure1,
                ProductCode = product.ProductCode
            };
        }

        public async Task<ProductQuantity> GetProductQuantityByWarehouseAndProduct(int warehouseProductId, int warehouseId, int productId)
        {
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetByWarehouseProducts(warehouseProductId, warehouseId, productId);
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(new List<int> { productId });
            Model.Product product = await _productRepository.FindByIdAsync(productId);

            return new ProductQuantity
            {
                OnHandQuantity = warehouseProducts.Sum(wp => wp.OnHandQuantity) ?? default,
                AllocatedQuantity = warehouseProducts.Sum(wp => wp.AllocatedQuantity) ?? default,
                PhysicalQuantity = warehouseProducts.Sum(wp => wp.PhysicalQuantity) ?? default,
                UnitCost = warehouseProducts.OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0,
                OnShipmentQuantity = purchaseOrderLines.Sum(ol => ol.Quantity) ?? default,
                BaseUOMId = product.DefaultUnitOfMeasureId,
                BaseUOMName = product.DefaultUnitOfMeasure?.UnitOfMeasure1,
                ProductCode = product.ProductCode
            };
        }

        public async Task<ProductQuantity> GetProductQuantityByWarehouseAndProductSerialNumber(int warehouseProductId, int warehouseId, int productId, string serialNumber)
        {
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetWarehouseProductsBySerialNumber(warehouseProductId, warehouseId, productId, serialNumber);
            Model.Product product = await _productRepository.FindByIdAsync(productId);

            return new ProductQuantity
            {
                OnHandQuantity = warehouseProducts.Sum(wp => wp.OnHandQuantity) ?? default,
                AllocatedQuantity = warehouseProducts.Sum(wp => wp.AllocatedQuantity) ?? default,
                PhysicalQuantity = warehouseProducts.Sum(wp => wp.PhysicalQuantity) ?? default,
                UnitCost = warehouseProducts.OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0,
                BaseUOMId = product.DefaultUnitOfMeasureId,
                BaseUOMName = product.DefaultUnitOfMeasure?.UnitOfMeasure1,
                ProductCode = product.ProductCode
            };
        }

        public async Task<ProductQuantity> GetProductQuantityByWarehouseAndProductBatchNumber(int warehouseProductId, int warehouseId, int productId, string batchNumber)
        {
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetWarehouseProductsByBatchNumber(warehouseProductId, warehouseId, productId, batchNumber);
            Model.Product product = await _productRepository.FindByIdAsync(productId);

            return new ProductQuantity
            {
                OnHandQuantity = warehouseProducts.Sum(wp => wp.OnHandQuantity) ?? default,
                AllocatedQuantity = warehouseProducts.Sum(wp => wp.AllocatedQuantity) ?? default,
                PhysicalQuantity = warehouseProducts.Sum(wp => wp.PhysicalQuantity) ?? default,
                UnitCost = warehouseProducts.OrderByDescending(p => p.CreationDate).FirstOrDefault()?.UnitCost ?? 0,
                BaseUOMId = product.DefaultUnitOfMeasureId,
                BaseUOMName = product.DefaultUnitOfMeasure?.UnitOfMeasure1,
                ProductCode = product.ProductCode
            };
        }

        public async Task<IEnumerable<IWarehouseProduct>> GetAllUploadedProductsAsync(int userId)
        {  
            var items = await _warehouseProductRepository.GetAllUploadedroductsAsync(userId);
            return items;

        }

        public void UploadSaveAsync(List<WarehouseProduct> warehouseProductsList)
        {
            _warehouseProductRepository.UploadSaveAsync(warehouseProductsList);
        }

        public async Task<IEnumerable<WarehouseProduct>> GetBatchSerialAsync(int warehouseId, int productId, int qty, bool isBatch)
        {
            IEnumerable<Model.WarehouseProduct> items = await _warehouseProductRepository.GetBatchSerialAsync(warehouseId, productId,qty,isBatch);
            IEnumerable<WarehouseProduct> dataItems = _mapper.Map<IEnumerable<WarehouseProduct>>(items);
            return dataItems;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllByWarehouseAndOnHandQtyAsync(int companyId, int warehouseId)
        {
            IEnumerable<Model.WarehouseProduct> items = await this._warehouseProductRepository.GetAllByWarehouseAndOnHandQtyAsync(companyId, warehouseId);
            IEnumerable<WarehouseProduct> dataItems = _mapper.Map<IEnumerable<WarehouseProduct>>(items);
            return dataItems;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllAsync(int warehouseId, int companyId, string palletCode)
        {
            IEnumerable<Model.WarehouseProduct> items = await _warehouseProductRepository.GetAllAsync(warehouseId, companyId, palletCode);
            IEnumerable<WarehouseProduct> dataItems = _mapper.Map<IEnumerable<WarehouseProduct>>(items);
            return dataItems;

        }

        public async Task PalatalizingAsync(int warehouseId, string palletCode, IEnumerable<WarehouseProduct> warehouseProductList, int modifiedUserId)
        {
            IEnumerable<Model.WarehouseProduct> warehouseProducts = _mapper.Map<IEnumerable<Model.WarehouseProduct>>(warehouseProductList);

            await _warehouseProductRepository.PalatalizingAsync(warehouseId, palletCode, warehouseProducts, modifiedUserId);
        }

        public async Task BreakPalletsAsync(int warehouseProductId, int modifiedUserId)
        {
            await _warehouseProductRepository.BreakPalletsAsync(warehouseProductId, modifiedUserId);

        }
        public async Task BreakAllPalletAsync(int warehouseId, string palletCode, int modifiedUserId)
        {
            await _warehouseProductRepository.BreakAllPalletAsync(warehouseId, palletCode, modifiedUserId);

        }

        public async Task<IEnumerable<string>> GetBatchNumbersByProductAndWarehouseAsync(int productId, int warehouseId)
        {
            IEnumerable<Model.WarehouseProduct> batchNumbers = await _warehouseProductRepository.GetByWarehouseProducts(warehouseId, productId);

            return batchNumbers.Where(p => p.OnHandQuantity > 0).Select(p => p.BatchNumber).Distinct();
        }

        public async Task<WarehouseProduct> GetByMachineIdAndBatchNumberAsync(int machineId, string batchNumber)
        {
            Model.WarehouseProduct item = await _warehouseProductRepository.GetByMachineIdAndBatchNumberAsync(machineId, batchNumber);
            WarehouseProduct dataItem = _mapper.Map<WarehouseProduct>(item);

            return dataItem;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsByProductCategoriesAsync(int machineId, List<int> productCategoryList)
        {
            var records = await _warehouseProductRepository.GetWarehouseProductsByProductCategoriesAsync(machineId, productCategoryList);

            return records;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllWithUOMAsync(int warehouseId)
        {
            var records = await _warehouseProductRepository.GetAllWithUOMAsync(warehouseId);

            return records;
        }

        public async Task<IEnumerable<ProductionOrder>> GetFinishedGoodsInMachineWarehouseAsync(int machineId)
        {
            var records = await _warehouseProductRepository.GetFinishedGoodsInMachineWarehouseAsync(machineId);

            return records;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsForProfileBuildingAsync(int machineId, List<int> productCategoryList)
        {
            var records = await _warehouseProductRepository.GetWarehouseProductsForProfileBuildingAsync(machineId, productCategoryList);

            return records;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetProductionStockLinesAsync(int warehouseId)
        {
            var records = await _warehouseProductRepository.GetProductionStockLinesAsync(warehouseId);

            return records;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetStockInPalletAsync(int companyId, string palletCode)
        {
            IEnumerable<Model.WarehouseProduct> items = await _warehouseProductRepository.GetStockInPalletAsync(companyId, palletCode);
            IEnumerable<WarehouseProduct> dataItems = _mapper.Map<IEnumerable<WarehouseProduct>>(items);
            return dataItems;

        }
    }
}
