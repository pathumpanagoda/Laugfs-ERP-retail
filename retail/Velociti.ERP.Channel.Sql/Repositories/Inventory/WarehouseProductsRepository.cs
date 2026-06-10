using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Common;
using Microsoft.Data.SqlClient;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class WarehouseProductsRepository : IWarehouseProductsRepository
    {
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly MarangoniERPContext _context;

        public WarehouseProductsRepository(MarangoniERPContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<WarehouseProduct>> GetByProductAsync(int productId)
        {
            var result = await _context.WarehouseProducts.Where(p => p.ProductId == productId && p.OnHandQuantity > 0).AsNoTracking().ToListAsync();

            return result;
        }

        public async Task<int> GetTotalQuantityInHandByProductIdAsync(int productId)
        {
            var result = await _context.WarehouseProducts.Where(p => p.ProductId == productId).SumAsync(p => p.OnHandQuantity);
            if (result == null)
            {
                result = 0;
            }

            return (int)result;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetByProductAsync(int companyId, int productId)
        {
            var result = await _context.WarehouseProducts.Where(p => p.CompanyId == companyId && p.ProductId == productId && p.OnHandQuantity > 0).ToListAsync();

            return result;
        }

        public async Task<bool> IsSerialNumberExists(int companyId, string serialNumber)
        {
            return await _context.WarehouseProducts.AnyAsync(wp => wp.CompanyId == companyId && wp.SerialNumber == serialNumber);
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllAsync(int companyId)
        {
            var result = await _context.WarehouseProducts.Where(p => p.CompanyId == companyId && p.OnHandQuantity > 0).ToListAsync();

            return result;
        }
        public async Task<WarehouseProduct> GetByWarehouseProductByUnitCost(int wareHouseId, int productId, decimal unitCost)
        {
            var result = await _context.WarehouseProducts.FirstOrDefaultAsync(c => c.WarehouseId == wareHouseId && c.ProductId == productId && c.UnitCost == unitCost);

            return result;
        }
        public async Task<WarehouseProduct> GetWarehouseProductBySerialNumberAndUnitCost(int wareHouseId, int productId, string serialNumber, decimal unitCost)
        {
            var result = await _context.WarehouseProducts.FirstOrDefaultAsync(c => c.WarehouseId == wareHouseId && c.ProductId == productId && c.SerialNumber == serialNumber && c.UnitCost == unitCost);

            return result;
        }
        public async Task<WarehouseProduct> GetWarehouseProductByBatchNumberAndUnitCost(int wareHouseId, int productId, string batchNumber, decimal unitCost)
        {
            var result = await _context.WarehouseProducts.FirstOrDefaultAsync(c => c.WarehouseId == wareHouseId && c.ProductId == productId && c.BatchNumber == batchNumber && c.UnitCost == unitCost);

            return result;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetByWarehouseProducts(int wareHouseId, int productId)
        {
            return await _context.WarehouseProducts
                                .AsNoTracking()
                                .Include(c => c.Product)
                                .Where(c => c.WarehouseId == wareHouseId &&
                                           c.ProductId == productId)
                                .ToListAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetSemiFinishedQCProductQuantityAsync(string barcode, int companyId)
        {
            var result = await _context.WarehouseProducts.Include(c => c.Warehouse).Include(c => c.Product).Where(c => c.Warehouse.WarehouseCode == "SFGQC" && c.BatchNumber == barcode && c.CompanyId == companyId && c.ExpiryDate == null).ToListAsync();

            return result;
        }

        public async Task<List<string>> GetWarehouseProductSerials(int warehouseId, int productId, int companyId)
        {
            return await _context.WarehouseProducts.Where(c => c.WarehouseId == warehouseId && c.ProductId == productId && c.CompanyId == companyId && c.ExpiryDate == null && (!string.IsNullOrEmpty(c.SerialNumber)) ).Select(c => c.SerialNumber).ToListAsync();
        }
        public async Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsBySerialNumber(int wareHouseId, int productId, string serialNumber)
        {
            var result = await _context.WarehouseProducts.Include(c => c.Product).Where(c => c.WarehouseId == wareHouseId && c.ProductId == productId && c.SerialNumber == serialNumber).ToListAsync();

            return result;
        }
        public async Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsByBatchNumber(int wareHouseId, int productId, string batchNumber)
        {
            var result = await _context.WarehouseProducts.Include(c => c.Product).Where(c => c.WarehouseId == wareHouseId && c.ProductId == productId && c.BatchNumber == batchNumber).ToListAsync();

            return result;
        }
        public async Task<IEnumerable<WarehouseProduct>> GetByWarehouseProducts(int warehouseProductId, int wareHouseId, int productId)
        {
            var result = await _context.WarehouseProducts.Include(c => c.Product).Where(c => c.WarehouseProductId == warehouseProductId && c.WarehouseId == wareHouseId && c.ProductId == productId).ToListAsync();

            return result;
        }
        public async Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsBySerialNumber(int warehouseProductId, int wareHouseId, int productId, string serialNumber)
        {
            var result = await _context.WarehouseProducts.Include(c => c.Product).Where(c => c.WarehouseProductId == warehouseProductId && c.WarehouseId == wareHouseId && c.ProductId == productId && c.SerialNumber == serialNumber).ToListAsync();

            return result;
        }
        public async Task<IEnumerable<WarehouseProduct>> GetWarehouseProductsByBatchNumber(int warehouseProductId, int wareHouseId, int productId, string batchNumber)
        {
            var result = await _context.WarehouseProducts.Include(c => c.Product).Where(c => c.WarehouseProductId == warehouseProductId && c.WarehouseId == wareHouseId && c.ProductId == productId && c.BatchNumber == batchNumber).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.WarehouseProduct>> GetWarehouseProductsByProductCategoriesAsync(int machineId, List<int> productCategoryList)
        {
            var result = (from wp in _context.WarehouseProducts
                          join p in _context.Products on wp.ProductId equals p.ProductId
                          join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                          join ma in _context.Machines on new { A = w.WarehouseCode, B = w.CompanyId } equals new { A = ma.MachineCode, B = ma.CompanyId }
                          where ma.MachineId == machineId
                             && productCategoryList.Contains(p.CategoryEnum.Value)
                          group new { wp, p } by new { wp.ProductId, p.ProductCode, p.ProductDescription } into grp
                          select new Domain.Entities.Inventory.WarehouseProduct
                          {
                              ProductId = grp.Key.ProductId,
                              ProductCode = grp.Key.ProductCode,
                              ProductName = grp.Key.ProductDescription,
                              OnHandQuantity = grp.Sum(p => p.wp.OnHandQuantity ?? 0)
                          }).ToListAsync();

            return await result;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.WarehouseProduct>> GetWarehouseProductsForProfileBuildingAsync(int machineId, List<int> productCategoryList)
        {
            var result = (from wp in _context.WarehouseProducts
                          join p in _context.Products on wp.ProductId equals p.ProductId
                          join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                          join ma in _context.Machines on new { A = w.WarehouseCode, B = w.CompanyId } equals new { A = ma.MachineCode, B = ma.CompanyId }
                          join pbw in _context.ProfileBuildingWarehouseProducts on new { A = wp.WarehouseProductId, B = machineId } equals new { A = (int)pbw.WarehouseProductId, B = (int)pbw.MachineId } into pbw_join
                          from pbw in pbw_join.DefaultIfEmpty()
                          where ma.MachineId == machineId
                             && productCategoryList.Contains(p.CategoryEnum.Value)
                             && wp.OnHandQuantity > 0
                          group new { wp, p } by new { wp.WarehouseProductId, wp.ProductId, p.ProductCode, p.ProductDescription, wp.BatchNumber, pbw.SequenceNumber } into grp
                          select new Domain.Entities.Inventory.WarehouseProduct
                          {
                              WarehouseProductId = grp.Key.WarehouseProductId,
                              ProductId = grp.Key.ProductId,
                              ProductCode = grp.Key.ProductCode,
                              ProductName = grp.Key.ProductDescription,
                              BatchNumber = grp.Key.BatchNumber,
                              SequenceNumber = grp.Key.SequenceNumber,
                              OnHandQuantity = grp.Sum(p => p.wp.OnHandQuantity ?? 0)
                          }).ToListAsync();

            return await result;
        }

        public async Task<WarehouseProduct> GetByMachineIdAndBatchNumberAsync(int machineId, string batchNumber)
        {
            var machine = await _context.Machines.FindAsync(machineId);

            var result = from wp in _context.WarehouseProducts
                         join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                         where w.WarehouseCode == machine.MachineCode
                            && w.CompanyId == machine.CompanyId
                            && wp.BatchNumber == batchNumber
                         select wp;

            return await result.SingleOrDefaultAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllByWarehouseAsync(int companyId, int warehouseId)
        {
            var result = await _context.WarehouseProducts
                .Include(c => c.Product)
                .ThenInclude(c => c.Brand)
                .Include(c => c.Warehouse)
                .Include(c => c.UnitOfMeasure)
                .Where(p => p.WarehouseId == warehouseId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllByWarehouseAndOnHandQtyAsync(int companyId, int warehouseId)
        {
            var result = await _context.WarehouseProducts
                .Include(c => c.Product)
                .Include(c => c.Warehouse)
                .Include(c => c.UnitOfMeasure)
                .Where(p => p.WarehouseId == warehouseId && p.OnHandQuantity > 0).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.WarehouseProduct>> GetAllWithUOMAsync(int warehouseId)
        {
            var result = from wp in _context.WarehouseProducts
                         join p in _context.Products on wp.ProductId equals p.ProductId
                         join puom in _context.ProductUnitOfMeasures on p.ProductId equals puom.ProductId
                         join uom in _context.UnitOfMeasures on puom.UnitOfMeasureId equals uom.UnitOfMeasureId
                         where wp.WarehouseId == warehouseId
                            && wp.OnHandQuantity > 0
                         select new Domain.Entities.Inventory.WarehouseProduct
                         {
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             SerialNumber = wp.SerialNumber,
                             BatchNumber = wp.BatchNumber,
                             Grade = wp.Grade != null ? wp.Grade.ToString() : null,
                             PalletCode = wp.PalletCode,
                             UnitOfMeasureName = uom.UnitOfMeasure1,
                             UnitCost = wp.UnitCost * puom.Conversion,
                             OnHandQuantityInDecimal = wp.OnHandQuantity / (decimal)puom.Conversion
                         };

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetByProductIdsAsync(IEnumerable<int?> productIds)
        {
            return await _context.WarehouseProducts.Where(p => productIds.Contains(p.ProductId) && p.OnHandQuantity > 0).ToListAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetByProductAndWarehouseIdsAsync(IEnumerable<int?> productIds, IEnumerable<int?> warehouseIds)
        {
            try
            {
                return await _context.WarehouseProducts.Where(wp => productIds.Contains(wp.ProductId) && warehouseIds.Contains(wp.WarehouseId))
                                                       .ToListAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int warehouseId)
        {
            var products = await (
                from wp in _context.WarehouseProducts
                join p in _context.Products on wp.ProductId equals p.ProductId
                where wp.WarehouseId == warehouseId
                select new ShortList
                {
                    Id = p.ProductId,
                    Description = p.ProductDescription
                }
            ).Distinct().ToListAsync();

            return products;

        }

        public async Task<IEnumerable<ShortList>> GetUnitCostShortListAsync(int warehouseId, int productId)
        {
            var products = (from wi in _context.WarehouseProducts
                            where wi.WarehouseId == warehouseId
                            && wi.ProductId == productId
                            && wi.ExpiryDate == null
                            select new ShortList
                            {
                                Id = wi.WarehouseProductId,
                                //Description = wi.UnitCost.ToString(),
                                Description = string.Format("{0:0.0000}", wi.UnitCost),
                            }).Distinct();

            return await products.ToListAsync();
        }

        public async Task<ShortList> GetUnitCostByProductIdShortListAsync(int productId)
        {
            var products = (from wi in _context.WarehouseProducts
                            where wi.ProductId == productId
                            && wi.ExpiryDate == null
                            orderby wi.CreationDate descending
                            select new ShortList
                            {
                                Id = wi.WarehouseProductId,
                                //Description = wi.UnitCost.ToString(),
                                Description = string.Format("{0:0.0000}", wi.UnitCost),
                            }).FirstOrDefaultAsync();

            return await products;
        }

        public async Task<IEnumerable<ShortList>> GetUnitCostBySerialShortListAsync(int warehouseId, int productId, string serialNumber)
        {
            var products = (from wi in _context.WarehouseProducts
                            where wi.WarehouseId == warehouseId
                            && wi.ProductId == productId
                            && wi.SerialNumber == serialNumber
                            && wi.ExpiryDate == null
                            select new ShortList
                            {
                                Id = wi.WarehouseProductId,
                                //Description = wi.UnitCost.ToString(),
                                Description = string.Format("{0:0.0000}", wi.UnitCost),
                            }).Distinct();

            return await products.ToListAsync();
        }

        public async Task<IEnumerable<ShortList>> GetUnitCostByBatchShortListAsync(int warehouseId, int productId, string batchNumber)
        {
            var products = (from wi in _context.WarehouseProducts
                            where wi.WarehouseId == warehouseId
                            && wi.ProductId == productId
                            && wi.BatchNumber == batchNumber
                            && wi.ExpiryDate == null
                            select new ShortList
                            {
                                Id = wi.WarehouseProductId,
                                //Description = wi.UnitCost.ToString(),
                                Description = string.Format("{0:0.0000}", wi.UnitCost),
                            }).Distinct();

            return await products.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.IWarehouseProduct>> GetAllUploadedroductsAsync(int userId)
        {
            var result = from wp in _context.IWarehouseProducts
                         join uom in _context.UnitOfMeasures on wp.UnitOfMeasureId equals uom.UnitOfMeasureId
                         where wp.ModifiedUserId == userId
                         select new Domain.Entities.Inventory.IWarehouseProduct
                         {
                             ProductCode = wp.ProductCode,
                             ProductName = wp.ProductName,
                             WarehouseName = wp.WarehouseName,
                             LotNumber = wp.LotNumber,
                             BatchNumber = wp.BatchNumber,
                             SerialNumber = wp.SerialNumber,
                             UnitCost = wp.UnitCost,
                             UnitOfMeasureName = uom.UnitOfMeasure1,
                             AllocatedQuantity = wp.AllocatedQuantity,
                             OnHandQuantity = wp.OnHandQuantity,
                             PhysicalQuantity = wp.PhysicalQuantity,
                             Remarks = wp.Remarks
                         };

            return await result.ToListAsync();

        }

        public void UploadSaveAsync(List<Domain.Entities.Inventory.WarehouseProduct> warehouseProductList)
        {
            if (warehouseProductList.Count() > 0)
            {
                try
                {
                    _context.Database.ExecuteSqlRaw("DELETE FROM [inv].[I_WarehouseProducts] WHERE ModifiedUserId = " + warehouseProductList.First().ModifiedUserId);
                    int unitOfMeasureId = 0;

                    foreach (var warehouseProduct in warehouseProductList)
                    {
                        UnitOfMeasure unitOfMeasure = _context.UnitOfMeasures.FirstOrDefault(c => c.UnitOfMeasure1 == warehouseProduct.UnitOfMeasure1);

                        if (unitOfMeasure != null)
                            unitOfMeasureId = unitOfMeasure.UnitOfMeasureId;

                        var rows = _context.Database.ExecuteSqlRaw(
                                    "INSERT INTO [inv].[I_WarehouseProducts](ProductCode,ProductName,WarehouseName,LotNumber,BatchNumber,SerialNumber,UnitCost, UnitOfMeasureId, AllocatedQuantity, OnHandQuantity, PhysicalQuantity, Remarks, CreationDate, ModifiedUserId) VALUES(@ProductCode,@ProductName,@WarehouseName,@LotNumber,@BatchNumber,@SerialNumber,@UnitCost, @UnitOfMeasureId, @AllocatedQuantity, @OnHandQuantity, @PhysicalQuantity, @Remarks, @CreationDate, @ModifiedUserId)"
                                    , new SqlParameter("@ProductCode", warehouseProduct.ProductCode)
                                    , new SqlParameter("@ProductName", warehouseProduct.ProductName)
                                    , new SqlParameter("@WarehouseName", warehouseProduct.WarehouseName)
                                    , new SqlParameter("@LotNumber", warehouseProduct.LotNumber == null ? "" : warehouseProduct.LotNumber)
                                    , new SqlParameter("@BatchNumber", warehouseProduct.BatchNumber == null ? "" : warehouseProduct.BatchNumber)
                                    , new SqlParameter("@SerialNumber", warehouseProduct.SerialNumber == null ? "" : warehouseProduct.SerialNumber)
                                    , new SqlParameter("@UnitCost", warehouseProduct.UnitCost == null ? 0 : warehouseProduct.UnitCost)
                                    , new SqlParameter("@UnitOfMeasureId", unitOfMeasureId)
                                    , new SqlParameter("@AllocatedQuantity", warehouseProduct.AllocatedQuantity == null ? 0 : warehouseProduct.AllocatedQuantity)
                                    , new SqlParameter("@OnHandQuantity", warehouseProduct.OnHandQuantity == null ? 0 : warehouseProduct.OnHandQuantity)
                                    , new SqlParameter("@PhysicalQuantity", warehouseProduct.PhysicalQuantity == null ? 0 : warehouseProduct.PhysicalQuantity)
                                    , new SqlParameter("@Remarks", warehouseProduct.Remarks == null ? "" : warehouseProduct.Remarks)
                                    , new SqlParameter("@CreationDate", DateTime.Now)
                                    , new SqlParameter("@ModifiedUserId", warehouseProduct.ModifiedUserId)
                                );
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<WarehouseProduct> warehouseProducts)
        {
            try
            {
                var newStockLines = warehouseProducts.Where(p => p.WarehouseProductId == default);
                _context.AddRange(newStockLines);

                var updatedStockLines = warehouseProducts.Where(p => p.WarehouseProductId != default);
                _context.UpdateRange(updatedStockLines);

                var stockLinesToDelete = warehouseProducts.Where(p => p.OnHandQuantity == 0 && p.AllocatedQuantity == 0);
                _context.RemoveRange(stockLinesToDelete);

                await _context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task SaveAsync(List<WarehouseProduct> warehouseProduct)
        {
            //if (warehouse.WarehouseId == default)
            //{
            //    warehouse.CreationDate = DateTime.Now;
            //    await _context.Warehouses.AddAsync(warehouse);
            //}
            //else
            //{
            //    _context.Warehouses.Attach(warehouse);
            //    _context.Entry(warehouse).State = EntityState.Modified;
            //}

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetBatchSerialAsync(int warehouseId, int productId, int qty, bool isBatch)
        {
            if (isBatch)
            {
                return await _context.WarehouseProducts.Where(p => p.ProductId == productId && p.WarehouseId == warehouseId && p.OnHandQuantity > 0).AsNoTracking().ToListAsync();
            }
            else
            {
                return await _context.WarehouseProducts.Where(p => p.ProductId == productId && p.WarehouseId == warehouseId && p.OnHandQuantity > 0).OrderBy(c => c.CreationDate).Take(qty).AsNoTracking().ToListAsync();
            }
        }

        public async Task<IEnumerable<WarehouseProduct>> GetProductDetails(int warehouseId, int productId, string serialNo, string batchNo)
        {
            var product = await _context.Products.FindAsync(productId);

            var result = _context.WarehouseProducts.Where(p => p.ProductId == productId && p.WarehouseId == warehouseId);
            if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                result = result.Where(p => p.SerialNumber == serialNo);
            else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                result = result.Where(p => p.BatchNumber == batchNo);

            return await result.ToListAsync();
        }

        public async Task SaveAsync(WarehouseProduct warehouseProduct)
        {
            if (warehouseProduct.WarehouseProductId == default)
            {
                warehouseProduct.CreationDate = DateTime.Now;

                await _context.WarehouseProducts.AddAsync(warehouseProduct);
            }
            else
                _context.WarehouseProducts.Update(warehouseProduct);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllAsync(int warehouseId, int companyId, string palletCode)
        {
            try
            {
                var result = await _context.WarehouseProducts
                    .Include(p => p.Warehouse)
                    .Include(p => p.Product)
                    .Where(p => p.CompanyId == companyId && p.WarehouseId == warehouseId && p.PalletCode == palletCode).ToListAsync();

                if (result.Count() == 0)
                    throw new Exception("Pallet barcode is not available in the selected warehouse");

                return result;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task PalatalizingAsync(int warehouseId, string palletCode, IEnumerable<WarehouseProduct> warehouseProducts, int modifiedUserId)
        {
            foreach (var warehouseProduct in warehouseProducts.ToList())
            {
                if (warehouseProduct != null)
                {
                    warehouseProduct.PalletCode = palletCode;
                    warehouseProduct.ModifiedUserId = modifiedUserId;

                    _context.WarehouseProducts.Attach(warehouseProduct);
                    var entry = _context.Entry(warehouseProduct);

                    entry.Property(co => co.PalletCode).IsModified = true;
                    entry.Property(co => co.ModifiedUserId).IsModified = true;

                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task BreakPalletsAsync(int warehouseProductId, int modifiedUserId)
        {
            WarehouseProduct warehouseProduct = await _context.WarehouseProducts.FirstOrDefaultAsync(p => p.WarehouseProductId == warehouseProductId);

                throw new Exception("Cannot break pallet. The pallet is in some incompleted loading bays.");

            warehouseProduct.PalletCode = null;
            warehouseProduct.ModifiedUserId = modifiedUserId;

            _context.WarehouseProducts.Attach(warehouseProduct);
            var entry = _context.Entry(warehouseProduct);

            entry.Property(co => co.PalletCode).IsModified = true;
            entry.Property(co => co.ModifiedUserId).IsModified = true;

            await _context.SaveChangesAsync();

        }

        public async Task BreakAllPalletAsync(int warehouseId, string palletCode, int modifiedUserId)
        {
            List<Model.WarehouseProduct> warehouseProducts = await _context.WarehouseProducts.Where(p => p.WarehouseId == warehouseId && p.PalletCode == palletCode).ToListAsync();

            if (warehouseProducts.Count() == 0)
                throw new Exception("Pallet is not available on the selected warehouse.");

            foreach (var line in warehouseProducts)
            {

                line.PalletCode = null;
                line.ModifiedUserId = modifiedUserId;

                _context.WarehouseProducts.Attach(line);
                var entry = _context.Entry(line);

                entry.Property(co => co.PalletCode).IsModified = true;
                entry.Property(co => co.ModifiedUserId).IsModified = true;

                await _context.SaveChangesAsync();

            }
        }

        public async Task<WarehouseProduct> GetAsync(int warehouseId, string barcode)
        {
            var warehouse = await _warehouseRepository.FindByIdAsync(warehouseId);

            var warehouseProduct = await _context.WarehouseProducts.Include(p => p.Product).Include(p => p.Warehouse).SingleOrDefaultAsync(p => p.WarehouseId == warehouseId && p.SerialNumber == barcode);

            return warehouseProduct;
        }

        public async Task<List<WarehouseProduct>> GetByBarcodeAsync(int warehouseId, string barcode)
        {
            var warehouse = await _warehouseRepository.FindByIdAsync(warehouseId);

            var warehouseProducts = await _context.WarehouseProducts.Include(p => p.Product).Include(p => p.Warehouse).Where(p => p.WarehouseId == warehouseId && p.SerialNumber == barcode).ToListAsync();

            if (warehouseProducts.Count() == 0)
                warehouseProducts = await _context.WarehouseProducts.Include(p => p.Product).Include(p => p.Warehouse).Where(p => p.WarehouseId == warehouseId && p.BatchNumber == barcode).ToListAsync();

            return warehouseProducts;
        }

        public async Task DeleteAsync(WarehouseProduct warehouseProduct)
        {
            _context.Remove(warehouseProduct);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetFinishedGoodsInMachineWarehouseAsync(int machineId)
        {
            var startDate = new DateTime(2020, 9, 1);

            var machineWarehouse = await (from ma in _context.Machines
                                       join w in _context.Warehouses on new { A = ma.MachineCode, B = ma.CompanyId } equals new { A = w.WarehouseCode, B = w.CompanyId }
                                       where ma.MachineId == machineId
                                       select w).FirstAsync();

            var result = from wp in _context.WarehouseProducts
                         join po in _context.ProductionOrders on new { A = wp.SerialNumber, B = (int)wp.CompanyId } equals new { A = po.Barcode, B = po.CompanyId }
                         join pol in _context.ProductionOrderLines on new { A = po.ProductionOrderId, B = machineId } equals new { A = (int)pol.ProductionOrderId, B = (int)pol.MachineId }
                         join p in _context.Products on wp.ProductId equals p.ProductId
                         where pol.MachineId == machineId
                            && wp.WarehouseId == machineWarehouse.WarehouseId
                            && p.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.FinishedGoods
                         select new Domain.Entities.Manufacturing.ProductionOrder
                         {
                             ProductionOrderId = pol.ProductionOrderLineId,
                             ProductCode = p.ProductCode,
                             ProductDescription = p.ProductDescription,
                             Barcode = wp.SerialNumber,
                             ActualStartDateTime = pol.ActualStartDateTime,
                             ActualEndDateTime = pol.ActualEndDateTime
                         };

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.WarehouseProduct>> GetProductionStockLinesAsync(int warehouseId)
        {
            var result = from pwp in _context.ProductionWarehouseProducts
                         join wp in _context.WarehouseProducts on pwp.WarehouseProductId equals wp.WarehouseProductId
                         join p in _context.Products on wp.ProductId equals p.ProductId
                         where wp.WarehouseId == warehouseId
                         select new Domain.Entities.Inventory.WarehouseProduct
                         {
                             WarehouseProductId = wp.WarehouseProductId,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             BatchNumber = wp.BatchNumber,
                             OnHandQuantity = wp.OnHandQuantity,
                             CreationDate = wp.CreationDate
                         };

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetProductionStockLinesForTransferAsync(int warehouseId, int productId)
        {
            var result = from pwp in _context.ProductionWarehouseProducts
                         join wp in _context.WarehouseProducts on pwp.BatchNumber equals wp.BatchNumber
                         where wp.ProductId == productId
                            && wp.WarehouseId == warehouseId
                         select wp;

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetStockInPalletAsync(int companyId, string palletCode)
        {
            try
            {
                var result = await _context.WarehouseProducts
                    .Include(p => p.Warehouse)
                    .Include(p => p.Product)
                    .Where(p => p.CompanyId == companyId && p.PalletCode == palletCode).ToListAsync();

                return result;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<IEnumerable<WarehouseProduct>> GetByProductIdsAndWarehouseIdAsync(IEnumerable<int?> productIds, int warehouseId)
        {
            return await _context.WarehouseProducts.Where(wp => productIds.Contains(wp.ProductId) && wp.WarehouseId == warehouseId)
                                                   .Include(wp => wp.Product)
                                                   .OrderByDescending(wp => wp.CreationDate)
                                                   .AsNoTracking()
                                                   .ToListAsync();
        }
        public async Task<IEnumerable<WarehouseProduct>> GetByProductIdsAndWarehouseIdAsync(IEnumerable<int> productIds, int warehouseId)
        {
            return await _context.WarehouseProducts.Where(wp => productIds.Contains(wp.ProductId) && wp.WarehouseId == warehouseId)
                                                   .Include(wp => wp.Product)
                                                   .OrderByDescending(wp => wp.CreationDate)
                                                   .AsNoTracking()
                                                   .ToListAsync();
        }
        
        public async Task<IEnumerable<WarehouseProduct>> GetByProductIdsAndWarehouseIdAndDateAsync(IEnumerable<int> productIds, int warehouseId)
        {
            return await _context.WarehouseProducts.Where(wp => productIds.Contains(wp.ProductId) && wp.WarehouseId == warehouseId)
                                                   .Include(wp => wp.Product)
                                                   .OrderBy(wp => wp.WarehouseProductId)
                                                   .AsNoTracking()
                                                   .ToListAsync();
        }
        public async Task<IEnumerable<WarehouseProduct>> GetByProductIdsAndWarehouseIdsAsync(IEnumerable<int?> productIds, IEnumerable<int?> warehouseIds)
        {
            return await _context.WarehouseProducts.Where(wp => productIds.Contains(wp.ProductId) && warehouseIds.Contains(wp.WarehouseId))
                                                   .Include(wp => wp.Product)
                                                   .OrderByDescending(wp => wp.CreationDate)
                                                   .AsNoTracking()
                                                   .ToListAsync();
        }
    }
}
