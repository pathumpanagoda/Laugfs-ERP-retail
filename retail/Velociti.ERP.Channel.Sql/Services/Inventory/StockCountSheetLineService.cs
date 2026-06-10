using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockCountSheetLineService : IStockCountSheetLineService
    {
        private readonly IStockCountSheetLinesRepository _stockCountSheetLineRepository;
        private readonly IWarehouseProductService _warehouseProductsService;
        private readonly IStockTransferRepository _stockTransferRepository;
        private readonly IAppSettingsRepository _appSettingsRepository;
        private readonly IProductBrandDiscountRepository _productBrandDiscountRepository;
        private readonly IProductUnitOfMeasureService _productUnitOfMeasureService;
        private readonly IMapper _mapper;

        public StockCountSheetLineService(IStockCountSheetLinesRepository stockCountSheetLineRepository
            , IWarehouseProductService warehouseProductsService
            , IStockTransferRepository stockTransferRepository
            , IAppSettingsRepository appSettingsRepository
            , IProductBrandDiscountRepository productBrandDiscountRepository
            , IProductUnitOfMeasureService productUnitOfMeasureService
            , IMapper mapper)
        {
            _stockCountSheetLineRepository = stockCountSheetLineRepository;
            _warehouseProductsService = warehouseProductsService;
            _stockTransferRepository = stockTransferRepository;
            _appSettingsRepository = appSettingsRepository;
            _productBrandDiscountRepository = productBrandDiscountRepository;
            _productUnitOfMeasureService = productUnitOfMeasureService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StockCountSheetLine>> GetLinesGridInformation(int warehouseId, int companyId, int priceListId, int stockCountSheetId)
        {
            List<StockCountSheetLine> stockCountSheetLines = new List<StockCountSheetLine>();

            var warehouseProducts = await _warehouseProductsService.GetAllByWarehouse(companyId, warehouseId);
            var items = warehouseProducts.Select(w => new { w.ProductId, w.UnitOfMeasure1, w.UnitOfMeasureId,  w.ProductCode, w.ProductBrand, w.ProductName, w.ProductBrandId, w.OnHandQuantity }).Distinct();

            List<WarehouseProduct> warehousep = new List<WarehouseProduct>();
            foreach (var item in items)
            {
                var productItem = warehousep.Where(wp => wp.ProductId == item.ProductId).FirstOrDefault();
                if (productItem == null)
                {
                    warehousep.Add(new WarehouseProduct()
                    {
                        ProductId = item.ProductId,
                        UnitOfMeasure1 = item.UnitOfMeasure1,
                        UnitOfMeasureId = item.UnitOfMeasureId,
                        ProductCode = item.ProductCode,
                        ProductBrand = item.ProductBrand,
                        ProductName = item.ProductName,
                        ProductBrandId = item.ProductBrandId,
                        OnHandQuantity = item.OnHandQuantity
                    });
                }
                else
                {
                    productItem.OnHandQuantity = productItem.OnHandQuantity + item.OnHandQuantity;
                }
                
            }
            

            List<Model.StockCountSheetLine> lastSubmittedStockCountSheet = (List<Model.StockCountSheetLine>)await _stockCountSheetLineRepository.GetLastSubmittedStockAsync(warehouseId, companyId);
            List<Model.StockTransferLine> lastSubmittedStockTransfersToWarehouse = (List<Model.StockTransferLine>)await _stockTransferRepository.GetLastSubmittedStockTransferLinesAsync(warehouseId, companyId);
            List<Model.StockTransferLine> lastSubmittedStockTransfersFromWarehouse = (List<Model.StockTransferLine>)await _stockTransferRepository.GetLastSubmittedStockTransferLinesFromWarehouseAsync(warehouseId, companyId);
            var appSettings = await _appSettingsRepository.GetAllAsync(companyId);

            var existingLines = await _stockCountSheetLineRepository.GetStockCountSheetLinesByStockCountSheetIdAsync(stockCountSheetId);
            var existingStockCountSheetLines = _mapper.Map<IEnumerable<StockCountSheetLine>>(existingLines);

            foreach (var item in warehousep)
            {
                StockCountSheetLine stockCountSheetLine = new StockCountSheetLine();
                var existingProduct = existingStockCountSheetLines.Where(e => e.ProductId == item.ProductId).FirstOrDefault();
                if(existingProduct != null)
                {
                    stockCountSheetLine.StockCountSheetId = existingProduct.StockCountSheetId;
                    stockCountSheetLine.StockCountSheetLineId = existingProduct.StockCountSheetLineId;
                    stockCountSheetLine.ProductId = item.ProductId;
                    stockCountSheetLine.BaseUOM = item.UnitOfMeasure1;
                    stockCountSheetLine.ProductCode = item.ProductCode;
                    stockCountSheetLine.ProductName = item.ProductName;
                    stockCountSheetLine.ProductBrand = item.ProductBrand;
                    stockCountSheetLine.DocUnitOfMeasureId = existingProduct.DocUnitOfMeasureId;
                    stockCountSheetLine.DocUOM = existingProduct.DocUOM;
                    stockCountSheetLine.OpeningStockQuantity = existingProduct.OpeningStockQuantity;
                    stockCountSheetLine.TransferredQuantity = existingProduct.TransferredQuantity;
                    stockCountSheetLine.TotalStockQuantity = existingProduct.TotalStockQuantity;
                    stockCountSheetLine.RemainingQuantity = existingProduct.RemainingQuantity;
                    stockCountSheetLine.VarianceQuantity = existingProduct.VarianceQuantity;
                    stockCountSheetLine.FreeIssuesQuantity = existingProduct.FreeIssuesQuantity;
                    stockCountSheetLine.SoldQuantity = existingProduct.SoldQuantity;
                    stockCountSheetLine.Price = existingProduct.Price;
                    stockCountSheetLine.GrossValue = existingProduct.GrossValue;
                    stockCountSheetLine.DiscountPercentage = existingProduct.DiscountPercentage;
                    stockCountSheetLine.DiscountAmount = existingProduct.DiscountAmount;
                    stockCountSheetLine.NetValue = existingProduct.NetValue;
                }
                else
                {

                    var productSecondaryUOM = await _productUnitOfMeasureService.GetProductSecondaryUnitOfMeasure(item.ProductId, item.UnitOfMeasureId);

                    stockCountSheetLine.ProductId = item.ProductId;
                    stockCountSheetLine.BaseUOM = item.UnitOfMeasure1;
                    stockCountSheetLine.ProductCode = item.ProductCode;
                    stockCountSheetLine.ProductName = item.ProductName;
                    stockCountSheetLine.ProductBrand = item.ProductBrand;
                    stockCountSheetLine.DocUnitOfMeasureId = productSecondaryUOM.UnitOfMeasureId;
                    var transferredQtyToWarehouse = lastSubmittedStockTransfersToWarehouse.FirstOrDefault(s => s.ProductId == item.ProductId);
                    var transferredQtyFromWarehouse = lastSubmittedStockTransfersFromWarehouse.FirstOrDefault(s => s.ProductId == item.ProductId);

                    int transferQty = 0;
                    if(transferredQtyToWarehouse != null && transferredQtyToWarehouse.Quantity != null)
                    {
                        transferQty = (int)transferredQtyToWarehouse.Quantity;
                    }
                    if (transferredQtyFromWarehouse != null && transferredQtyFromWarehouse.Quantity != null)
                    {
                        transferQty = transferQty - (int)transferredQtyFromWarehouse.Quantity;
                    }

                    var openStockQty = lastSubmittedStockCountSheet.FirstOrDefault(s => s.ProductId == item.ProductId);
                    if (transferredQtyToWarehouse != null && transferredQtyToWarehouse.Quantity != null)
                    {
                        stockCountSheetLine.OpeningStockQuantity = openStockQty != null ? openStockQty.RemainingQuantity : (int)((item.OnHandQuantity / productSecondaryUOM.Conversion) - transferredQtyToWarehouse.Quantity);
                    }
                    else
                    {
                        stockCountSheetLine.OpeningStockQuantity = openStockQty != null ? openStockQty.RemainingQuantity : (int)(item.OnHandQuantity / productSecondaryUOM.Conversion);
                    }

                    
                    

                    stockCountSheetLine.TransferredQuantity = transferQty;
                    stockCountSheetLine.TotalStockQuantity = stockCountSheetLine.OpeningStockQuantity + stockCountSheetLine.TransferredQuantity;
                    stockCountSheetLine.RemainingQuantity = 0;
                    stockCountSheetLine.VarianceQuantity = stockCountSheetLine.TotalStockQuantity - stockCountSheetLine.RemainingQuantity;
                    stockCountSheetLine.FreeIssuesQuantity = 0;
                    stockCountSheetLine.SoldQuantity = stockCountSheetLine.VarianceQuantity - stockCountSheetLine.FreeIssuesQuantity;
                    stockCountSheetLine.Price = stockCountSheetLine.Price == null ? 0 : stockCountSheetLine.Price;
                    stockCountSheetLine.GrossValue = stockCountSheetLine.Price * stockCountSheetLine.SoldQuantity;
                    
                    if(item.ProductBrandId != null && item.ProductBrandId != 0)
                    {
                        var productBrandDiscount = await _productBrandDiscountRepository.GetProductBrandDisountByProductIdAsync(item.ProductBrandId, companyId);
                        stockCountSheetLine.DiscountPercentage = productBrandDiscount == null ? 0 : productBrandDiscount.StockCountSheetDiscountPct;
                    }
                    else
                    {
                        stockCountSheetLine.DiscountPercentage = 0;
                    }

                    stockCountSheetLine.DiscountAmount = stockCountSheetLine.DiscountPercentage > 0 ? (stockCountSheetLine.DiscountPercentage * stockCountSheetLine.GrossValue)/100 : 0;
                    stockCountSheetLine.NetValue = stockCountSheetLine.GrossValue - stockCountSheetLine.DiscountAmount;
                }
                if (stockCountSheetLine.TotalStockQuantity > 0)
                {
                    stockCountSheetLines.Add(stockCountSheetLine);
                }
            }
            
            return stockCountSheetLines;
        }
    }
}
