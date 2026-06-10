using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{ 
    public class SemiFinishedGoodsQCScanningsRepository : ISemiFinishedGoodsQCScanningsRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public SemiFinishedGoodsQCScanningsRepository(MarangoniERPContext context    
                                                      , IDocCodeConfigRepository docCodeConfigRepository
                                                      , ITxnLineHistoryRepository txnLineHistoryRepository
                                                      , IAuditLogRepository auditLogRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<SemiFinishedGoodsQcscanning> FindByIdAsync(int id)
        {
            return await _context.SemiFinishedGoodsQcscannings.FirstOrDefaultAsync(c => c.SemiFinishedGoodsQcscanningId == id);
        }

        public async Task<SemiFinishedGoodsQcscanning> FindByBarcodeAsync(int productId, string barcode)
        {
            return await _context.SemiFinishedGoodsQcscannings.Where(c => c.ProductId == productId && c.Barcode == barcode).OrderByDescending(p => p.CreationDate).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.SemiFinishedGoodsQCScanning>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate, int userId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.SemiFinishedGoodsQcscannings
                         join u in _context.Users on q.QcengineerUserId equals u.UserId
                         join w in _context.Warehouses on q.WarehouseId equals w.WarehouseId
                         join p in _context.Products on q.ProductId equals p.ProductId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                         select new Domain.Entities.Inventory.SemiFinishedGoodsQCScanning
                         {
                             SemiFinishedGoodsQcscanningId = q.SemiFinishedGoodsQcscanningId,
                             DocDate = q.DocDate,
                             DocNumber = q.DocNumber,
                             ProductName = p.ProductDescription,
                             ProductCode = p.ProductCode,
                             Barcode = q.Barcode,
                             ProducedDate = q.ProducedDate,
                             QcscanningExpiryDate = q.QcscanningExpiryDate,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Pass ? "Pass"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Fail ? "Fail"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Scrap ? "Scrap"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Rework ? "Rework"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Cancelled ? "Cancelled" : "-",
                             QcengineerName = u.DisplayName,
                             Weight = q.Weight,
                             Remarks = q.Remarks,
                             ReferenceNumber = q.ReferenceNumber,
                             ReworkAction = q.ReworkAction,
                             WarehouseName = w.WarehouseName,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.SemiFinishedGoodsQcscanningId).ToListAsync();
        }
        public async Task SaveAsync(SemiFinishedGoodsQcscanning semiFinishedGoodsQCScanning)
        {
            List<SemiFinishedGoodsQcscanningLine> scanningLines = new List<SemiFinishedGoodsQcscanningLine>();
            SemiFinishedGoodsQcscanningLine scanningLine = new SemiFinishedGoodsQcscanningLine();

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                if (semiFinishedGoodsQCScanning.SemiFinishedGoodsQcscanningId == default)
                {
                    WarehouseProduct warehouseProduct = await _context.WarehouseProducts.FirstOrDefaultAsync(p => p.ProductId == semiFinishedGoodsQCScanning.ProductId 
                                                                                                            && p.Warehouse.WarehouseCode == "SFGQC"
                                                                                                            && p.ExpiryDate == null && p.OnHandQuantity > 0 
                                                                                                            && p.BatchNumber == semiFinishedGoodsQCScanning.Barcode);

                    if (warehouseProduct == default)
                        throw new Exception("The product is not available in the warehouse.");

                    semiFinishedGoodsQCScanning.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning, semiFinishedGoodsQCScanning.CompanyId.Value);
                    semiFinishedGoodsQCScanning.StatusEnum = (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.New;
                    semiFinishedGoodsQCScanning.CreatedUserId = semiFinishedGoodsQCScanning.ModifiedUserId;
                    semiFinishedGoodsQCScanning.CreationDate = DateTime.Now;


                    var lines = semiFinishedGoodsQCScanning.SemiFinishedGoodsQcscanningLines.Where(p => p.Value > 0);  

                    foreach (var line in lines)
                    {
                        scanningLine = new SemiFinishedGoodsQcscanningLine();
                        scanningLine.ParameterId = line.ParameterId;
                        scanningLine.Value = line.Value;
                        scanningLine.StatusEnum = (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine.Status.New;
                        scanningLine.CreatedUserId = semiFinishedGoodsQCScanning.ModifiedUserId;
                        scanningLine.CreationDate = DateTime.Now;

                        scanningLines.Add(scanningLine);
                    }

                    semiFinishedGoodsQCScanning.SemiFinishedGoodsQcscanningLines = scanningLines;

                    await _context.SemiFinishedGoodsQcscannings.AddAsync(semiFinishedGoodsQCScanning);

                    await _auditLogRepository.SaveAsync(semiFinishedGoodsQCScanning.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning
                       , Domain.Entities.Common.AuditLog.CREATE
                       , semiFinishedGoodsQCScanning.CompanyId.Value
                       , semiFinishedGoodsQCScanning.ModifiedUserId.Value);
                }
                else
                {
                    var linesInDb = _context.SemiFinishedGoodsQcscanningLines.Where(p => p.SemiFinishedGoodsQcscanningId == semiFinishedGoodsQCScanning.SemiFinishedGoodsQcscanningId);
                    
                    var lines = semiFinishedGoodsQCScanning.SemiFinishedGoodsQcscanningLines.Where(p => p.Value > 0);
                    foreach (var line in lines)
                    {
                        scanningLine = new SemiFinishedGoodsQcscanningLine();
                        scanningLine.ParameterId = line.ParameterId;
                        scanningLine.Value = line.Value;
                        scanningLine.StatusEnum = (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine.Status.New;
                        scanningLine.CreatedUserId = semiFinishedGoodsQCScanning.ModifiedUserId;
                        scanningLine.CreationDate = DateTime.Now;

                        scanningLines.Add(scanningLine);
                    }
                    semiFinishedGoodsQCScanning.SemiFinishedGoodsQcscanningLines = scanningLines;

                    var removedLines = _context.SemiFinishedGoodsQcscanningLines.Where(p => p.SemiFinishedGoodsQcscanningId == semiFinishedGoodsQCScanning.SemiFinishedGoodsQcscanningId);
                    _context.SemiFinishedGoodsQcscanningLines.RemoveRange(removedLines);

                    _context.SemiFinishedGoodsQcscannings.Attach(semiFinishedGoodsQCScanning);

                    _context.Entry(semiFinishedGoodsQCScanning).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(semiFinishedGoodsQCScanning.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , semiFinishedGoodsQCScanning.CompanyId.Value
                       , semiFinishedGoodsQCScanning.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

        }    
        public async Task CancelAsync(int semiFinishedGoodsQcscanningId, int modifiedUserId)
        {
            var record = await _context.SemiFinishedGoodsQcscannings.FirstAsync(c => c.SemiFinishedGoodsQcscanningId == semiFinishedGoodsQcscanningId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning
                       , Domain.Entities.Common.AuditLog.CANCEL
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }
        public async Task ValidateAsync(int semiFinishedGoodsQcscanningId, int modifiedUserId)
        {
            var isPassed = false;
            var isFailed = false;  

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                var record = await _context.SemiFinishedGoodsQcscannings.Include(p => p.SemiFinishedGoodsQcscanningLines).FirstAsync(c => c.SemiFinishedGoodsQcscanningId == semiFinishedGoodsQcscanningId);
                record.ModifiedUserId = modifiedUserId;

                foreach (var line in record.SemiFinishedGoodsQcscanningLines)
                {
                    var parameterMapping = await _context.QcparameterMappings.FirstOrDefaultAsync(p => p.ProductId == record.ProductId && p.ParameterId == line.ParameterId && p.ExpiryDate == null);

                    if (parameterMapping != default)
                    {
                        if (line.Value <= parameterMapping.Max && line.Value >= parameterMapping.Min)
                        {
                            isPassed = true;
                            line.StatusEnum = (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine.Status.Pass;
                            line.ModifiedUserId = modifiedUserId;
                        }
                        else
                        {
                            isFailed = true;
                            line.StatusEnum = (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine.Status.Fail;
                            line.ModifiedUserId = modifiedUserId;
                        }
                    }
                }

                if (isPassed && !isFailed)
                {
                    decimal originalAmount = 0;
                    record.StatusEnum = (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Pass;
                    
                    #region Stock Update ------------
                    var qcWarehouseProduct = (from wp in _context.WarehouseProducts
                                              where wp.ProductId == record.ProductId
                                              && wp.BatchNumber == record.Barcode
                                              && wp.Warehouse.WarehouseCode == "SFGQC"
                                              && wp.ExpiryDate == null
                                              select wp).SingleOrDefault();


                    var warehouseProduct = (from wp in _context.WarehouseProducts
                                            where wp.WarehouseId == record.WarehouseId
                                             && wp.ProductId == record.ProductId
                                             && wp.BatchNumber == record.Barcode
                                             && wp.ExpiryDate == null
                                            select wp).SingleOrDefault();


                    if (qcWarehouseProduct != null)
                    {
                        if (warehouseProduct != null)
                        {
                            warehouseProduct.OnHandQuantity += qcWarehouseProduct.OnHandQuantity;
                            warehouseProduct.PhysicalQuantity += qcWarehouseProduct.PhysicalQuantity;
                            warehouseProduct.ModifiedUserId = modifiedUserId;

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new TxnLineHistory
                            {
                                CompanyId = warehouseProduct.CompanyId,
                                RefDocId = record.SemiFinishedGoodsQcscanningId,
                                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning,
                                RefDocNumber = record.DocNumber,
                                SrcWarehouseId = qcWarehouseProduct.WarehouseId,
                                DstWarehouseId = warehouseProduct.WarehouseId,
                                ProductId = warehouseProduct.ProductId,
                                LotNumber = warehouseProduct.LotNumber,
                                BatchNumber = warehouseProduct.BatchNumber,
                                SerialNumber = warehouseProduct.SerialNumber,
                                UnitCost = warehouseProduct.UnitCost,
                                UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                                Quantity = qcWarehouseProduct.OnHandQuantity,
                                CreatedUserId = modifiedUserId
                            };

                            await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                            #endregion

                            originalAmount += (warehouseProduct.UnitCost ?? 0) * (qcWarehouseProduct.OnHandQuantity ?? 0);
                        }
                        else
                        {
                            var product = await _context.Products.SingleAsync(p => p.ProductId == record.ProductId);

                            warehouseProduct = new WarehouseProduct
                            {
                                CompanyId = record.CompanyId,
                                WarehouseId = record.WarehouseId.Value,
                                ProductId = record.ProductId.Value,
                                BatchNumber = record.Barcode,
                                UnitCost = qcWarehouseProduct.UnitCost,
                                UnitOfMeasureId = product.DefaultUnitOfMeasureId ?? 0,
                                AllocatedQuantity = 0,
                                OnHandQuantity = qcWarehouseProduct.OnHandQuantity,
                                PhysicalQuantity = qcWarehouseProduct.PhysicalQuantity,
                                ProductExpiryDate = qcWarehouseProduct.ProductExpiryDate,
                                CreationDate = DateTime.Now,
                                ModifiedUserId = modifiedUserId
                            };

                            #region Insert stock transaction to TxnLineHistory
                            var txnLineHistory = new TxnLineHistory
                            {
                                CompanyId = warehouseProduct.CompanyId,
                                RefDocId = record.SemiFinishedGoodsQcscanningId,
                                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning,
                                RefDocNumber = record.DocNumber,
                                SrcWarehouseId = qcWarehouseProduct.WarehouseId,
                                DstWarehouseId = warehouseProduct.WarehouseId,
                                ProductId = warehouseProduct.ProductId,
                                LotNumber = warehouseProduct.LotNumber,
                                BatchNumber = warehouseProduct.BatchNumber,
                                SerialNumber = warehouseProduct.SerialNumber,
                                UnitCost = warehouseProduct.UnitCost,
                                UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                                Quantity = qcWarehouseProduct.OnHandQuantity,
                                CreatedUserId = modifiedUserId
                            };

                            await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                            #endregion

                            originalAmount += (warehouseProduct.UnitCost ?? 0) * (qcWarehouseProduct.OnHandQuantity ?? 0);

                            _context.WarehouseProducts.Add(warehouseProduct);
                        }
                        qcWarehouseProduct.OnHandQuantity = 0;
                        qcWarehouseProduct.PhysicalQuantity = 0;
                        qcWarehouseProduct.ModifiedUserId = modifiedUserId;

                    }
                    await _context.SaveChangesAsync();
                    #endregion

                    await SaveGeneralLedgerLinesAsync(record, record.StatusEnum.Value, originalAmount);
                }
                else
                    record.StatusEnum = (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Fail;

                record.SubmittedDate = DateTime.Now;
                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(record.DocNumber
                           , Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning
                           , Domain.Entities.Common.AuditLog.SUBMIT
                           , record.CompanyId.Value
                           , record.ModifiedUserId.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();
        }

        public async Task SubmitAsync(int semiFinishedGoodsQcscanningId, int modifiedUserId, byte statusEnum, string reworkAction)  
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                var record = await _context.SemiFinishedGoodsQcscannings.Include(p => p.SemiFinishedGoodsQcscanningLines).FirstAsync(c => c.SemiFinishedGoodsQcscanningId == semiFinishedGoodsQcscanningId);
                record.ModifiedUserId = modifiedUserId;

                if (!(await _context.WarehouseProducts.AnyAsync(wp => wp.ProductId == record.ProductId && wp.BatchNumber == record.Barcode)))
                    throw new Exception("Item doesn't exists.");

                if (statusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Rework)
                {
                    decimal originalAmount = 0;
                    record.ReworkAction = reworkAction;

                    foreach (var line in record.SemiFinishedGoodsQcscanningLines)
                    {
                        #region Stock Update ------------
                        var qcWarehouseProduct = (from wp in _context.WarehouseProducts
                                                  where wp.ProductId == record.ProductId
                                                  && wp.BatchNumber == record.Barcode
                                                  && wp.Warehouse.WarehouseCode == "SFGQC"
                                                  && wp.ExpiryDate == null
                                                  select wp).SingleOrDefault();


                        var warehouseProduct = (from wp in _context.WarehouseProducts
                                                where wp.ProductId == record.ProductId
                                                 && wp.BatchNumber == record.Barcode
                                                 && wp.Warehouse.WarehouseCode == "SFGRW"
                                                 && wp.ExpiryDate == null
                                                select wp).SingleOrDefault();

                        if (qcWarehouseProduct != null)
                        {
                            if (warehouseProduct != null)
                            {
                                warehouseProduct.OnHandQuantity += qcWarehouseProduct.OnHandQuantity;
                                warehouseProduct.PhysicalQuantity += qcWarehouseProduct.PhysicalQuantity;
                                warehouseProduct.ModifiedUserId = modifiedUserId;

                                originalAmount += (warehouseProduct.UnitCost ?? 0) * (qcWarehouseProduct.OnHandQuantity ?? 0);

                                #region Insert stock transaction to TxnLineHistory
                                var txnLineHistory = new TxnLineHistory
                                {
                                    CompanyId = warehouseProduct.CompanyId,
                                    RefDocId = record.SemiFinishedGoodsQcscanningId,
                                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning,
                                    RefDocNumber = record.DocNumber,
                                    SrcWarehouseId = qcWarehouseProduct.WarehouseId,
                                    DstWarehouseId = warehouseProduct.WarehouseId,
                                    ProductId = warehouseProduct.ProductId,
                                    LotNumber = warehouseProduct.LotNumber,
                                    BatchNumber = warehouseProduct.BatchNumber,
                                    SerialNumber = warehouseProduct.SerialNumber,
                                    UnitCost = warehouseProduct.UnitCost,
                                    UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                                    Quantity = qcWarehouseProduct.OnHandQuantity,
                                    CreatedUserId = modifiedUserId,
                                    CreationDate = DateTime.Now
                                };

                                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                                #endregion
                            }
                            else
                            {
                                var warehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.WarehouseCode == "SFGRW" && p.CompanyId == record.CompanyId && p.ExpiryDate == null);
                                var product = await _context.Products.SingleAsync(p => p.ProductId == record.ProductId);

                                warehouseProduct = new WarehouseProduct
                                {
                                    CompanyId = record.CompanyId,
                                    WarehouseId = warehouse.WarehouseId,
                                    ProductId = record.ProductId.Value,
                                    BatchNumber = record.Barcode,
                                    UnitCost = qcWarehouseProduct.UnitCost,
                                    UnitOfMeasureId = product.DefaultUnitOfMeasureId ?? 0,
                                    AllocatedQuantity = 0,
                                    OnHandQuantity = qcWarehouseProduct.OnHandQuantity,
                                    PhysicalQuantity = qcWarehouseProduct.PhysicalQuantity,
                                    ProductExpiryDate = qcWarehouseProduct.ProductExpiryDate,
                                    CreationDate = DateTime.Now,
                                    ModifiedUserId = modifiedUserId
                                };

                                originalAmount += (warehouseProduct.UnitCost ?? 0) * (qcWarehouseProduct.OnHandQuantity ?? 0);

                                _context.WarehouseProducts.Add(warehouseProduct);

                                #region Insert stock transaction to TxnLineHistory
                                var txnLineHistory = new TxnLineHistory
                                {
                                    CompanyId = warehouseProduct.CompanyId,
                                    RefDocId = record.SemiFinishedGoodsQcscanningId,
                                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning,
                                    RefDocNumber = record.DocNumber,
                                    SrcWarehouseId = qcWarehouseProduct.WarehouseId,
                                    DstWarehouseId = warehouseProduct.WarehouseId,
                                    ProductId = warehouseProduct.ProductId,
                                    LotNumber = warehouseProduct.LotNumber,
                                    BatchNumber = warehouseProduct.BatchNumber,
                                    SerialNumber = warehouseProduct.SerialNumber,
                                    UnitCost = warehouseProduct.UnitCost,
                                    UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                                    Quantity = qcWarehouseProduct.OnHandQuantity,
                                    CreatedUserId = modifiedUserId,
                                    CreationDate = DateTime.Now
                                };

                                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                                #endregion
                            }
                            qcWarehouseProduct.OnHandQuantity = 0;
                            qcWarehouseProduct.PhysicalQuantity = 0;
                            qcWarehouseProduct.ModifiedUserId = modifiedUserId;

                        }
                        await _context.SaveChangesAsync();
                        #endregion
                    }

                    await SaveGeneralLedgerLinesAsync(record, statusEnum, originalAmount);
                }
                else if (statusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanning.Status.Scrap)
                {
                    decimal originalAmount = 0;

                    foreach (var line in record.SemiFinishedGoodsQcscanningLines)
                    {
                        #region Stock Update ------------
                        var qcWarehouseProduct = (from wp in _context.WarehouseProducts
                                                  where wp.ProductId == record.ProductId
                                                  && wp.BatchNumber == record.Barcode
                                                  && wp.Warehouse.WarehouseCode == "SFGQC"
                                                  && wp.ExpiryDate == null
                                                  select wp).SingleOrDefault();


                        var warehouseProduct = (from wp in _context.WarehouseProducts
                                                where wp.ProductId == record.ProductId
                                                 && wp.BatchNumber == record.Barcode
                                                 && wp.Warehouse.WarehouseCode == "SFGSP"
                                                 && wp.ExpiryDate == null
                                                select wp).SingleOrDefault();



                        if (qcWarehouseProduct != null)
                        {
                            if (warehouseProduct != null)
                            {
                                warehouseProduct.OnHandQuantity += qcWarehouseProduct.OnHandQuantity;
                                warehouseProduct.PhysicalQuantity += qcWarehouseProduct.PhysicalQuantity;
                                warehouseProduct.ModifiedUserId = modifiedUserId;

                                originalAmount += (warehouseProduct.UnitCost ?? 0) * (qcWarehouseProduct.OnHandQuantity ?? 0);

                                #region Insert stock transaction to TxnLineHistory
                                var txnLineHistory = new TxnLineHistory
                                {
                                    CompanyId = warehouseProduct.CompanyId,
                                    RefDocId = record.SemiFinishedGoodsQcscanningId,
                                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning,
                                    RefDocNumber = record.DocNumber,
                                    SrcWarehouseId = qcWarehouseProduct.WarehouseId,
                                    DstWarehouseId = warehouseProduct.WarehouseId,
                                    ProductId = warehouseProduct.ProductId,
                                    LotNumber = warehouseProduct.LotNumber,
                                    BatchNumber = warehouseProduct.BatchNumber,
                                    SerialNumber = warehouseProduct.SerialNumber,
                                    UnitCost = warehouseProduct.UnitCost,
                                    UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                                    Quantity = qcWarehouseProduct.OnHandQuantity,
                                    CreatedUserId = modifiedUserId,
                                    CreationDate = DateTime.Now
                                };

                                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                                #endregion
                            }
                            else
                            {
                                var warehouse = await _context.Warehouses.SingleOrDefaultAsync(p => p.WarehouseCode == "SFGSP" && p.CompanyId == record.CompanyId && p.ExpiryDate == null);
                                var product = await _context.Products.SingleAsync(p => p.ProductId == record.ProductId);

                                warehouseProduct = new WarehouseProduct
                                {
                                    CompanyId = record.CompanyId,
                                    WarehouseId = warehouse.WarehouseId,
                                    ProductId = record.ProductId.Value,
                                    BatchNumber = record.Barcode,
                                    UnitCost = qcWarehouseProduct.UnitCost,
                                    UnitOfMeasureId = product.DefaultUnitOfMeasureId ?? 0,
                                    AllocatedQuantity = 0,
                                    OnHandQuantity = qcWarehouseProduct.OnHandQuantity,
                                    PhysicalQuantity = qcWarehouseProduct.PhysicalQuantity,
                                    ProductExpiryDate = qcWarehouseProduct.ProductExpiryDate,
                                    CreationDate = DateTime.Now,
                                    ModifiedUserId = modifiedUserId
                                };

                                originalAmount += (warehouseProduct.UnitCost ?? 0) * (qcWarehouseProduct.OnHandQuantity ?? 0);

                                _context.WarehouseProducts.Add(warehouseProduct);

                                #region Insert stock transaction to TxnLineHistory
                                var txnLineHistory = new TxnLineHistory
                                {
                                    CompanyId = warehouseProduct.CompanyId,
                                    RefDocId = record.SemiFinishedGoodsQcscanningId,
                                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning,
                                    RefDocNumber = record.DocNumber,
                                    SrcWarehouseId = qcWarehouseProduct.WarehouseId,
                                    DstWarehouseId = warehouseProduct.WarehouseId,
                                    ProductId = warehouseProduct.ProductId,
                                    LotNumber = warehouseProduct.LotNumber,
                                    BatchNumber = warehouseProduct.BatchNumber,
                                    SerialNumber = warehouseProduct.SerialNumber,
                                    UnitCost = warehouseProduct.UnitCost,
                                    UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                                    Quantity = qcWarehouseProduct.OnHandQuantity,
                                    CreatedUserId = modifiedUserId,
                                    CreationDate = DateTime.Now
                                };

                                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                                #endregion
                            }

                            qcWarehouseProduct.OnHandQuantity = 0;
                            qcWarehouseProduct.PhysicalQuantity = 0;
                            qcWarehouseProduct.ModifiedUserId = modifiedUserId;
                        }

                        await _context.SaveChangesAsync();
                        #endregion

                        await SaveGeneralLedgerLinesAsync(record, statusEnum, originalAmount);
                    }
                }

                record.StatusEnum = statusEnum;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();
        }

        private async Task SaveGeneralLedgerLinesAsync(SemiFinishedGoodsQcscanning semiFinishedGoodsQcscanning, byte statusEnum, decimal originalAmount)
        {
            int baseCurrencyId = 79; // LKR
            var generalLedgerLines = new List<GeneralLedgerLine>();
            // Production Quality Control




            generalLedgerLines.ForEach(li =>
            {
                li.CurrencyId = baseCurrencyId;
                li.ExchangeRate = 1;
                li.CompanyId = semiFinishedGoodsQcscanning.CompanyId;
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.BalanceAmount = li.BalanceAmount;
                li.Date = semiFinishedGoodsQcscanning.DocDate;
                li.CreationDate = DateTime.Now;
                li.LinkTxnId = semiFinishedGoodsQcscanning.SemiFinishedGoodsQcscanningId;
                li.LinkTxnDocType = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsQCScanning;
                li.LinkTxnDocNumber = semiFinishedGoodsQcscanning.DocNumber;
                li.ModifiedUserId = semiFinishedGoodsQcscanning.ModifiedUserId;
                li.Notes = semiFinishedGoodsQcscanning.Barcode;
            });
        }
    }
}
