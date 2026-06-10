using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public ProductRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , IAuditLogRepository auditLogRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int companyId)
        {
            //var list = _context.Products.Where(p => p.ProductId > 3756);

            //int number = 3189;
            //foreach (var item in list)
            //{
            //    item.Erpcode = number.ToString();

            //    number += 1;
            //}

            //_context.SaveChanges();

            return await _context.Products.Include(p => p.DefaultUnitOfMeasure)
                                          .Include(p => p.Brand)
                                          .Include(p => p.ProductType)
                                          .Include(p => p.DefaultWarehouse)
                                          .Where(p => p.CompanyId == companyId)
                                          .ToListAsync();
        }

        public Product FindById(int id)
        {
            return _context.Products.Include(p => p.DefaultUnitOfMeasure)
                                          .Include(p => p.SupplierProducts)
                                          .AsNoTracking()
                                          .FirstOrDefault(c => c.ProductId == id);
        }
        public async Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids)
        {
            return await _context.Products.Where(p => ids.Contains(p.ProductId)).ToListAsync();
        }

        public async Task<Product> FindByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.DefaultUnitOfMeasure)
                                          .Include(p => p.SupplierProducts)
                                          .Include(p => p.Brand)
                                          .AsNoTracking()
                                          .FirstOrDefaultAsync(c => c.ProductId == id);
        }

        public async Task<Product> FindByCodeAsync(string code)    
        {
            return await _context.Products.Include(p => p.DefaultUnitOfMeasure)
                                          .Include(p => p.SupplierProducts)
                                          .AsNoTracking()
                                          .FirstOrDefaultAsync(c => c.ProductCode == code && c.ExpiryDate == null);
        }
        
        public async Task<IEnumerable<Product>> GetActiveAllAsync(int companyId)
        {
            return await _context.Products.Include(p => p.ProductType).AsNoTracking().Where(p => p.ExpiryDate == null && p.CompanyId == companyId).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetActiveAllBySupplierIdAsync(int companyId, int supplierId)
        {
            var result = from p in _context.Products
                         join s in _context.SupplierProducts on p.ProductId equals s.ProductId
                         where s.SupplierId == supplierId 
                         && p.CompanyId == companyId
                         && !Domain.Entities.Inventory.Product.ServiceProductCategories.Contains(p.CategoryEnum.Value)
                         select new Product
                         {
                             ProductId = p.ProductId,
                             ProductCode = p.ProductCode,
                             ProductDescription = p.ProductDescription
                         };

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetManufacturedGoodsActiveAllAsync(int companyId)
        {
            return await _context.Products.AsNoTracking().Where(p => p.ExpiryDate == null && p.CompanyId == companyId && p.IsManufacturedProduct == true).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetLicensedAndRegisteredActiveAllAsync(int companyId)
        {
            return await _context.Products.AsNoTracking().Where(p => p.ExpiryDate == null && p.CompanyId == companyId
                                                                && p.LicenseTypeEnum == 1 || p.LicenseTypeEnum == 2 || p.LicenseTypeEnum == 4).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetActiveAllByBOMAsync(int companyId, int billOfMaterialId)  
        {
            var result = from p in _context.Products
                         join bl in _context.BillOfMaterialLines on p.ProductId equals bl.ProductId
                         where p.ExpiryDate == null
                         && bl.ExpiryDate == null
                         && bl.BillOfMaterialId == billOfMaterialId
                         && p.CompanyId == companyId
                         select new Product
                         {
                             ProductId = p.ProductId,
                             ProductCode = p.ProductCode,
                             ProductDescription = p.ProductDescription
                         };

            return await result.ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetActiveAllByWarehouseAsync(int companyId, int warehouseId)
        {
            var result = from p in _context.Products
                         join wp in _context.WarehouseProducts on p.ProductId equals wp.ProductId
                         where p.ExpiryDate == null
                         && wp.ExpiryDate == null
                         && wp.WarehouseId == warehouseId
                         && p.CompanyId == companyId
                         select new Product
                         {
                             ProductId = p.ProductId,
                             ProductCode = p.ProductCode,
                             ProductDescription = p.ProductDescription
                         };

            return await result.ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetStockTransferProductsAsync(int stockTransferId)      
        {
            var result = from p in _context.Products
                         join l in _context.StockTransferLines on p.ProductId equals l.ProductId
                         where l.StockTransferId == stockTransferId
                         select new Product
                         {
                             ProductId = p.ProductId,
                             ProductCode = p.ProductCode,
                             ProductDescription = p.ProductDescription
                         };

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.Product>> FindStockTransferProductByIdAsync(int stockTransferId, int productId)  
        {
            var result = from p in _context.Products
                         join l in _context.StockTransferLines on p.ProductId equals l.ProductId
                         join sub in ( from s in _context.StockTransferReceipts
                                       join sl in _context.StockTransferReceiptLines on s.StockTransferReceiptId equals sl.StockTransferReceiptId
                                       where s.StatusEnum == (byte)Domain.Entities.Inventory.StockTransferReceipt.Status.Submitted
                                       group new { s, sl } by new { s.StockTransferId, sl.ProductId } into g
                                       select new
                                       {
                                           StockTransferId = g.Key.StockTransferId,
                                           ProductId = g.Key.ProductId,
                                           BalanceQuantity = g.Sum(x => x.sl.Quantity)
                                       }
                                       ) on new { l.StockTransferId, l.ProductId } equals new { sub.StockTransferId, sub.ProductId } into sub_join
                         from sub in sub_join.DefaultIfEmpty()
                         where l.StockTransferId == stockTransferId
                         && l.ProductId == productId
                         select new Domain.Entities.Inventory.Product
                         {
                             ProductId = p.ProductId,
                             ProductCode = p.ProductCode,
                             ProductDescription = p.ProductDescription,
                             DefaultUnitOfMeasureId = p.DefaultUnitOfMeasureId,
                             TransferQuantity = l.Quantity ?? 0,
                             BalanceQuantity = (l.Quantity ?? 0) - (sub.BalanceQuantity ?? 0)
                         };

            return await result.ToListAsync();
        }
        //public async Task SaveAsync(Product product)
        //{
        //    if (product.ProductId == default)
        //    {
        //        var dupProduct = await _context.Products.FirstOrDefaultAsync(p => p.ProductCode == product.ProductCode);
        //        if (dupProduct != null)
        //            throw new Exception("Product code already exists.");

        //        product.NextLotNumber = 1;

        //        if(product.DefaultUnitOfMeasureId.HasValue)
        //        {
        //            var uomMapping = new ProductUnitOfMeasure
        //            {
        //                UnitOfMeasureId = product.DefaultUnitOfMeasureId.Value,
        //                Conversion = 1,
        //                CreationDate = DateTime.Now,
        //                ModifiedUserId = product.ModifiedUserId
        //            };

        //            product.ProductUnitOfMeasures.Add(uomMapping);
        //        }

        //        product.CreationDate = DateTime.Now;

        //        await _context.Products.AddAsync(product);
        //    }
        //    else
        //    {
        //        if (product.DefaultUnitOfMeasureId.HasValue)
        //        {
        //            var uomExist = _context.ProductUnitOfMeasures.FirstOrDefault(c => c.ProductId == product.ProductId && c.UnitOfMeasureId == product.DefaultUnitOfMeasureId);
        //            if(uomExist == null)
        //            {
        //                var uomMapping = new ProductUnitOfMeasure
        //                {
        //                    UnitOfMeasureId = product.DefaultUnitOfMeasureId.Value,
        //                    Conversion = 1,
        //                    CreationDate = DateTime.Now,
        //                    ModifiedUserId = product.ModifiedUserId
        //                };

        //                product.ProductUnitOfMeasures.Add(uomMapping);
        //            }
                  
        //        }

        //        _context.Products.Attach(product);

        //        _context.Entry(product).State = EntityState.Modified;
        //    }

        //    await _context.SaveChangesAsync();
        //}

        public async Task ToggleActivationAsync(int productId, int modifiedUserId)
        {
            Product product = await _context.Products.FirstAsync(p => p.ProductId == productId);

            product.ExpiryDate = product.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            product.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveProductAsync(Product product)
        {
            if (product.ProductId == default)
            {
                var dupProduct = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == product.ProductCode);
                if (dupProduct != null)
                    throw new Exception("Product code already exists.");

                
                product.NextLotNumber = 1;

                if (product.DefaultUnitOfMeasureId.HasValue)
                {
                    var uomMapping = new ProductUnitOfMeasure
                    {
                        UnitOfMeasureId = product.DefaultUnitOfMeasureId.Value,
                        Conversion = 1,
                        CreationDate = DateTime.Now,
                        ModifiedUserId = product.ModifiedUserId
                    };

                    product.ProductUnitOfMeasures.Add(uomMapping);
                }

                product.CreationDate = DateTime.Now;
                product.ModifiedDate = DateTime.Now;

                await _context.Products.AddAsync(product);
                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(product.ProductCode
                       , Domain.Entities.Administration.Module.DocumentType.Product
                       , Domain.Entities.Common.AuditLog.CREATE
                       , product.CompanyId.Value
                       , product.CreatedUserId.Value);
            }
            else
            {
                if (product.DefaultUnitOfMeasureId.HasValue)
                {
                    var uomExist = _context.ProductUnitOfMeasures.FirstOrDefault(c => c.ProductId == product.ProductId && c.UnitOfMeasureId == product.DefaultUnitOfMeasureId);
                    if (uomExist == null)
                    {
                        var uomMapping = new ProductUnitOfMeasure
                        {
                            UnitOfMeasureId = product.DefaultUnitOfMeasureId.Value,
                            Conversion = 1,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = product.ModifiedUserId
                        };

                        product.ProductUnitOfMeasures.Add(uomMapping);
                    }
                }

                product.ModifiedDate = DateTime.Now;

                _context.Products.Attach(product);
                _context.Entry(product).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(product.ProductCode
                       , Domain.Entities.Administration.Module.DocumentType.Product
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , product.CompanyId.Value
                       , product.ModifiedUserId.Value);
            }

            return product.ProductId;
        }

        public async Task<IEnumerable<Product>> GetFilteredProductsAsync(int companyId, List<int> categoryEnum)
        {
            return await _context.Products.Where(p => p.CompanyId == companyId && categoryEnum.Contains((int)p.CategoryEnum)).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetActiveAllByProductIds(IEnumerable<int> productIds)
        {
            return await _context.Products.Include(p => p.DefaultUnitOfMeasure)
                                          .Where(p => productIds.Contains(p.ProductId) && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetActiveAllByProductCodesAsync(int companyId, IEnumerable<string> productCodes)
        {
            return await _context.Products.Where(p => p.CompanyId == companyId && productCodes.Contains(p.ProductCode) && p.ExpiryDate == null)
                                          .AsNoTracking()
                                          .ToListAsync();
        }

        public async Task<Product> GetByBarcodeAsync(string barcode, int companyId)
        {

            var erpCode = barcode.Substring(0, 4);

            var product = await _context.Products.Where(p => p.CompanyId == companyId && p.Erpcode == erpCode).FirstOrDefaultAsync();

            return product;
        }

        public async Task<IEnumerable<Product>> GetActiveAllByCategoryAsync(int companyId, byte categoryEnum)
        {
            return await _context.Products.Where(p => p.CompanyId == companyId && p.CategoryEnum == categoryEnum && p.ExpiryDate == null)
                                          .AsNoTracking()
                                          .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetActiveAllByCategoryAndBrandAsync(int companyId, byte categoryEnum, int brandId)
        {
            return await _context.Products.Where(p => p.CompanyId == companyId 
                                                && (categoryEnum == 0 || p.CategoryEnum == categoryEnum)
                                                && (brandId == 0 || p.BrandId == brandId)
                                                && p.ExpiryDate == null)
                                          .AsNoTracking()
                                          .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetActiveAllByCategorAndDivisionIdyAsync(int companyId, byte categoryEnum, int divisionId)
        {
            var result = from d in _context.Divisions
                         join wp in _context.WarehouseProducts on d.WarehouseId equals wp.WarehouseId into wp_join
                         from wp in wp_join.DefaultIfEmpty()
                         join p in _context.Products on wp.ProductId equals p.ProductId into p_join
                         from p in p_join.DefaultIfEmpty()
                         where d.DivisionId == divisionId
                            && p.CompanyId == companyId
                         select new Product
                         {
                             ProductId = p.ProductId,
                             ProductCode = p.ProductCode,
                             ProductDescription = p.ProductDescription,
                             CategoryEnum = p.CategoryEnum,
                             ProductHierarchyId4 = p.ProductHierarchyId4
                         };

            if (categoryEnum != 0)
            {
                return await result.Where(p => p.ProductHierarchyId4 == categoryEnum).Distinct().ToListAsync();
            }
            else
            {
                return await result.Distinct().ToListAsync();
            }

        }

        public async Task<IEnumerable<Product>> GetForDieAssignAsync(int companyId)
        {
            var result = from p in _context.Products
                         join pd in _context.ProductDies on p.ProductId equals pd.ProductId into pd_join
                         from pd in pd_join.DefaultIfEmpty()
                         where p.ExpiryDate == null
                            && p.CompanyId == companyId
                            && pd == null
                         select p;

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetActiveAllByNatureAsync(int companyId, byte natureEnum)
        {
            return await _context.Products.Where(p => p.CompanyId == companyId
                                                   && p.ExpiryDate == null
                                                   && p.NatureEnum == natureEnum)
                                          .AsNoTracking()
                                          .ToListAsync();
        }

        public async Task ValidateTxnQuantityAsync(int productId, int? docUnitOfMeasureId, decimal quantity)
        {
            if (docUnitOfMeasureId == null)
                return;

            var product = await _context.Products.AsNoTracking().FirstAsync(p => p.ProductId == productId);

            var modulusValue = quantity % 1;
            if (docUnitOfMeasureId == product.DefaultUnitOfMeasureId && modulusValue != 0)
                throw new Exception($"Cannot put decimal values to default UOM for product - {product.ProductDescription}.");
        }

        public async Task ValidateTxnQuantityAsync(int productId, decimal quantity)
        {
            var product = await _context.Products.AsNoTracking()
                .FirstAsync(p => p.ProductId == productId);

            var modulusValue = quantity % 1;

            // Assume default UOM cannot accept decimals
            if (product.DefaultUnitOfMeasureId != null && modulusValue != 0)
            {
                throw new Exception($"Cannot put decimal values to default UOM for product - {product.ProductDescription}.");
            }
        }

        public async Task<IEnumerable<Domain.Entities.Common.ViewForm>> GetProductCategoriesShortListAsync(bool isAll)
        {
            int isAllSupported = isAll ? 1 : 0;

            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Common.ViewForm>("GetProductCategories",
                        new { IsAllSupported = isAllSupported },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task<IEnumerable<Domain.Entities.Common.ViewForm>> GetProductShortListAsync(bool isAll, string[] categoryEnumList)
        {
            int isAllSupported = isAll ? 1 : 0;
            string categoryEnums = String.Join(",", categoryEnumList);

            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Common.ViewForm>("GetProducts",
                        new { IsAllSupported = isAllSupported, CategoryEnumList = categoryEnums },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }
    }
}
