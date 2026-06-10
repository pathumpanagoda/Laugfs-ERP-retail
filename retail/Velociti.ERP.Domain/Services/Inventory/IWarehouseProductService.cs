using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IWarehouseProductService
    {
        Task<IEnumerable<WarehouseProduct>> GetByWarehouseProducts(int wareHouseId, int productId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId,int warehouseId);
        Task<IEnumerable<ShortList>> GetUnitCostShortListAsync(int warehouseId, int productId); 
        Task<ShortList> GetUnitCostByProductIdShortListAsync(int productId);
        Task<IEnumerable<ShortList>> GetUnitCostBySerialShortListAsync(int warehouseId, int productId, string serialNumber);
        Task<IEnumerable<ShortList>> GetUnitCostByBatchShortListAsync(int warehouseId, int productId, string batchNumber);
        Task<IEnumerable<WarehouseProduct>> GetAllByWarehouse(int companyId, int warehouseId);
        void UploadSaveAsync(List<WarehouseProduct> warehouseProductsList);        
        Task<IEnumerable<IWarehouseProduct>> GetAllUploadedProductsAsync(int warehouseId);
        Task<WarehouseProduct> GetAsync(int warehouseId, string barcode);  
        Task<ProductQuantity> GetProductQuantity(int companyId, int productId);
        Task<IEnumerable<WarehouseProduct>> GetStockDetailsAsync(int companyId, int warehouseId);
        Task<ProductQuantity> GetProductQuantityByWarehouseAndProduct(int warehouseId, int productId);
        Task<List<string>> GetWarehouseProductSerials(int warehouseId, int productId, int companyId);
        Task<ProductQuantity> GetSemiFinishedQCProductQuantityAsync(string barcode, int companyId);
        Task<ProductQuantity> GetProductQuantityByWarehouseAndProductSerialNumber(int warehouseId, int productId, string serialNumber);
        Task<ProductQuantity> GetProductQuantityByWarehouseAndProductBatchNumber(int warehouseId, int productId, string batchNumber);
        Task<ProductQuantity> GetProductQuantityByWarehouseAndProduct(int warehouseProductId, int warehouseId, int productId);
        Task<ProductQuantity> GetProductQuantityByWarehouseAndProductSerialNumber(int warehouseProductId, int warehouseId, int productId, string serialNumber);
        Task<ProductQuantity> GetProductQuantityByWarehouseAndProductBatchNumber(int warehouseProductId, int warehouseId, int productId, string batchNumber);
        Task<IEnumerable<WarehouseProduct>> GetBatchSerialAsync(int warehouseId, int productId,int qty,bool isBatch);
        Task<IEnumerable<WarehouseProduct>> GetAllByWarehouseAndOnHandQtyAsync(int companyId, int warehouseId);
        Task<IEnumerable<WarehouseProduct>> GetAllAsync(int warehouseId, int companyId, string palletCode);
        Task PalatalizingAsync(int warehouseId, string palletCode, IEnumerable<WarehouseProduct> warehouseProductList, int modifiedUserId);
        Task BreakPalletsAsync(int warehouseProductId, int modifiedUserId);
        Task BreakAllPalletAsync(int warehouseId, string palletCode, int modifiedUserId);
        Task<IEnumerable<string>> GetBatchNumbersByProductAndWarehouseAsync(int productId, int warehouseId);
        Task<WarehouseProduct> GetByMachineIdAndBatchNumberAsync(int machineId, string batchNumber);
        Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsByProductCategoriesAsync(int machineId, List<int> productCategoryList);
        Task<List<WarehouseProduct>> GetByBarcodeAsync(int warehouseId, string barcode);
        Task<IEnumerable<WarehouseProduct>> GetAllWithUOMAsync(int warehouseId);
        Task<IEnumerable<ProductionOrder>> GetFinishedGoodsInMachineWarehouseAsync(int machineId);
        Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsForProfileBuildingAsync(int machineId, List<int> productCategoryList);
        Task<IEnumerable<WarehouseProduct>> GetProductionStockLinesAsync(int warehouseId);
        Task<IEnumerable<WarehouseProduct>> GetStockInPalletAsync(int companyId, string palletCode);
    }
}
