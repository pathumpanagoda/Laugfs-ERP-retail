using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockAdjustmentLineService : IStockAdjustmentLineService
    {
        private readonly IStockAdjustmentLinesRepository _stockAdjustmentLinesRepository;
        private readonly IProductRepository _productRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;  
        private readonly IMapper _mapper;

        public StockAdjustmentLineService(IStockAdjustmentLinesRepository stockAdjustmentLinesRepository
            , IProductRepository productRepository
            , IWarehouseProductService warehouseProductService
            , IWarehouseProductsRepository warehouseProductsRepository  
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _warehouseProductService = warehouseProductService;
            _warehouseProductsRepository = warehouseProductsRepository;
            _stockAdjustmentLinesRepository = stockAdjustmentLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StockAdjustmentLine>> GetAsync(int stockAdjustmentId, int companyId)
        {
            IEnumerable<Model.StockAdjustmentLine> items = await _stockAdjustmentLinesRepository.GetAsync(stockAdjustmentId);
            IEnumerable<StockAdjustmentLine> dataItems = _mapper.Map<IEnumerable<StockAdjustmentLine>>(items);

            return dataItems;
        }

        public async Task<StockAdjustmentLine> AddStockAdjustmentLineAsync(int warehouseProductId, int companyId, int warehouseId, StockAdjustmentLine stockAdjustmentLine)
        {
            var product = await _productRepository.FindByIdAsync(stockAdjustmentLine.ProductId.Value);
            var productDetails = new Domain.Entities.Procurement.ProductQuantity();

            if (stockAdjustmentLine.UnitCost > 0 && stockAdjustmentLine.AdjustmentQuantity >= 0)
            {
                WarehouseProduct warehouseProduct = new WarehouseProduct();

                if (product.NatureEnum == 3)
                {
                    warehouseProduct = _mapper.Map<WarehouseProduct>(await _warehouseProductsRepository.GetWarehouseProductBySerialNumberAndUnitCost(warehouseId, stockAdjustmentLine.ProductId.Value, stockAdjustmentLine.SerialNumber, stockAdjustmentLine.UnitCost ?? 0));

                    if (warehouseProduct == null && (await _warehouseProductsRepository.IsSerialNumberExists(companyId, stockAdjustmentLine.SerialNumber)))
                        throw new Exception("Duplicate Serial Number.");
                }
                else if (product.NatureEnum == 2)
                {
                    warehouseProduct = _mapper.Map<WarehouseProduct>(await _warehouseProductsRepository.GetWarehouseProductByBatchNumberAndUnitCost(warehouseId, stockAdjustmentLine.ProductId.Value, stockAdjustmentLine.BatchNumber, stockAdjustmentLine.UnitCost ?? 0));
                }
                else
                    warehouseProduct = _mapper.Map<WarehouseProduct>(await _warehouseProductsRepository.GetByWarehouseProductByUnitCost(warehouseId, stockAdjustmentLine.ProductId.Value, stockAdjustmentLine.UnitCost ?? 0));


                if (warehouseProduct == default)
                {
                    warehouseProduct = new WarehouseProduct();
                    warehouseProduct.CompanyId = companyId;
                    warehouseProduct.WarehouseId = warehouseId;
                    warehouseProduct.ProductId = stockAdjustmentLine.ProductId.Value;
                    warehouseProduct.LotNumber = stockAdjustmentLine.LotNumber;
                    warehouseProduct.BatchNumber = stockAdjustmentLine.BatchNumber;
                    warehouseProduct.SerialNumber = stockAdjustmentLine.SerialNumber;
                    warehouseProduct.UnitCost = stockAdjustmentLine.UnitCost;
                    warehouseProduct.UnitOfMeasureId = stockAdjustmentLine.UnitOfMeasureId;
                    warehouseProduct.PhysicalQuantity = stockAdjustmentLine.AdjustmentQuantity;
                    warehouseProduct.ModifiedUserId = stockAdjustmentLine.ModifiedUserId;

                    await _warehouseProductsRepository.SaveAsync(_mapper.Map<Model.WarehouseProduct>(warehouseProduct));
                }
                else
                    warehouseProductId = warehouseProduct.WarehouseProductId;

            }

            if (product.NatureEnum == 3)
            {
                productDetails = await _warehouseProductService.GetProductQuantityByWarehouseAndProductSerialNumber(warehouseProductId, warehouseId, stockAdjustmentLine.ProductId.Value, stockAdjustmentLine.SerialNumber);
            }
            else if (product.NatureEnum == 2)
            {
                productDetails = await _warehouseProductService.GetProductQuantityByWarehouseAndProductBatchNumber(warehouseProductId, warehouseId, stockAdjustmentLine.ProductId.Value, stockAdjustmentLine.BatchNumber);
            }
            else
                productDetails = await _warehouseProductService.GetProductQuantityByWarehouseAndProduct(warehouseProductId, warehouseId, stockAdjustmentLine.ProductId.Value);
            
            stockAdjustmentLine.ProductName = product.ProductDescription;
            stockAdjustmentLine.UnitOfMeasureId = productDetails.BaseUOMId ?? 0;
            stockAdjustmentLine.UnitOfMeasureName = productDetails.BaseUOMName;
            stockAdjustmentLine.OnHandQuantity = productDetails.OnHandQuantity;
            stockAdjustmentLine.AllocatedQuantity = productDetails.AllocatedQuantity;
            return stockAdjustmentLine;
        }
    }
}
