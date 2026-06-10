using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Sales
{
    public class StockCountSheetsRepository : IStockCountSheetsRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public StockCountSheetsRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IAuditLogRepository auditLogRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<StockCountSheet> FindByIdAsync(int id)
        {
            return await _context.StockCountSheets.Include(ol => ol.StockCountSheetLines).ThenInclude(ol => ol.DocUnitOfMeasure).Where(s => s.StockCountSheetId == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<StockCountSheet>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var list = await _context.StockCountSheets
                                .Include(ol => ol.Customer)
                                .Include(ol => ol.Warehouse)
                                .Include(ol => ol.PriceList)
                                .Include(ol => ol.Department)
                                .Where(ol => ol.DocDate >= startDate && ol.DocDate <= endDate)
                                .ToListAsync();


            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.StockCountSheet
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return list;
        }

        public async Task SaveAsync(StockCountSheet stockCountSheet)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (stockCountSheet.StockCountSheetId == default)
            {
                stockCountSheet.StockCountSheetCode = await this._docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.StockCountSheet, stockCountSheet.CompanyId);
                if (stockCountSheet.CreatedUserId == null)
                {
                    stockCountSheet.CreatedUserId = stockCountSheet.ModifiedUserId;
                }
                foreach (var line in stockCountSheet.StockCountSheetLines)
                {
                    line.CreatedUserId = stockCountSheet.CreatedUserId;
                    line.ModifiedUserId = stockCountSheet.CreatedUserId;
                }

                await _context.StockCountSheets.AddAsync(stockCountSheet);
            }
            else
            {
                foreach (var line in stockCountSheet.StockCountSheetLines)
                {
                    line.ModifiedUserId = stockCountSheet.ModifiedUserId;
                    if (line.StockCountSheetId == null || line.StockCountSheetId == 0)
                    {
                        line.StockCountSheetId = stockCountSheet.StockCountSheetId;
                    }
                    if (line.StockCountSheetLineId != 0)
                    {
                        _context.StockCountSheetLines.Attach(line);
                        _context.Entry(line).State = EntityState.Modified;
                    }
                    else
                    {
                        line.CreatedUserId = stockCountSheet.ModifiedUserId;
                        line.ModifiedUserId = stockCountSheet.ModifiedUserId;

                        _context.StockCountSheetLines.Add(line);
                        _context.Entry(line).State = EntityState.Added;
                    }
                }

                _context.StockCountSheets.Attach(stockCountSheet);
                _context.Entry(stockCountSheet).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(stockCountSheet.StockCountSheetCode
                , Domain.Entities.Administration.Module.DocumentType.StockCountSheet
                , Domain.Entities.Common.AuditLog.UPDATE
                , (int)stockCountSheet.CompanyId
                , stockCountSheet.ModifiedUserId.Value);
            transactionScope.Complete();

        }

        public async Task SubmitAsync(int stockCountSheetId, int modifiedUserId)
        {
            var record = await _context.StockCountSheets.FirstAsync(c => c.StockCountSheetId == stockCountSheetId);

            record.StatusEnum = (short)Domain.Entities.Inventory.StockCountSheet.Status.Submitted;
            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            List<WarehouseProduct> warehousesProd = new List<WarehouseProduct>();

            var removedLines = _context.WarehouseProducts.Where(w => w.WarehouseId == record.WarehouseId);
            foreach (var removedLine in removedLines)
            {
                #region Insert stock transaction to TxnLineHistory
                var txnLineHistory = new TxnLineHistory
                {
                    CompanyId = removedLine.CompanyId,
                    RefDocId = record.StockCountSheetId,
                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.StockCountSheet,
                    RefDocNumber = record.StockCountSheetCode,
                    SrcWarehouseId = removedLine.WarehouseId,
                    ProductId = removedLine.ProductId,
                    LotNumber = removedLine.LotNumber,
                    BatchNumber = removedLine.BatchNumber,
                    SerialNumber = removedLine.SerialNumber,
                    UnitCost = removedLine.UnitCost,
                    UnitOfMeasureId = removedLine.UnitOfMeasureId,
                    Quantity = -removedLine.OnHandQuantity,
                    CreatedUserId = modifiedUserId,
                    CreationDate = DateTime.Now
                };

                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                #endregion

                warehousesProd.Add(removedLine);

            }
            _context.WarehouseProducts.RemoveRange(removedLines);

            List<WarehouseProduct> warehouseProducts = new List<WarehouseProduct>();
            var lines = await _context.StockCountSheetLines.Where(s => s.StockCountSheetId == stockCountSheetId).ToListAsync();

            foreach (var line in lines)
            {
                var product = await _context.Products.Where(p => p.ProductId == line.ProductId).FirstOrDefaultAsync();
                var productUOM = await _context.ProductUnitOfMeasures.Where(p => p.ProductId == line.ProductId && p.UnitOfMeasureId == line.DocUnitOfMeasureId).FirstOrDefaultAsync();
                //var qty = line.RemainingQuantity * productUOM.Conversion;
                var qty = line.SoldQuantity * productUOM.Conversion;

                var prevProductLines = warehousesProd.Where(p => p.ProductId == line.ProductId).OrderByDescending(p => p.CreationDate);
                foreach (var item in prevProductLines)
                {
                    long? lineQty = 0;
                    if(qty > 0)
                    {
                        //if (qty >= item.OnHandQuantity)
                        //{
                        //    lineQty = item.OnHandQuantity;
                        //    qty = (int)(qty - item.OnHandQuantity);
                        //}
                        //else
                        //{
                        //    lineQty = qty;
                        //    qty = 0;
                        //}

                        lineQty = item.OnHandQuantity - qty;

                        WarehouseProduct warehouseProduct = new WarehouseProduct();
                        warehouseProduct.WarehouseId = (int)record.WarehouseId;
                        warehouseProduct.CompanyId = record.CompanyId;
                        warehouseProduct.ProductId = (int)line.ProductId;
                        warehouseProduct.UnitCost = item.UnitCost;
                        warehouseProduct.AllocatedQuantity = 0;
                        warehouseProduct.OnHandQuantity = lineQty;
                        warehouseProduct.PhysicalQuantity = lineQty;
                        warehouseProduct.UnitOfMeasureId = (int)product.DefaultUnitOfMeasureId;
                        warehouseProduct.CreationDate = DateTime.Now;
                        warehouseProduct.ModifiedUserId = modifiedUserId;

                        warehouseProducts.Add(warehouseProduct);

                        #region Insert stock transaction to TxnLineHistory
                        var txnLineHistory = new TxnLineHistory
                        {
                            CompanyId = warehouseProduct.CompanyId,
                            RefDocId = record.StockCountSheetId,
                            RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.StockCountSheet,
                            RefDocNumber = record.StockCountSheetCode,
                            SrcWarehouseId = warehouseProduct.WarehouseId,
                            ProductId = warehouseProduct.ProductId,
                            LotNumber = warehouseProduct.LotNumber,
                            BatchNumber = warehouseProduct.BatchNumber,
                            SerialNumber = warehouseProduct.SerialNumber,
                            UnitCost = warehouseProduct.UnitCost,
                            UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                            Quantity = lineQty,
                            CreatedUserId = modifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    }
                    
                }
                #endregion
            }

            await _context.WarehouseProducts.AddRangeAsync(warehouseProducts);

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.StockCountSheetCode
                        , Domain.Entities.Administration.Module.DocumentType.StockCountSheet
                        , Domain.Entities.Common.AuditLog.SUBMIT
                        , (int)record.CompanyId
                        , modifiedUserId);
        }

        public async Task ReverseAsync(int stockCountSheetId, int modifiedUserId)
        {
            StockCountSheet stockCountSheet = await _context.StockCountSheets.FirstAsync(c => c.StockCountSheetId == stockCountSheetId);

            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            stockCountSheet.SubmittedDate = null;
            stockCountSheet.StatusEnum = (byte)Domain.Entities.Inventory.StockCountSheet.Status.Reversed;
            stockCountSheet.ModifiedUserId = modifiedUserId;

            var removedLines = _context.WarehouseProducts.Where(w => w.WarehouseId == stockCountSheet.WarehouseId);
            foreach (var removedLine in removedLines)
            {
                #region Insert stock transaction to TxnLineHistory
                var txnLineHistory = new TxnLineHistory
                {
                    CompanyId = removedLine.CompanyId,
                    RefDocId = stockCountSheet.StockCountSheetId,
                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.StockCountSheet,
                    RefDocNumber = stockCountSheet.StockCountSheetCode,
                    SrcWarehouseId = removedLine.WarehouseId,
                    ProductId = removedLine.ProductId,
                    LotNumber = removedLine.LotNumber,
                    BatchNumber = removedLine.BatchNumber,
                    SerialNumber = removedLine.SerialNumber,
                    UnitCost = removedLine.UnitCost,
                    UnitOfMeasureId = removedLine.UnitOfMeasureId,
                    Quantity = -removedLine.OnHandQuantity,
                    CreatedUserId = modifiedUserId,
                    CreationDate = DateTime.Now
                };

                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                #endregion

            }
            _context.WarehouseProducts.RemoveRange(removedLines);

            List<WarehouseProduct> warehouseProducts = new List<WarehouseProduct>();
            var lines = await _context.StockCountSheetLines.Where(s => s.StockCountSheetId == stockCountSheetId).ToListAsync();

            foreach (var line in lines)
            {
                var product = await _context.Products.Where(p => p.ProductId == line.ProductId).FirstOrDefaultAsync();
                var productUOM = await _context.ProductUnitOfMeasures.Where(p => p.ProductId == line.ProductId && p.UnitOfMeasureId == line.DocUnitOfMeasureId).FirstOrDefaultAsync();

                var qty = line.TotalStockQuantity * productUOM.Conversion;

                WarehouseProduct warehouseProduct = new WarehouseProduct();
                warehouseProduct.WarehouseId = (int)stockCountSheet.WarehouseId;
                warehouseProduct.CompanyId = stockCountSheet.CompanyId;
                warehouseProduct.ProductId = (int)line.ProductId;
                warehouseProduct.UnitCost = line.NetValue;
                warehouseProduct.AllocatedQuantity = 0;
                warehouseProduct.OnHandQuantity = qty;
                warehouseProduct.PhysicalQuantity = qty;
                warehouseProduct.UnitOfMeasureId = (int)product.DefaultUnitOfMeasureId;
                warehouseProduct.CreationDate = DateTime.Now;
                warehouseProduct.ModifiedUserId = modifiedUserId;

                warehouseProducts.Add(warehouseProduct);

                #region Insert stock transaction to TxnLineHistory
                var txnLineHistory = new TxnLineHistory
                {
                    CompanyId = warehouseProduct.CompanyId,
                    RefDocId = stockCountSheet.StockCountSheetId,
                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.StockCountSheet,
                    RefDocNumber = stockCountSheet.StockCountSheetCode,
                    SrcWarehouseId = warehouseProduct.WarehouseId,
                    ProductId = warehouseProduct.ProductId,
                    LotNumber = warehouseProduct.LotNumber,
                    BatchNumber = warehouseProduct.BatchNumber,
                    SerialNumber = warehouseProduct.SerialNumber,
                    UnitCost = warehouseProduct.UnitCost,
                    UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                    Quantity = qty,
                    CreatedUserId = modifiedUserId,
                    CreationDate = DateTime.Now
                };

                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                #endregion
            }

            await _context.WarehouseProducts.AddRangeAsync(warehouseProducts);

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(stockCountSheet.StockCountSheetCode
                        , Domain.Entities.Administration.Module.DocumentType.StockCountSheet
                        , Domain.Entities.Common.AuditLog.REVERSED
                        , (int)stockCountSheet.CompanyId
                        , modifiedUserId);

            transactionScope.Complete();

        }

        public async Task<int> ConvertToSalesInvoiceAsync(int stockCountSheetId, int modifiedUserId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var record = await _context.StockCountSheets.Include(s => s.StockCountSheetLines).Where(p => p.StockCountSheetId == stockCountSheetId).FirstOrDefaultAsync();
            var lines = record.StockCountSheetLines;

            record.StatusEnum = (byte)Domain.Entities.Inventory.StockCountSheet.Status.ConvertedToSalesInvoice;
            record.ModifiedUserId = modifiedUserId;

            var salesInvoice = new SalesInvoice
            {
                CompanyId = record.CompanyId,
                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.ConsignmentSalesInvoice, record.CompanyId),
                RefDocNumber = record.StockCountSheetCode,
                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.StockCountSheet,
                DocDate = DateTime.Now,
                VersionNo = 1,
                CustomerId = record.CustomerId,
                DepartmentId = record.DepartmentId,
                DispatchWarehouseId = record.WarehouseId,
                PriceListId = record.PriceListId,
                FinalValue = record.DueAmount,
                CreditCardPayment = record.CreditCardPayment,
                GrossValueTotal = record.TotalAmount,
                LineDiscTotal = record.TotalDiscountAmount,
                DocDiscValue = 0,
                NetValue = record.TotalNetAmount,
                CreatedUserId = modifiedUserId,
                CreationDate = DateTime.Now
            };

            salesInvoice.SalesInvoiceLines = new List<SalesInvoiceLine>();
            foreach (var line in lines)
            {
                var invoiceLine = new SalesInvoiceLine
                {
                    ProductId = line.ProductId,
                    DocUnitOfMeasureId = line.DocUnitOfMeasureId,
                    OpeningStockQuantity = line.OpeningStockQuantity,
                    TransferredQuantity = line.TransferredQuantity,
                    TotalStockQuantity = line.TotalStockQuantity,
                    RemainingQuantity = line.RemainingQuantity,
                    VarianceQuantity = line.VarianceQuantity,
                    FreeIssuesQuantity = line.FreeIssuesQuantity,
                    SoldQuantity = line.SoldQuantity,
                    Price = line.Price,
                    GrossValue = line.GrossValue,
                    DiscountPct = line.DiscountPercentage,
                    DiscountValue = line.DiscountAmount,
                    NetValue = line.NetValue,
                    CreatedUserId = modifiedUserId,
                    CreationDate = DateTime.Now
                };

                salesInvoice.SalesInvoiceLines.Add(invoiceLine);
            }

            _context.SalesInvoices.Add(salesInvoice);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.StockCountSheetCode
                        , Domain.Entities.Administration.Module.DocumentType.StockCountSheet
                        , Domain.Entities.Common.AuditLog.CONVERTED_SALES_INVOICE
                        , record.CompanyId
                        , modifiedUserId);

            await _auditLogRepository.SaveAsync(salesInvoice.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ConsignmentSalesInvoice
                        , Domain.Entities.Common.AuditLog.CREATE
                        , record.CompanyId
                        , modifiedUserId);

            transactionScope.Complete();

            return salesInvoice.SalesInvoiceId;
        }
    }
}
