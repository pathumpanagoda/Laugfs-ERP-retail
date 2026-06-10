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
    public class StockTransferReceiptLineService : IStockTransferReceiptLineService
    {
        private readonly IStockTransferReceiptLinesRepository _stockTransferReceiptLinesRepository;
        private readonly IStockTransferReceiptsRepository _stockTransferReceiptsRepository;
        private readonly IProductRepository _productRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IStockTransferLineRepository _stockTransferLineRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IUnitOfMeasuresRepository _unitOfMeasuresRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IMapper _mapper;

        public StockTransferReceiptLineService(IStockTransferReceiptLinesRepository stockTransferReceiptLinesRepository
            , IStockTransferReceiptsRepository stockTransferReceiptsRepository
            , IProductRepository productRepository
            , IWarehouseProductsRepository warehouseProductsRepository
            , IStockTransferLineRepository stockTransferLineRepository
            , IWarehouseProductService warehouseProductService
            , IUnitOfMeasuresRepository unitOfMeasuresRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _stockTransferLineRepository = stockTransferLineRepository;
            _warehouseProductService = warehouseProductService;
            _stockTransferReceiptLinesRepository = stockTransferReceiptLinesRepository;
            _stockTransferReceiptsRepository = stockTransferReceiptsRepository;
            _unitOfMeasuresRepository = unitOfMeasuresRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StockTransferReceiptLine>> GetAsync(int stockTransferReceiptId, int companyId)
        {
            IEnumerable<StockTransferReceiptLine> dataItems = await _stockTransferReceiptLinesRepository.GetAsync(stockTransferReceiptId);
            Model.StockTransferReceipt stockTransferReceipt = await _stockTransferReceiptsRepository.FindByIdAsync(stockTransferReceiptId);

            var warehouseIds = new List<int?>
            {
                stockTransferReceipt.FromWarehouseId,
                stockTransferReceipt.ToWarehouseId
            };

            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductsRepository.GetByProductAndWarehouseIdsAsync(dataItems.Select(str => str.ProductId)
                                                                                                                                        , warehouseIds);
            foreach (var strl in dataItems)
            {
                IEnumerable<Model.WarehouseProduct> filteredFromWarehouseProducts = warehouseProducts.Where(wp => wp.ProductId == (strl.ProductId ?? 0)
                                                                                                            && wp.WarehouseId == (stockTransferReceipt.FromWarehouseId ?? 0));
                IEnumerable<Model.WarehouseProduct> filteredToWarehouseProducts = warehouseProducts.Where(wp => wp.ProductId == (strl.ProductId ?? 0)
                                                                                                          && wp.WarehouseId == (stockTransferReceipt.ToWarehouseId ?? 0));

                strl.OnHandFromWHQuantity = filteredFromWarehouseProducts.Sum(wp => wp.OnHandQuantity ?? 0);
                strl.OnHandToWHQuantity = filteredToWarehouseProducts.Sum(wp => wp.OnHandQuantity ?? 0);
                strl.AllocatedFromWHQuantity = filteredFromWarehouseProducts.Sum(wp => wp.AllocatedQuantity ?? 0);
                strl.AllocatedToWHQuantity = filteredToWarehouseProducts.Sum(wp => wp.AllocatedQuantity ?? 0);
                if (strl.DocUnitOfMeasureId != null)
                {
                    var docUnitOfMeasure = await _unitOfMeasuresRepository.FindByIdAsync((int)strl.DocUnitOfMeasureId);
                    strl.DocUnitOfMeasureName = docUnitOfMeasure != null ? docUnitOfMeasure.UnitOfMeasure1 : null;

                    var uoms = await _productUnitOfMeasuresRepository.GetActiveAllByProductAsync(strl.ProductId.Value);
                    foreach (var item in uoms)
                    {
                        if(item.UnitOfMeasureId == strl.DocUnitOfMeasureId.Value)
                        {
                            strl.OnHandFromWHQuantity = strl.OnHandFromWHQuantity / item.Conversion;
                            break;
                        }
                    }
                }
            }

            return dataItems;
        }

        public async Task<StockTransferReceiptLine> AddStockTransferReceiptLineAsync(int companyId, StockTransferReceiptLine stockTransferReceiptLine)
        {
            var product = await _productRepository.FindByIdAsync(stockTransferReceiptLine.ProductId.Value);
            var productDetails = await _warehouseProductService.GetProductQuantity(companyId, stockTransferReceiptLine.ProductId.Value);
            stockTransferReceiptLine.ProductName = product.ProductDescription;
            stockTransferReceiptLine.BaseUnitOfMeasureId = productDetails.BaseUOMId;
            stockTransferReceiptLine.BaseUnitOfMeasureName = productDetails.BaseUOMName;
            return stockTransferReceiptLine;
        }
    }
}
