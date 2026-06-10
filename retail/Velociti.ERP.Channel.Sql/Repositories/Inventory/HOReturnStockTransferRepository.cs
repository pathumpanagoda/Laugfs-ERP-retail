using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class HOReturnStockTransferRepository : IHOReturnStockTransferRepository
    {
        private readonly MarangoniERPContext _context;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUsersRepository _usersRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;

        public HOReturnStockTransferRepository(MarangoniERPContext context
                                      , IDocCodeConfigRepository docCodeConfigRepository
                                      , ITxnLineHistoryRepository txnLineHistoryRepository
                                      , IAuditLogRepository auditLogRepository
                                      , IProductRepository productRepository
                                      , IUsersRepository usersRepository
                                      , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository)
        {
            _context = context;
            _docCodeConfigRepository = docCodeConfigRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _auditLogRepository = auditLogRepository;
            _productRepository = productRepository;
            _usersRepository = usersRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
        }

        public async Task<Model.HoreturnStockTransfer> FindByIdAsync(int id)
        {
            return await _context.HoreturnStockTransfers.Include(p => p.FromWarehouse)
                                          .Include(p => p.ToWarehouse)
                                          .AsNoTracking()
                                          .FirstOrDefaultAsync(c => c.HoreturnStockTransferId == id);
        }

        public async Task CancelAsync(int stockTransferId, int modifiedUserId)
        {
            var record = await _context.HoreturnStockTransfers.FirstAsync(c => c.HoreturnStockTransferId == stockTransferId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.HOReturnStockTransfer.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ConvertAsync(int stockTransferId, int? modifiedUserId)
        {
            var record = await _context.HoreturnStockTransfers.FirstAsync(c => c.HoreturnStockTransferId == stockTransferId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.HOReturnStockTransfer.Status.Converted;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Model.HoreturnStockTransfer>> GetActiveAllAsync(int companyId)
        {
            return await _context.HoreturnStockTransfers.AsNoTracking().Where(p => p.ExpiryDate == null && p.CompanyId == companyId && p.SubmittedDate != null).ToListAsync();
        }
        public async Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from s in _context.HoreturnStockTransfers
                         join f in _context.Warehouses on s.FromWarehouseId equals f.WarehouseId into f_join
                         from f in f_join.DefaultIfEmpty()
                         //join t in _context.Warehouses on s.ToWarehouseId equals t.WarehouseId
                         where s.CompanyId == companyId
                            && s.DocDate >= startDate
                            && s.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(s.DepartmentId)))
                         //&& q.TypeEnum == typeEnum
                         select new Domain.Entities.Inventory.HOReturnStockTransfer
                         {
                             HOReturnStockTransferId = s.HoreturnStockTransferId,
                             DocNumber = s.DocNumber,
                             DocDate = s.DocDate,
                             FromWarehouseName = f.WarehouseName,
                             ToWarehouseName = "",
                             TypeEnum = s.TypeEnum,
                             StatusEnum = s.StatusEnum,
                             StatusName = s.StatusEnum == (byte)Domain.Entities.Inventory.StockTransfer.Status.New ? "New"
                                : s.StatusEnum == (byte)Domain.Entities.Inventory.StockTransfer.Status.Submitted ? "Submitted"
                                : s.StatusEnum == (byte)Domain.Entities.Inventory.StockTransfer.Status.Cancelled ? "Cancelled" : "-",
                             VehicleDetails = s.VehicleDetails,
                             SubmittedDate = s.SubmittedDate,
                             ExpiryDate = s.ExpiryDate,
                             Aodnumber = s.Aodnumber
                         };

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.HOReturnStockTransferId).ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId)
        {
            var fromWarehouse = await this._context.WarehouseProducts.Include(c => c.Product).Include(c => c.UnitOfMeasure).Where(c => c.ProductId == productId && c.WarehouseId == fromWarehouseId && c.OnHandQuantity > 0).ToListAsync();
            var toWarehouse = await this._context.WarehouseProducts.Include(c => c.Product).Include(c => c.UnitOfMeasure).Where(c => c.ProductId == productId && c.WarehouseId == toWarehouseId).ToListAsync();
            if (toWarehouse.Count > 0)
            {
                var result = from f in fromWarehouse
                             join t in toWarehouse on new { A = f.ProductId, B = f.SerialNumber, C = f.BatchNumber, D = f.UnitCost } equals new { A = t.ProductId, B = t.SerialNumber, C = t.BatchNumber, D = t.UnitCost } into t_join
                             from t in t_join.DefaultIfEmpty()
                             select new Domain.Entities.Inventory.HOReturnStockTransferLine
                             {
                                 GeneratedId = f.WarehouseProductId,
                                 ProductCode = f.Product.ProductCode,
                                 ProductName = f.Product.ProductDescription,
                                 FromOnHandQuantity = f.OnHandQuantity,
                                 ToOnHandQuantity = t != null ? t.OnHandQuantity : 0,
                                 FromAllocatedQuantity = f.AllocatedQuantity,
                                 ToAllocatedQuantity = t != null ? t.AllocatedQuantity : 0,
                                 TransferCost = 0,
                                 UnitCost = f.UnitCost,
                                 Quantity = 0,
                                 SerialNumber = f.SerialNumber,
                                 BatchNumber = f.BatchNumber,
                                 UnitOfMeasureName = f.UnitOfMeasure.UnitOfMeasure1,
                                 ProductId = f.ProductId,
                                 BaseUnitOfMeasureId = f.UnitOfMeasureId,
                                 FromOnHandQuantityBaseUOM = f.OnHandQuantity,
                                 ToOnHandQuantityBaseUOM = t != null ? t.OnHandQuantity : 0,

                             };
                return result.Distinct().ToList();
            }
            else
            {
                var result = from f in fromWarehouse
                             select new Domain.Entities.Inventory.HOReturnStockTransferLine
                             {
                                 GeneratedId = f.WarehouseProductId,
                                 ProductCode = f.Product.ProductCode,
                                 ProductName = f.Product.ProductDescription,
                                 FromOnHandQuantity = f.OnHandQuantity,
                                 ToOnHandQuantity = 0,
                                 FromAllocatedQuantity = f.AllocatedQuantity,
                                 ToAllocatedQuantity = 0,
                                 TransferCost = 0,
                                 UnitCost = f.UnitCost,
                                 Quantity = 0,
                                 SerialNumber = f.SerialNumber,
                                 BatchNumber = f.BatchNumber,
                                 UnitOfMeasureName = f.UnitOfMeasure.UnitOfMeasure1,
                                 ProductId = f.ProductId,
                                 BaseUnitOfMeasureId = f.Product.DefaultUnitOfMeasureId,
                                 FromOnHandQuantityBaseUOM = f.OnHandQuantity

                             };
                return result.ToList();
            }

        }

        public async Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode)
        {
            try
            {
                var fromWarehouse = await this._context.WarehouseProducts.Include(c => c.Product).Include(c => c.UnitOfMeasure).Where(c => c.SerialNumber == barcode && c.WarehouseId == fromWarehouseId && c.OnHandQuantity > 0).ToListAsync();

                if (fromWarehouse.Count() == 0)
                    throw new Exception("Product barcode is not available in the from warehouse.");

                var toWarehouse = await this._context.WarehouseProducts.Include(c => c.Product).Include(c => c.UnitOfMeasure).Where(c => c.SerialNumber == barcode && c.WarehouseId == toWarehouseId).ToListAsync();

                if (toWarehouse.Count > 0)
                {
                    var result = from f in fromWarehouse
                                 join t in toWarehouse on new { A = f.ProductId, B = f.SerialNumber, C = f.BatchNumber, D = f.UnitCost } equals new { A = t.ProductId, B = t.SerialNumber, C = t.BatchNumber, D = t.UnitCost } into t_join
                                 from t in t_join.DefaultIfEmpty()
                                 select new Domain.Entities.Inventory.HOReturnStockTransferLine
                                 {
                                     GeneratedId = f.WarehouseProductId,
                                     ProductCode = f.Product.ProductCode,
                                     ProductName = f.Product.ProductDescription,
                                     FromOnHandQuantity = f.OnHandQuantity,
                                     ToOnHandQuantity = t != null ? t.OnHandQuantity : 0,
                                     FromAllocatedQuantity = f.AllocatedQuantity,
                                     ToAllocatedQuantity = t != null ? t.AllocatedQuantity : 0,
                                     TransferCost = 0,
                                     UnitCost = f.UnitCost,
                                     Quantity = (int)f.OnHandQuantity,
                                     SerialNumber = f.SerialNumber,
                                     BatchNumber = f.BatchNumber,
                                     UnitOfMeasureName = f.UnitOfMeasure.UnitOfMeasure1,
                                     ProductId = f.ProductId,
                                     BaseUnitOfMeasureId = f.UnitOfMeasureId,
                                     DocUnitOfMeasureId = f.UnitOfMeasureId,
                                     FromOnHandQuantityBaseUOM = f.OnHandQuantity,
                                     ToOnHandQuantityBaseUOM = t != null ? t.OnHandQuantity : 0

                                 };
                    return result.Distinct().ToList();
                }
                else
                {
                    var result = from f in fromWarehouse
                                 select new Domain.Entities.Inventory.HOReturnStockTransferLine
                                 {
                                     GeneratedId = f.WarehouseProductId,
                                     ProductCode = f.Product.ProductCode,
                                     ProductName = f.Product.ProductDescription,
                                     FromOnHandQuantity = f.OnHandQuantity,
                                     ToOnHandQuantity = 0,
                                     FromAllocatedQuantity = f.AllocatedQuantity,
                                     ToAllocatedQuantity = 0,
                                     TransferCost = 0,
                                     UnitCost = f.UnitCost,
                                     Quantity = (int)f.OnHandQuantity,
                                     SerialNumber = f.SerialNumber,
                                     BatchNumber = f.BatchNumber,
                                     UnitOfMeasureName = f.UnitOfMeasure.UnitOfMeasure1,
                                     ProductId = f.ProductId,
                                     BaseUnitOfMeasureId = f.Product.DefaultUnitOfMeasureId,
                                     DocUnitOfMeasureId = f.UnitOfMeasureId,
                                     FromOnHandQuantityBaseUOM = f.OnHandQuantity

                                 };
                    return result.ToList();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode)
        {
            try
            {
                var fromWarehouse = await this._context.WarehouseProducts.Include(c => c.Product).Include(c => c.UnitOfMeasure).Where(c => c.PalletCode == palletCode && c.WarehouseId == fromWarehouseId && c.OnHandQuantity > 0).ToListAsync();

                if (fromWarehouse.Count() == 0)
                    throw new Exception("Products related to the entered pallet are not available in the from warehouse.");

                var toWarehouse = await this._context.WarehouseProducts.Include(c => c.Product).Include(c => c.UnitOfMeasure).Where(c => c.PalletCode == palletCode && c.WarehouseId == toWarehouseId).ToListAsync();

                if (toWarehouse.Count > 0)
                {
                    var result = from f in fromWarehouse
                                 join t in toWarehouse on new { A = f.ProductId, B = f.SerialNumber, C = f.BatchNumber, D = f.UnitCost } equals new { A = t.ProductId, B = t.SerialNumber, C = t.BatchNumber, D = t.UnitCost } into t_join
                                 from t in t_join.DefaultIfEmpty()
                                 select new Domain.Entities.Inventory.HOReturnStockTransferLine
                                 {
                                     GeneratedId = f.WarehouseProductId,
                                     ProductCode = f.Product.ProductCode,
                                     ProductName = f.Product.ProductDescription,
                                     FromOnHandQuantity = f.OnHandQuantity,
                                     ToOnHandQuantity = t != null ? t.OnHandQuantity : 0,
                                     FromAllocatedQuantity = f.AllocatedQuantity,
                                     ToAllocatedQuantity = t != null ? t.AllocatedQuantity : 0,
                                     TransferCost = 0,
                                     UnitCost = f.UnitCost,
                                     Quantity = (int)f.OnHandQuantity,
                                     SerialNumber = f.SerialNumber,
                                     BatchNumber = f.BatchNumber,
                                     UnitOfMeasureName = f.UnitOfMeasure.UnitOfMeasure1,
                                     ProductId = f.ProductId,
                                     BaseUnitOfMeasureId = f.UnitOfMeasureId,
                                     DocUnitOfMeasureId = f.UnitOfMeasureId,
                                     FromOnHandQuantityBaseUOM = f.OnHandQuantity,
                                     ToOnHandQuantityBaseUOM = t != null ? t.OnHandQuantity : 0

                                 };
                    return result.Distinct().ToList();
                }
                else
                {
                    var result = from f in fromWarehouse
                                 select new Domain.Entities.Inventory.HOReturnStockTransferLine
                                 {
                                     GeneratedId = f.WarehouseProductId,
                                     ProductCode = f.Product.ProductCode,
                                     ProductName = f.Product.ProductDescription,
                                     FromOnHandQuantity = f.OnHandQuantity,
                                     ToOnHandQuantity = 0,
                                     FromAllocatedQuantity = f.AllocatedQuantity,
                                     ToAllocatedQuantity = 0,
                                     TransferCost = 0,
                                     UnitCost = f.UnitCost,
                                     Quantity = (int)f.OnHandQuantity,
                                     SerialNumber = f.SerialNumber,
                                     BatchNumber = f.BatchNumber,
                                     UnitOfMeasureName = f.UnitOfMeasure.UnitOfMeasure1,
                                     ProductId = f.ProductId,
                                     BaseUnitOfMeasureId = f.Product.DefaultUnitOfMeasureId,
                                     DocUnitOfMeasureId = f.UnitOfMeasureId,
                                     FromOnHandQuantityBaseUOM = f.OnHandQuantity

                                 };
                    return result.ToList();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<Model.HoreturnStockTransfer> GetStockTransfer(int stockTransferId)
        {
            return await this._context.HoreturnStockTransfers.Include(st => st.HoreturnStockTransferLines)
                                                     .AsNoTracking()
                                                     .FirstOrDefaultAsync(c => c.HoreturnStockTransferId == stockTransferId);
        }

        public async Task<string> SaveAsync(Domain.Entities.Inventory.HOReturnStockTransfer stockTransfer)
        {
            Model.HoreturnStockTransfer newTransfer = new Model.HoreturnStockTransfer();
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                if (stockTransfer.HOReturnStockTransferId == default)
                {
                    newTransfer.DocNumber = await this._docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.HOReturnStockTransfer, stockTransfer.CompanyId.Value);
                    newTransfer.StatusEnum = (byte)Domain.Entities.Inventory.StockTransfer.Status.New;
                    newTransfer.CompanyId = stockTransfer.CompanyId;
                    newTransfer.CreatedUserId = stockTransfer.ModifiedUserId;
                    newTransfer.FromWarehouseId = stockTransfer.FromWarehouseId;
                    newTransfer.ToWarehouseId = stockTransfer.ToWarehouseId;
                    newTransfer.VehicleDetails = stockTransfer.VehicleDetails;
                    newTransfer.Remarks = stockTransfer.Remarks;
                    newTransfer.Aodnumber = stockTransfer.Aodnumber;
                    newTransfer.HoreturnStockTransferLines = null;
                    newTransfer.DepartmentId = stockTransfer.DepartmentId;
                    newTransfer.CreationDate = DateTime.Now;
                    newTransfer.DocDate = DateTime.Now;

                    await _context.HoreturnStockTransfers.AddAsync(newTransfer);
                }
                else
                {
                    newTransfer = _context.HoreturnStockTransfers.First(c => c.HoreturnStockTransferId == stockTransfer.HOReturnStockTransferId);

                    if (newTransfer.StatusEnum != (byte)Domain.Entities.Inventory.StockTransfer.Status.New)
                        throw new Exception("Document is not in open state.");

                    newTransfer.HoreturnStockTransferLines = null;
                    newTransfer.FromWarehouseId = stockTransfer.FromWarehouseId;
                    newTransfer.VehicleDetails = stockTransfer.VehicleDetails;
                    newTransfer.Remarks = stockTransfer.Remarks;
                    newTransfer.Aodnumber = stockTransfer.Aodnumber;
                    newTransfer.DepartmentId = stockTransfer.DepartmentId;
                    newTransfer.ModifiedUserId = stockTransfer.ModifiedUserId;
                }

                await _context.SaveChangesAsync();
            }

            catch (Exception ex)
            {
                throw ex;
            }
            transactionScope.Complete();
            return newTransfer.HoreturnStockTransferId + "|" + newTransfer.DocNumber;
        }

        public async Task SubmitStockTransfer(int stockTransferId, int modifiedUserId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                Model.HoreturnStockTransfer editTransfer = _context.HoreturnStockTransfers.Include(p => p.HoreturnStockTransferLines).First(c => c.HoreturnStockTransferId == stockTransferId);

                foreach (var line in editTransfer.HoreturnStockTransferLines)
                {
                    if (line.Quantity == 0)
                        throw new Exception("Cannot submit the stock transfer. Transfer quantity cannot be zero.");

                    if (line.DocUnitOfMeasureId == null)
                        throw new Exception("Cannot submit the stock transfer. Doc Unit Of Measure cannot be empty.");
                }

                editTransfer.StatusEnum = (byte)Domain.Entities.Inventory.HOReturnStockTransfer.Status.Submitted;
                editTransfer.SubmittedDate = DateTime.Now;
                editTransfer.ModifiedUserId = modifiedUserId;

                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(editTransfer.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ConsignmentStockTransfer
                        , Domain.Entities.Common.AuditLog.SUBMIT
                        , editTransfer.CompanyId.Value
                        , editTransfer.ModifiedUserId.Value);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();
        }

        public async Task RejectStockTransfer(int stockTransferId, int modifiedUserId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                Model.HoreturnStockTransfer editTransfer = _context.HoreturnStockTransfers.Include(p => p.HoreturnStockTransferLines).First(c => c.HoreturnStockTransferId == stockTransferId);

                //foreach (var line in editTransfer.ConsignmentStockTransferLines)
                //{
                //    if (line.Quantity == 0)
                //        throw new Exception("Cannot submit the stock transfer. Transfer quantity cannot be zero.");

                //    if (line.DocUnitOfMeasureId == null)
                //        throw new Exception("Cannot submit the stock transfer. Doc Unit Of Measure cannot be empty.");
                //}

                editTransfer.StatusEnum = (byte)Domain.Entities.Inventory.HOReturnStockTransfer.Status.Rejected;
                editTransfer.SubmittedDate = DateTime.Now;
                editTransfer.ModifiedUserId = modifiedUserId;

                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(editTransfer.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ConsignmentStockTransfer
                        , Domain.Entities.Common.AuditLog.REJECTED
                        , editTransfer.CompanyId.Value
                        , editTransfer.ModifiedUserId.Value);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();
        }

        public async Task SaveFromWarehouseToMachineAsync(List<Domain.Entities.Inventory.MachineStockTransfer> stockTransfers)
        {
            decimal totalCost = 0;
            int companyId = default;
            int baseCurrencyId = 79; // LKR
            var generalLedgerLines = new List<GeneralLedgerLine>();

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach (var stockTransfer in stockTransfers)
            {
                var srcWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.WarehouseId == stockTransfer.SrcWarehouseId);
                companyId = srcWarehouse.CompanyId.Value;

                var dstMachine = await _context.Machines.FindAsync(stockTransfer.DstMachineId);
                var dstMachineWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == dstMachine.CompanyId && p.WarehouseCode == dstMachine.MachineCode);

                if (dstMachineWarehouse == default)
                    throw new Exception("Machine warehouse not found - " + dstMachine.MachineCode);

                var product = await _context.Products.FindAsync(stockTransfer.ProductId);

                var stockLines = from wp in _context.WarehouseProducts
                                 where wp.WarehouseId == srcWarehouse.WarehouseId
                                     && wp.ProductId == stockTransfer.ProductId
                                     && wp.OnHandQuantity > 0
                                 select wp;

                if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                    stockLines = stockLines.Where(p => p.BatchNumber == stockTransfer.Barcode);
                else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                    stockLines = stockLines.Where(p => p.SerialNumber == stockTransfer.Barcode);

                long reqQty = stockTransfer.Quantity.Value;
                foreach (var stockLine in stockLines)
                {
                    long transferQty = 0;
                    if (stockLine.OnHandQuantity > reqQty)
                    {
                        stockLine.OnHandQuantity -= reqQty;
                        transferQty = reqQty;
                        reqQty = 0;
                    }
                    else
                    {
                        transferQty = stockLine.OnHandQuantity.Value;
                        reqQty -= stockLine.OnHandQuantity.Value;
                        stockLine.OnHandQuantity = 0;

                        _context.Remove(stockLine);
                    }

                    if (stockLine.OnHandQuantity < 0)
                        throw new Exception("Stock cannot be minus");

                    var toWarehouseProduct = _context.WarehouseProducts.Where(p => p.WarehouseId == dstMachineWarehouse.WarehouseId
                                            && p.ProductId == stockLine.ProductId
                                            && p.UnitCost == stockLine.UnitCost
                                            && p.UnitOfMeasureId == stockLine.UnitOfMeasureId);

                    if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                        toWarehouseProduct = toWarehouseProduct.Where(p => p.BatchNumber == stockLine.BatchNumber);
                    else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                    {
                        toWarehouseProduct = toWarehouseProduct.Where(p => p.SerialNumber == stockLine.SerialNumber);
                        if (toWarehouseProduct.Count() > 0)
                            throw new Exception($"Serial number - {stockLine.SerialNumber} already exists in warehouse - {dstMachineWarehouse.WarehouseName}");
                    }

                    var toStockLine = await toWarehouseProduct.SingleOrDefaultAsync();
                    if (toStockLine == null)
                    {
                        toStockLine = new WarehouseProduct
                        {
                            CompanyId = dstMachine.CompanyId,
                            WarehouseId = dstMachineWarehouse.WarehouseId,
                            ProductId = stockLine.ProductId,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            AllocatedQuantity = 0,
                            OnHandQuantity = transferQty,
                            PhysicalQuantity = transferQty,
                            CreationDate = DateTime.Now
                        };

                        _context.WarehouseProducts.Add(toStockLine);
                    }
                    else
                    {
                        toStockLine.OnHandQuantity += transferQty;
                        toStockLine.PhysicalQuantity += transferQty;
                    }

                    totalCost += (toStockLine.UnitCost ?? 0) * transferQty;

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = dstMachine.CompanyId,
                        //RefDocId = productionOrder.ProductionOrderId,
                        //RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                        //RefDocNumber = productionOrder.DocNumber,
                        SrcWarehouseId = stockLine.WarehouseId,
                        DstWarehouseId = dstMachineWarehouse.WarehouseId,
                        ProductId = stockLine.ProductId,
                        LotNumber = stockLine.LotNumber,
                        BatchNumber = stockLine.BatchNumber,
                        SerialNumber = stockLine.SerialNumber,
                        UnitCost = stockLine.UnitCost,
                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                        Quantity = transferQty
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion

                    var touchScreenHistory = new TouchScreenHistory
                    {
                        CompanyId = dstMachine.CompanyId,
                        TypeEnum = (byte)Domain.Entities.Manufacturing.TouchScreenHistory.TypeEnum.CompoundIssuingTouchScreen,
                        WarehouseId = dstMachineWarehouse.WarehouseId,
                        Date = DateTime.Now,
                        ProductId = stockLine.ProductId,
                        MachineId = dstMachine.MachineId,
                        BatchNumber = stockLine.BatchNumber,
                        SerialNumber = stockLine.SerialNumber,
                        PalletCode = stockLine.PalletCode,
                        Grade = stockLine.Grade,
                        Quantity = transferQty
                    };

                    _context.TouchScreenHistories.Add(touchScreenHistory);

                    if (reqQty == 0)
                        break;
                }

                if (reqQty > 0)
                {
                    throw new Exception("Not enough stock for " + product.ProductDescription);
                }

            }

            

            var stockIssue = new WarehouseStockIssue
            {
                CompanyId = companyId,
                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodIssue, companyId),
                CreationDate = DateTime.Now
            };

            _context.WarehouseStockIssues.Add(stockIssue);

            generalLedgerLines.ForEach(li =>
            {
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.BalanceAmount = li.OriginalAmount;
                li.LinkTxnDocType = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodIssue;
                li.LinkTxnId = stockIssue.WarehouseStockIssueId;
                li.LinkTxnDocNumber = stockIssue.DocNumber;
                li.CurrencyId = baseCurrencyId;
                li.ExchangeRate = 1;
                li.Date = DateTime.Now;
                li.CreationDate = DateTime.Now;
                li.CompanyId = companyId;
            });

            await _context.SaveChangesAsync();


            transactionScope.Complete();
        }

        public async Task SaveMachineStockTransferAsync(List<Domain.Entities.Inventory.MachineStockTransfer> stockTransfers)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach (var stockTransfer in stockTransfers)
            {
                var productionOrder = await _context.ProductionOrders.FindAsync(stockTransfer.ProductionOrderId);

                var srcMachine = await _context.Machines.FindAsync(stockTransfer.SrcMachineId);
                var srcMachineWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == srcMachine.CompanyId && p.WarehouseCode == srcMachine.MachineCode);

                var dstMachine = await _context.Machines.FindAsync(stockTransfer.DstMachineId);
                var dstMachineWarehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.CompanyId == dstMachine.CompanyId && p.WarehouseCode == dstMachine.MachineCode);

                if (srcMachineWarehouse == default)
                    throw new Exception("Machine warehouse not found - " + srcMachine.MachineCode);
                if (dstMachineWarehouse == default)
                    throw new Exception("Machine warehouse not found - " + dstMachine.MachineCode);

                var product = await _context.Products.FindAsync(stockTransfer.ProductId);

                var stockLines = from wp in _context.WarehouseProducts
                                 where wp.WarehouseId == srcMachineWarehouse.WarehouseId
                                     && wp.ProductId == stockTransfer.ProductId
                                     && wp.OnHandQuantity > 0
                                 select wp;


                long reqQty = stockTransfer.Quantity.Value;
                foreach (var stockLine in stockLines)
                {
                    long transferQty = 0;
                    if (stockLine.OnHandQuantity > reqQty)
                    {
                        stockLine.OnHandQuantity -= reqQty;
                        transferQty = reqQty;
                        reqQty = 0;
                    }
                    else
                    {
                        transferQty = stockLine.OnHandQuantity.Value;
                        reqQty -= stockLine.OnHandQuantity.Value;
                        stockLine.OnHandQuantity = 0;

                        _context.Remove(stockLine);
                    }

                    if (stockLine.OnHandQuantity < 0)
                        throw new Exception("Stock cannot be minus");

                    var toWarehouseProduct = _context.WarehouseProducts.Where(p => p.WarehouseId == dstMachineWarehouse.WarehouseId
                                            && p.ProductId == stockLine.ProductId
                                            && p.UnitCost == stockLine.UnitCost
                                            && p.UnitOfMeasureId == stockLine.UnitOfMeasureId);

                    if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                        toWarehouseProduct = toWarehouseProduct.Where(p => p.BatchNumber == stockLine.BatchNumber);
                    else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                    {
                        toWarehouseProduct = toWarehouseProduct.Where(p => p.SerialNumber == stockLine.SerialNumber);
                        if (toWarehouseProduct.Count() > 0)
                            throw new Exception($"Serial number - {stockLine.SerialNumber} already exists in warehouse - {dstMachineWarehouse.WarehouseName}");
                    }

                    var toStockLine = await toWarehouseProduct.SingleOrDefaultAsync();
                    if (toStockLine == null)
                    {
                        toStockLine = new WarehouseProduct
                        {
                            CompanyId = dstMachine.CompanyId,
                            WarehouseId = dstMachineWarehouse.WarehouseId,
                            ProductId = stockLine.ProductId,
                            BatchNumber = stockLine.BatchNumber,
                            SerialNumber = stockLine.SerialNumber,
                            UnitCost = stockLine.UnitCost,
                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                            AllocatedQuantity = 0,
                            OnHandQuantity = transferQty,
                            PhysicalQuantity = transferQty,
                            CreationDate = DateTime.Now
                        };

                        _context.WarehouseProducts.Add(toStockLine);
                    }
                    else
                    {
                        toStockLine.OnHandQuantity += transferQty;
                        toStockLine.PhysicalQuantity += transferQty;
                    }

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = productionOrder.CompanyId,
                        RefDocId = productionOrder.ProductionOrderId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder,
                        RefDocNumber = productionOrder.DocNumber,
                        SrcWarehouseId = stockLine.WarehouseId,
                        DstWarehouseId = dstMachineWarehouse.WarehouseId,
                        ProductId = stockLine.ProductId,
                        LotNumber = stockLine.LotNumber,
                        BatchNumber = stockLine.BatchNumber,
                        SerialNumber = stockLine.SerialNumber,
                        UnitCost = stockLine.UnitCost,
                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                        Quantity = transferQty
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion

                    if (reqQty == 0)
                        break;
                }

                if (reqQty > 0)
                {
                    throw new Exception("Not enough stock for " + product.ProductDescription);
                }

            }

            await _context.SaveChangesAsync();
            transactionScope.Complete();
        }


        public async Task<IEnumerable<HoreturnStockTransferLine>> GetLastSubmittedStockTransferLinesAsync(int warehouseId, int companyId)
        {
            List<HoreturnStockTransferLine> stockTransferLines = new List<HoreturnStockTransferLine>();
            IList<HoreturnStockTransfer> stockTransfer = new List<HoreturnStockTransfer>();

            var stockCountSheet = await _context.StockCountSheets.Where(s => s.SubmittedDate != null && s.WarehouseId == warehouseId && s.CompanyId == companyId).OrderByDescending(s => s.SubmittedDate).FirstOrDefaultAsync();

            if (stockCountSheet != null && stockCountSheet.SubmittedDate != null)
            {
                stockTransfer = await _context.HoreturnStockTransfers.Where(s => s.ToWarehouseId == warehouseId && s.CompanyId == companyId && s.SubmittedDate.HasValue && s.SubmittedDate > stockCountSheet.SubmittedDate).OrderByDescending(s => s.CreationDate).ToListAsync();
            }
            else
            {
                stockTransfer = await _context.HoreturnStockTransfers.Where(s => s.ToWarehouseId == warehouseId && s.CompanyId == companyId && s.SubmittedDate.HasValue).OrderByDescending(s => s.CreationDate).ToListAsync();
            }

            foreach (var item in stockTransfer)
            {
                var lines = await _context.HoreturnStockTransferLines
                .Where(s => s.HoreturnStockTransferId == item.HoreturnStockTransferId)
                .ToListAsync();

                foreach (var line in lines)
                {
                    var currentLine = stockTransferLines.Where(s => s.ProductId == line.ProductId).FirstOrDefault();
                    if (currentLine == null)
                    {
                        stockTransferLines.Add(line);
                    }
                    else
                    {
                        currentLine.Quantity = currentLine.Quantity + line.Quantity;
                    }
                }

            }
            return stockTransferLines;
        }

        public async Task<IEnumerable<HoreturnStockTransferLine>> GetLastSubmittedStockTransferLinesFromWarehouseAsync(int warehouseId, int companyId)
        {
            List<HoreturnStockTransferLine> stockTransferLines = new List<HoreturnStockTransferLine>();
            IList<HoreturnStockTransfer> stockTransfer = new List<HoreturnStockTransfer>();

            var stockCountSheet = await _context.StockCountSheets.Where(s => s.SubmittedDate != null && s.WarehouseId == warehouseId && s.CompanyId == companyId).OrderByDescending(s => s.SubmittedDate).FirstOrDefaultAsync();

            if (stockCountSheet != null && stockCountSheet.SubmittedDate != null)
            {
                stockTransfer = await _context.HoreturnStockTransfers.Where(s => s.FromWarehouseId == warehouseId && s.CompanyId == companyId && s.SubmittedDate.HasValue && s.SubmittedDate > stockCountSheet.SubmittedDate).OrderByDescending(s => s.CreationDate).ToListAsync();
            }
            else
            {
                stockTransfer = await _context.HoreturnStockTransfers.Where(s => s.FromWarehouseId == warehouseId && s.CompanyId == companyId && s.SubmittedDate.HasValue).OrderByDescending(s => s.CreationDate).ToListAsync();
            }

            foreach (var item in stockTransfer)
            {
                var lines = await _context.HoreturnStockTransferLines
                .Where(s => s.HoreturnStockTransferId == item.HoreturnStockTransferId)
                .ToListAsync();

                foreach (var line in lines)
                {
                    var currentLine = stockTransferLines.Where(s => s.ProductId == line.ProductId).FirstOrDefault();
                    if (currentLine == null)
                    {
                        stockTransferLines.Add(line);
                    }
                    else
                    {
                        currentLine.Quantity = currentLine.Quantity + line.Quantity;
                    }
                }

            }
            return stockTransferLines;
        }

    }
}
