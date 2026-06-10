using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync(int companyId);
        Task<IEnumerable<Product>> GetActiveAllAsync(int companyId);
        Task<Product> FindByIdAsync(int productId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int categoryId, int brandId);
        Task<IEnumerable<ShortList>> GetShortListBySupplierAsync(int companyId, int supplierId);
        Task<IEnumerable<ShortList>> GetLicensedAndRegisteredShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetStockTransferProductsShortListAsync(int stockTransferId);
        Task<IEnumerable<Product>> FindStockTransferProductByIdAsync(int stockTransferId, int productId);  
       
        //Task SaveAsync(Product product);
        Task ToggleActivationAsync(int productId, int modifiedUserId);
        Task<int> SaveProduct(Product product);
        Task<IEnumerable<ShortList>> GetNonServiceProductShortList(int companyId);
        Task<IEnumerable<ShortList>> GetFinishedAndSemiFinishedProductShortListAsync(int companyId);  
        Task<IEnumerable<ShortList>> GetNonServiceProductsByWarehouseShortList(int companyId, int warehouseId); 
        Task<IEnumerable<ShortList>> GetServiceProductShortList(int companyId);
        Task<IEnumerable<ShortList>> GetComponentProductShortList(int companyId);
        Task<IEnumerable<ShortList>> GetFinishedGoodsShortList(int companyId, int categoryEnum);
        Task<IEnumerable<ShortList>> GetManufacturedGoodsShortList(int companyId);
        Task<IEnumerable<ShortList>> GetRawMaterialsShortList(int companyId);
        Task<IEnumerable<ShortList>> GetRawMaterialsByBOMShortList(int companyId, int billOfMaterialId);
        Task<IEnumerable<Product>> GetFilteredProductsAsync(int companyId, List<int> categoryEnum);
        Task<Product> GetByBarcodeAsync(string barcode, int companyId);
        Task<IEnumerable<ShortList>> FinishedProductShortList(int companyId);
        Task<IEnumerable<ShortList>> NonFinishedNonServiceProductShortList(int companyId);
        Task<IEnumerable<ShortList>> FinishedAndServiceProductShortList(int companyId);
        Task<IEnumerable<ShortList>> GetShortListByCategoryAsync(int companyId, byte categoryEnum);
        Task<IEnumerable<ShortList>> GetShortListByCategoryAndDivisionAsync(int companyId, byte categoryEnum, int divisionId);
        Task<IEnumerable<ShortList>> GetForDieAssignAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListByProductNatureAsync(int companyId, byte natureEnum);
        Task<IEnumerable<ShortList>> FinishedProductNonCabinTypeShortList(int companyId);
        Task<IEnumerable<ShortList>> GetNonServiceProductShortListByGRN(int companyId, int grnId);
        Task<IEnumerable<ViewForm>> GetProductCategoriesShortListAsync(bool isAll);
        Task<IEnumerable<ViewForm>> GetProductShortListByCategoriesAsync(bool isAll, string[] categoryEnumList);
        Task<IEnumerable<ShortList>> GetShortListByCategoryAndBrandAsync(int companyId, byte categoryEnum, int brandId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int categoryId, int brandId, int productHierarchyId2);
    }
}
