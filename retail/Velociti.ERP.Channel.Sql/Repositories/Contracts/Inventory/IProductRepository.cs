using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IProductRepository
    {
        Product FindById(int id);
        Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids);
        Task<IEnumerable<Product>> GetAllAsync(int companyId);
        Task<IEnumerable<Product>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<Product>> GetActiveAllBySupplierIdAsync(int companyId, int supplierId);
        Task<IEnumerable<Product>> GetManufacturedGoodsActiveAllAsync(int companyId);
        Task<IEnumerable<Product>> GetLicensedAndRegisteredActiveAllAsync(int companyId);
        Task<IEnumerable<Product>> GetActiveAllByBOMAsync(int companyId, int billOfMaterialId);    
        Task<IEnumerable<Product>> GetActiveAllByWarehouseAsync(int companyId, int warehouseId);  
        Task<IEnumerable<Product>> GetStockTransferProductsAsync(int stockTransferId);
        Task<IEnumerable<Domain.Entities.Inventory.Product>> FindStockTransferProductByIdAsync(int stockTransferId, int productId);    
        Task<Product> FindByIdAsync(int id);
        Task<Product> FindByCodeAsync(string code);  
        //Task SaveAsync(Product product);
        Task ToggleActivationAsync(int productId, int modifiedUserId);
        Task<int> SaveProductAsync(Product product);
        Task<IEnumerable<Product>> GetFilteredProductsAsync(int companyId,List<int> categoryEnum);
        Task<IEnumerable<Product>>  GetActiveAllByProductCodesAsync(int companyId, IEnumerable<string> productCodes);
        Task<Product> GetByBarcodeAsync(string barcode, int companyId);
        Task<IEnumerable<Product>> GetActiveAllByCategoryAsync(int companyId, byte categoryEnum);
        Task<IEnumerable<Product>> GetActiveAllByCategorAndDivisionIdyAsync(int companyId, byte categoryEnum, int divisionId);
        Task<IEnumerable<Product>> GetForDieAssignAsync(int companyId);
        Task<IEnumerable<Product>> GetActiveAllByNatureAsync(int companyId, byte natureEnum);
        Task ValidateTxnQuantityAsync(int productId, int? docUnitOfMeasureId, decimal quantity);
        Task ValidateTxnQuantityAsync(int productId, decimal quantity);

        Task<IEnumerable<Domain.Entities.Common.ViewForm>> GetProductCategoriesShortListAsync(bool isAll);
        Task<IEnumerable<Domain.Entities.Common.ViewForm>> GetProductShortListAsync(bool isAll, string[] categoryEnumList);
        Task<IEnumerable<Product>> GetActiveAllByCategoryAndBrandAsync(int companyId, byte categoryEnum, int brandId);
        
    }
}
