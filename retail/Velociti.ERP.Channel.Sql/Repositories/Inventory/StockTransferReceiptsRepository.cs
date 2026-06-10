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
    public class StockTransferReceiptsRepository : IStockTransferReceiptsRepository  
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IProductRepository _productRepository;
        private readonly IStockTransferRepository _stockTransferRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IUsersRepository _usersRepository;

        private readonly MarangoniERPContext _context;

        public StockTransferReceiptsRepository(MarangoniERPContext context  
            , ICompanyRepository companyRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IProductRepository productRepository
            , IStockTransferRepository  stockTransferRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , IAuditLogRepository auditLogRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IUsersRepository usersRepository)
        {
            _companyRepository = companyRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _productRepository = productRepository;
            _stockTransferRepository = stockTransferRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _auditLogRepository = auditLogRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _context = context;
            _usersRepository = usersRepository;
        }

        public async Task<StockTransferReceipt> FindByIdAsync(int id)
        {
            return await _context.StockTransferReceipts.Include(str => str.StockTransferReceiptLines).ThenInclude(strl => strl.Product)
                                                       .FirstOrDefaultAsync(c => c.StockTransferReceiptId == id);
        }  

        public async Task<IEnumerable<Domain.Entities.Inventory.StockTransferReceipt>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.StockTransferReceipts
                         join s in _context.StockTransfers on q.StockTransferId equals s.StockTransferId
                         join fw in _context.Warehouses on q.FromWarehouseId equals fw.WarehouseId
                         join tw in _context.Warehouses on q.ToWarehouseId equals tw.WarehouseId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                         select new Domain.Entities.Inventory.StockTransferReceipt
                         {
                             StockTransferReceiptId = q.StockTransferReceiptId,
                             DocNumber = q.DocNumber,
                             RefDocNumber = s.DocNumber,
                             DocDate = q.DocDate,
                             TypeEnum = q.TypeEnum,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.StockTransferReceipt.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.StockTransferReceipt.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.StockTransferReceipt.Status.Cancelled ? "Cancelled" : "-",
                             Remarks = q.Remarks,
                             FromWarehouseName = fw.WarehouseName,
                             ToWarehouseName = tw.WarehouseName,
                             VehicleDetails = q.VehicleDetails,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate,
                             PostDate = q.PostDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.StockTransferReceipt
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.StockTransferReceiptId).ToListAsync();
        }
        public async Task SaveAsync(StockTransferReceipt stockTransferReceipt)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                if (stockTransferReceipt.StockTransferReceiptId == default)
                {
                    stockTransferReceipt.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.StockTransferReceipt, stockTransferReceipt.CompanyId.Value);
                    stockTransferReceipt.StatusEnum = (byte)Domain.Entities.Inventory.StockTransferReceipt.Status.New;
                    stockTransferReceipt.DocDate = DateTime.Now;
                    stockTransferReceipt.CreatedUserId = stockTransferReceipt.ModifiedUserId;
                    stockTransferReceipt.CreationDate = DateTime.Now;

                    var lines = stockTransferReceipt.StockTransferReceiptLines;
                    foreach (var line in lines)
                    {
                        line.CreatedUserId = stockTransferReceipt.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    await _context.StockTransferReceipts.AddAsync(stockTransferReceipt);

                    await _stockTransferRepository.ConvertAsync(stockTransferReceipt.StockTransferId.Value, stockTransferReceipt.ModifiedUserId);

                    await _auditLogRepository.SaveAsync(stockTransferReceipt.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockTransferReceipt
                       , Domain.Entities.Common.AuditLog.CREATE
                       , stockTransferReceipt.CompanyId.Value
                       , stockTransferReceipt.ModifiedUserId.Value);
                }
                else
                {
                    var newLines = stockTransferReceipt.StockTransferReceiptLines.Where(p => p.StockTransferReceiptLineId == 0);
                    foreach (var line in newLines)
                    {
                        line.CreatedUserId = stockTransferReceipt.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    var existingLines = stockTransferReceipt.StockTransferReceiptLines.Where(p => p.StockTransferReceiptLineId != 0);
                    foreach (var line in existingLines)
                    {
                        line.ModifiedUserId = stockTransferReceipt.ModifiedUserId;

                        _context.StockTransferReceiptLines.Attach(line);
                        var entry = _context.Entry(line);

                        entry.Property(p => p.ModifiedUserId).IsModified = true;
                        entry.Property(p => p.Quantity).IsModified = true;
                        entry.Property(p => p.UnitCost).IsModified = true;
                    }

                    var currentLineIds = stockTransferReceipt.StockTransferReceiptLines.Where(p => p.StockTransferReceiptLineId != 0).Select(p => p.StockTransferReceiptLineId).ToList();
                    var removedLines = _context.StockTransferReceiptLines.Where(p => p.StockTransferReceiptId == stockTransferReceipt.StockTransferReceiptId && !currentLineIds.Contains(p.StockTransferReceiptLineId));
                    _context.StockTransferReceiptLines.RemoveRange(removedLines);

                    _context.StockTransferReceipts.Attach(stockTransferReceipt);                  

                   var headerEntry = _context.Entry(stockTransferReceipt);
                    headerEntry.Property(p => p.PostDate).IsModified = true;
                    headerEntry.Property(p => p.DocDate).IsModified = true;
                    headerEntry.Property(p => p.ModifiedUserId).IsModified = true;
                    headerEntry.Property(p => p.Remarks).IsModified = true;
                    headerEntry.Property(p => p.VehicleDetails).IsModified = true;
                    headerEntry.Property(p => p.DepartmentId).IsModified = true;

                    await _auditLogRepository.SaveAsync(stockTransferReceipt.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockTransferReceipt
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , stockTransferReceipt.CompanyId.Value
                       , stockTransferReceipt.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

        }    
        public async Task CancelAsync(int stockTransferReceiptId, int modifiedUserId)
        {
            var record = await _context.StockTransferReceipts.FirstAsync(c => c.StockTransferReceiptId == stockTransferReceiptId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.StockTransferReceipt.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockTransferReceipt
                       , Domain.Entities.Common.AuditLog.CANCEL
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }

        public async Task SubmitAsync(StockTransferReceipt stockTransferReceipt)  
        {
            stockTransferReceipt.StatusEnum = (byte)Domain.Entities.Inventory.StockTransferReceipt.Status.Submitted;
            stockTransferReceipt.SubmittedDate = DateTime.Now;
            stockTransferReceipt.ModifiedUserId = stockTransferReceipt.ModifiedUserId;

            var transferReceiptLines = stockTransferReceipt.StockTransferReceiptLines.ToList();
            foreach(var transferReceiptLine in transferReceiptLines)
            {
                var product = await _context.Products.FindAsync(transferReceiptLine.ProductId);

                var warehouseProduct = from wp in _context.WarehouseProducts
                                       where wp.WarehouseId == stockTransferReceipt.FromWarehouseId
                                        && wp.ProductId == transferReceiptLine.ProductId
                                        && wp.UnitCost == transferReceiptLine.UnitCost
                                        && wp.UnitOfMeasureId == transferReceiptLine.BaseUnitOfMeasureId
                                       select wp;

                if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                {
                    warehouseProduct = from wp in warehouseProduct
                                       where wp.BatchNumber == transferReceiptLine.BatchNumber
                                       select wp;
                }
                else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                {
                    warehouseProduct = from wp in warehouseProduct
                                       where wp.SerialNumber == transferReceiptLine.SerialNumber
                                       select wp;
                }

                if (warehouseProduct.Count() == 0)
                    throw new Exception($"Not enough stock for product - {product.ProductDescription}");

                var stockLine = await warehouseProduct.SingleOrDefaultAsync();
                var productUOM = await _productUnitOfMeasuresRepository.GetAsync(transferReceiptLine.ProductId.Value, transferReceiptLine.DocUnitOfMeasureId.Value);
                var quantity = transferReceiptLine.Quantity * productUOM.Conversion;

                if (quantity < 0)
                    throw new Exception("qty cannot be minus");
                if (stockLine == null || stockLine.OnHandQuantity < quantity)
                    throw new Exception($"Not enough stock for product - {product.ProductDescription}");

                var newUnitCost = transferReceiptLine.UnitCost + transferReceiptLine.TransferCost;

                var toWarehouseProduct = _context.WarehouseProducts.Where(p => p.WarehouseId == stockTransferReceipt.ToWarehouseId
                                            && p.ProductId == transferReceiptLine.ProductId
                                            && p.UnitCost == newUnitCost
                                            && p.UnitOfMeasureId == transferReceiptLine.BaseUnitOfMeasureId);

                if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                {
                    toWarehouseProduct = from wp in toWarehouseProduct
                                         where wp.BatchNumber == transferReceiptLine.BatchNumber
                                       select wp;
                }
                else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                {
                    toWarehouseProduct = from wp in toWarehouseProduct
                                         where wp.SerialNumber == transferReceiptLine.SerialNumber
                                            && wp.OnHandQuantity > 0
                                       select wp;

                    if (toWarehouseProduct.Count() > 0)
                        throw new Exception($"Stock already exists for product - {product.ProductDescription} - Serial - {transferReceiptLine.SerialNumber}");
                }

                stockLine.OnHandQuantity -= quantity;
                stockLine.PhysicalQuantity -= quantity;
                stockLine.ModifiedUserId = stockTransferReceipt.ModifiedUserId;

                if (stockLine.OnHandQuantity < 0)
                    throw new Exception("Stock cannot be minus");

                if (stockLine.OnHandQuantity == 0)
                    _context.WarehouseProducts.Remove(stockLine);

                var toStockLine = await toWarehouseProduct.SingleOrDefaultAsync();
                if(toStockLine == null)
                {
                    toStockLine = new WarehouseProduct
                    {
                        CompanyId = stockTransferReceipt.CompanyId,
                        WarehouseId = stockTransferReceipt.ToWarehouseId.Value,
                        ProductId = transferReceiptLine.ProductId.Value,
                        BatchNumber = transferReceiptLine.BatchNumber,
                        SerialNumber = transferReceiptLine.SerialNumber,
                        UnitCost = newUnitCost,
                        UnitOfMeasureId = transferReceiptLine.BaseUnitOfMeasureId.Value,
                        AllocatedQuantity = 0,
                        OnHandQuantity = quantity,
                        PhysicalQuantity = quantity,
                        PalletCode = stockLine.PalletCode,
                        CreationDate = DateTime.Now,
                        ModifiedUserId = stockTransferReceipt.ModifiedUserId
                    };

                    _context.WarehouseProducts.Add(toStockLine);
                }
                else
                {
                    toStockLine.OnHandQuantity += quantity;
                    toStockLine.PhysicalQuantity += quantity;
                    toStockLine.ModifiedUserId = stockTransferReceipt.ModifiedUserId;
                }

                #region Insert stock transaction to TxnLineHistory
                var txnLineHistory = new TxnLineHistory
                {
                    CompanyId = toStockLine.CompanyId,
                    RefDocId = stockTransferReceipt.StockTransferReceiptId,
                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.StockTransferReceipt,
                    RefDocNumber = stockTransferReceipt.DocNumber,
                    SrcWarehouseId = stockLine.WarehouseId,
                    DstWarehouseId = toStockLine.WarehouseId,
                    ProductId = stockLine.ProductId,
                    LotNumber = stockLine.LotNumber,
                    BatchNumber = stockLine.BatchNumber,
                    SerialNumber = stockLine.SerialNumber,
                    UnitCost = stockLine.UnitCost,
                    UnitOfMeasureId = stockLine.UnitOfMeasureId,
                    Quantity = quantity,
                    CreatedUserId = stockTransferReceipt.StockTransferReceiptId,
                    CreationDate = DateTime.Now
                };

                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                #endregion
            }

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(stockTransferReceipt.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockTransferReceipt
                       , Domain.Entities.Common.AuditLog.SUBMIT
                       , stockTransferReceipt.CompanyId.Value
                       , stockTransferReceipt.ModifiedUserId.Value);
        }
    }
}
