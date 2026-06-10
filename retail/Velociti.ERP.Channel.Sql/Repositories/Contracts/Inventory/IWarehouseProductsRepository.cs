using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IWarehouseProductsRepository
    {
        Task<IEnumerable<WarehouseProduct>> GetByProductAsync(int productId);
        Task<int> GetTotalQuantityInHandByProductIdAsync(int productId);
        Task<IEnumerable<WarehouseProduct>> GetByProductAsync(int companyId, int productId);
        Task<bool> IsSerialNumberExists(int companyId, string serialNumber);
        Task<IEnumerable<WarehouseProduct>> GetAllAsync(int companyId);
        Task<IEnumerable<WarehouseProduct>> GetAllAsync(int warehouseId, int companyId, string palletCode);
        Task<WarehouseProduct> GetByWarehouseProductByUnitCost(int wareHouseId, int productId, decimal unitCost);
        Task<WarehouseProduct> GetWarehouseProductBySerialNumberAndUnitCost(int wareHouseId, int productId, string serialNumber, decimal unitCost);
        Task<WarehouseProduct> GetWarehouseProductByBatchNumberAndUnitCost(int wareHouseId, int productId, string batchNumber, decimal unitCost);
        Task<IEnumerable<WarehouseProduct>> GetByWarehouseProducts(int wareHouseId, int productId);
        Task<List<string>> GetWarehouseProductSerials(int warehouseId, int productId, int companyId);
        Task<IEnumerable<WarehouseProduct>> GetSemiFinishedQCProductQuantityAsync(string barcode, int companyId);
        Task<WarehouseProduct> GetAsync(int warehouseId, string barcode);
        Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsBySerialNumber(int wareHouseId, int productId, string serialNumber);
        Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsByBatchNumber(int wareHouseId, int productId, string batchNumber);
        Task<IEnumerable<WarehouseProduct>> GetByWarehouseProducts(int warehouseProductId, int wareHouseId, int productId);
        Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsBySerialNumber(int warehouseProductId, int wareHouseId, int productId, string serialNumber);
        Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsByBatchNumber(int warehouseProductId, int wareHouseId, int productId, string batchNumber);
        Task<IEnumerable<WarehouseProduct>> GetAllByWarehouseAsync(int companyId, int warehouseId);  
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int warehouseId);
        Task<IEnumerable<ShortList>> GetUnitCostShortListAsync(int warehouseId, int productId); 
        Task<ShortList> GetUnitCostByProductIdShortListAsync(int productId);
        Task<IEnumerable<ShortList>> GetUnitCostByBatchShortListAsync(int warehouseId, int productId, string batchNumber);
        Task<IEnumerable<ShortList>> GetUnitCostBySerialShortListAsync(int warehouseId, int productId, string serialNumber);
        Task<IEnumerable<Domain.Entities.Inventory.IWarehouseProduct>> GetAllUploadedroductsAsync(int userId);
        void UploadSaveAsync(List<Domain.Entities.Inventory.WarehouseProduct> warehouseProductList);
        Task<IEnumerable<WarehouseProduct>> GetByProductIdsAsync(IEnumerable<int?> productIds);
        Task<IEnumerable<WarehouseProduct>> GetByProductAndWarehouseIdsAsync(IEnumerable<int?> productIds, IEnumerable<int?> warehouseIds);
        Task<IEnumerable<WarehouseProduct>> GetByProductIdsAndWarehouseIdAsync(IEnumerable<int?> productIds, int warehouseId);
        Task<IEnumerable<WarehouseProduct>> GetByProductIdsAndWarehouseIdAsync(IEnumerable<int> productIds, int warehouseId);
        Task<IEnumerable<WarehouseProduct>> GetByProductIdsAndWarehouseIdAndDateAsync(IEnumerable<int> productIds, int warehouseId);
        Task UpdateRangeAsync(IEnumerable<WarehouseProduct> warehouseProducts);
        Task<IEnumerable<WarehouseProduct>> GetBatchSerialAsync(int warehouseId, int productId, int qty, bool isBatch);
        Task<IEnumerable<WarehouseProduct>> GetProductDetails(int warehouseId, int productId, string serialNo, string batchNo);
        Task SaveAsync(WarehouseProduct warehouseProduct);
        Task<IEnumerable<WarehouseProduct>> GetAllByWarehouseAndOnHandQtyAsync(int companyId, int warehouseId);
        Task PalatalizingAsync(int warehouseId, string palletCode, IEnumerable<WarehouseProduct> warehouseProducts, int modifiedUserId);
        Task BreakPalletsAsync(int warehouseProductId, int modifiedUserId);
        Task BreakAllPalletAsync(int warehouseId, string palletCode, int modifiedUserId);
        Task<WarehouseProduct> GetByMachineIdAndBatchNumberAsync(int machineId, string batchNumber);
        Task<IEnumerable<Domain.Entities.Inventory.WarehouseProduct>> GetWarehouseProductsByProductCategoriesAsync(int machineId, List<int> productCategoryList);
        Task<List<WarehouseProduct>> GetByBarcodeAsync(int warehouseId, string barcode);
        Task<IEnumerable<Domain.Entities.Inventory.WarehouseProduct>> GetAllWithUOMAsync(int warehouseId);
        Task DeleteAsync(WarehouseProduct warehouseProduct);
        Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetFinishedGoodsInMachineWarehouseAsync(int machineId);
        Task<IEnumerable<Domain.Entities.Inventory.WarehouseProduct>> GetWarehouseProductsForProfileBuildingAsync(int machineId, List<int> productCategoryList);
        Task<IEnumerable<Domain.Entities.Inventory.WarehouseProduct>> GetProductionStockLinesAsync(int warehouseId);
        Task<IEnumerable<WarehouseProduct>> GetProductionStockLinesForTransferAsync(int warehouseId, int productId);
        Task<IEnumerable<WarehouseProduct>> GetStockInPalletAsync(int companyId, string palletCode);
        Task<IEnumerable<WarehouseProduct>> GetByProductIdsAndWarehouseIdsAsync(IEnumerable<int?> productIds, IEnumerable<int?> warehouseIds);
    }
}
