using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using static Retail.ERP.Domain.Entities.Administration.Module;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Microsoft.Data.SqlClient;
using Dapper;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class StockTakeRepository : IStockTakeRepository
    {
        private readonly MarangoniERPContext _context;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IProductRepository _productRepository;

        public StockTakeRepository(MarangoniERPContext context, IDocCodeConfigRepository docCodeConfigRepository
            , IAuditLogRepository auditLogRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IProductRepository productRepository)
        {
            _context = context;
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _productRepository = productRepository;
        }

        public async Task<StockTake> GetByIdWithLinesAsync(int stockTakeId)
        {
            return await _context.StockTakes.Include(st => st.StockTakeLines).ThenInclude(stl => stl.Product).FirstAsync(st => st.StockTakeId == stockTakeId);
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.StockTake>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.StockTakes
                         join w in _context.Warehouses on q.WarehouseId equals w.WarehouseId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                         select new Domain.Entities.Inventory.StockTake
                         {
                             CompanyId = q.CompanyId,
                             StockTakeId = q.StockTakeId,
                             DocNumber = q.DocNumber,
                             DocDate = q.DocDate,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.StockTake.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.StockTake.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.StockTake.Status.Cancelled ? "Cancelled" : "-",
                             WarehouseName = w.WarehouseName,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.StockTakeId).ToListAsync();
        }

        public async Task<IEnumerable<WarehouseProduct>> GetAllWarehouseProductsAsync(int warehouseId)
        {
            return await _context.WarehouseProducts.Where(p => p.WarehouseId == warehouseId).AsNoTracking().ToListAsync();
        }

        public async Task SaveAsync(int companyId, int warehouseId, int modifiedUserId)
        {
            try
            {
                StockTake stockTake = new StockTake();

                stockTake.CompanyId = companyId;
                stockTake.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.StockTake, stockTake.CompanyId.Value);
                stockTake.DocDate = DateTime.Now;
                stockTake.StatusEnum = 1;
                stockTake.WarehouseId = warehouseId;
                stockTake.CreationDate = DateTime.Now;
                stockTake.CreatedUserId = modifiedUserId;
                _context.StockTakes.Attach(stockTake);

                List<IWarehouseProduct> lines = await _context.IWarehouseProducts.Where(p => p.ModifiedUserId == modifiedUserId).AsNoTracking().ToListAsync();

                if (lines.Count() > 0)
                {
                    foreach (var line in lines)
                    {

                        Product product = _context.Products.FirstOrDefault(p => p.ProductCode == line.ProductCode);

                        if (product == null)
                            throw new Exception($"Invalid product code: {line.ProductCode}");
                        if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch && String.IsNullOrEmpty(line.BatchNumber.Trim()))
                            throw new Exception($"Invalid batch number for product: {product.ProductDescription}");
                        if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial && String.IsNullOrEmpty(line.SerialNumber.Trim()))
                            throw new Exception($"Invalid serial number for product: {product.ProductDescription}");
                        if (line.UnitCost == null || line.UnitCost < 0)
                            throw new Exception($"Invalid unit cost for product: {product.ProductDescription}");
                        if (line.PhysicalQuantity == null)
                            throw new Exception($"Invalid physical qty for product: {product.ProductDescription}");

                        await _productRepository.ValidateTxnQuantityAsync(product.ProductId, line.UnitOfMeasureId, line.PhysicalQuantity.Value);

                        WarehouseProduct warehouseProduct = new WarehouseProduct();
                        IEnumerable<WarehouseProduct> warehouseProducts = _context.WarehouseProducts.Include(p => p.Product).Where(p => p.ProductId == product.ProductId
                                                                       && p.WarehouseId == warehouseId
                                                                       && p.CompanyId == companyId
                                                                       && p.UnitCost == line.UnitCost
                                                                       && p.UnitOfMeasureId == line.UnitOfMeasureId).ToList();

                        //&& (p.Product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial && p.SerialNumber == line.SerialNumber)
                        //                                                || (p.Product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch && p.BatchNumber == line.BatchNumber)
                        //                                                || p.Product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.General

                        if (warehouseProducts.Count() > 0)
                        {
                            if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                                warehouseProduct = warehouseProducts.FirstOrDefault(p => p.SerialNumber == line.SerialNumber);
                            else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                                warehouseProduct = warehouseProducts.FirstOrDefault(p => p.BatchNumber == line.BatchNumber);
                            else
                                warehouseProduct = warehouseProducts.FirstOrDefault();
                        }

                        StockTakeLine stLine = new StockTakeLine();
                        stLine.StockTakeId = stockTake.StockTakeId;
                        stLine.ProductId = product.ProductId;
                        stLine.LotNumber = line.LotNumber;
                        stLine.BatchNumber = line.BatchNumber;
                        stLine.SerialNumber = line.SerialNumber;
                        stLine.UnitCost = line.UnitCost;
                        stLine.UnitOfMeasureId = line.UnitOfMeasureId;
                        stLine.AllocatedQuantity = line.AllocatedQuantity;
                        stLine.OnHandQuantity = warehouseProduct != null ? (int)(warehouseProduct.OnHandQuantity ?? 0) : 0;
                        stLine.PhysicalQuantity = line.PhysicalQuantity;
                        stLine.CreationDate = DateTime.Now;
                        stLine.CreatedUserId = line.ModifiedUserId;
                        stLine.Remarks = line.Remarks;

                        stockTake.StockTakeLines.Add(stLine);

                    }
                }

                await _context.SaveChangesAsync();
                _context.Database.ExecuteSqlRaw("DELETE FROM [inv].[I_WarehouseProducts] WHERE ModifiedUserId = " + modifiedUserId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task CancelAsync(int stockTakeId, int modifiedUserId)
        {
            var record = await _context.StockTakes.FirstAsync(c => c.StockTakeId == stockTakeId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.StockTake.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(StockTake stockTake)
        {
            //_context.Database.SetCommandTimeout = 300;
            var lines = stockTake.StockTakeLines;

            foreach (var line in lines)
            {
                var product = await _context.Products.FindAsync(line.ProductId);

                string serialNumber = null;
                if (!String.IsNullOrEmpty(line.SerialNumber))
                    serialNumber = line.SerialNumber;

                string batchNumber = null;
                if (!String.IsNullOrEmpty(line.BatchNumber))
                    batchNumber = line.BatchNumber;

                var warehouseProduct = from wp in _context.WarehouseProducts
                                       join w in _context.Warehouses on wp.WarehouseId equals w.WarehouseId
                                       where wp.WarehouseId == stockTake.WarehouseId
                                        && wp.ProductId == line.ProductId
                                        && wp.UnitCost == line.UnitCost
                                        && w.CompanyId == stockTake.CompanyId
                                        && wp.UnitOfMeasureId == line.UnitOfMeasureId
                                       select wp;

                if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                {
                    warehouseProduct = from wp in warehouseProduct
                                       where wp.BatchNumber == batchNumber
                                       select wp;
                }
                else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                {

                    warehouseProduct = from wp in warehouseProduct
                                       where wp.SerialNumber == serialNumber
                                       select wp;

                    if (line.PhysicalQuantity > 1 || line.PhysicalQuantity < 1)
                        throw new Exception("Quantity cannot be greater than/ less than 1 for product: " + product.ProductDescription);
                }

                var whProduct = await warehouseProduct.FirstOrDefaultAsync();
                if (whProduct == null)
                {
                    if (line.PhysicalQuantity < 0)
                        throw new Exception("Invalid product qty for product - " + product.ProductCode);

                    whProduct = new WarehouseProduct();
                    whProduct.CompanyId = stockTake.CompanyId;
                    whProduct.WarehouseId = stockTake.WarehouseId.Value;
                    whProduct.ProductId = line.ProductId.Value;
                    whProduct.LotNumber = line.LotNumber;
                    whProduct.BatchNumber = line.BatchNumber;
                    whProduct.SerialNumber = line.SerialNumber;
                    whProduct.UnitCost = line.UnitCost;
                    whProduct.UnitOfMeasureId = line.UnitOfMeasureId;
                    whProduct.AllocatedQuantity = line.AllocatedQuantity;
                    whProduct.OnHandQuantity = line.PhysicalQuantity;
                    whProduct.PhysicalQuantity = line.PhysicalQuantity;
                    whProduct.CreationDate = DateTime.Now;
                    whProduct.ModifiedUserId = stockTake.ModifiedUserId;

                    _context.WarehouseProducts.Add(whProduct);
                    await _context.SaveChangesAsync();

                }
                else
                {

                    whProduct.AllocatedQuantity = line.AllocatedQuantity;
                    whProduct.OnHandQuantity += line.PhysicalQuantity;
                    whProduct.PhysicalQuantity += line.PhysicalQuantity;
                    whProduct.ModifiedUserId = stockTake.ModifiedUserId;

                    _context.WarehouseProducts.Attach(whProduct);
                    var entry = _context.Entry(whProduct);

                    entry.Property(p => p.AllocatedQuantity).IsModified = true;
                    entry.Property(p => p.OnHandQuantity).IsModified = true;
                    entry.Property(p => p.PhysicalQuantity).IsModified = true;
                    entry.Property(p => p.ModifiedUserId).IsModified = true;  
                }

                if (whProduct.OnHandQuantity < 0)
                    throw new Exception("Stock cannot be minus");

                #region Insert stock transaction to TxnLineHistory
                var txnLineHistory = new TxnLineHistory
                {
                    CompanyId = whProduct.CompanyId,
                    RefDocId = stockTake.StockTakeId,
                    RefDocTypeEnum = (byte)DocumentType.StockTake,
                    RefDocNumber = stockTake.DocNumber,
                    SrcWarehouseId = whProduct.WarehouseId,
                    ProductId = whProduct.ProductId,
                    LotNumber = whProduct.LotNumber,
                    BatchNumber = whProduct.BatchNumber,
                    SerialNumber = whProduct.SerialNumber,
                    UnitCost = whProduct.UnitCost,
                    UnitOfMeasureId = whProduct.UnitOfMeasureId,
                    Quantity = line.PhysicalQuantity,
                    CreatedUserId = stockTake.ModifiedUserId,
                    CreationDate = DateTime.Now
                };

                await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                #endregion
            }

            stockTake.StatusEnum = (byte)Domain.Entities.Inventory.StockTake.Status.Submitted;
            stockTake.SubmittedDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task SendForApprovalAsync(int stockTakeId, int companyId, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var stockTake = await _context.StockTakes.FindAsync(stockTakeId);

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.StockTake
                        && p.DocStatusEnum == (byte)Domain.Entities.Common.WorkFlow.TxnStatus.New
                        && p.StatusEnum == (byte)Domain.Entities.Common.WorkFlow.Status.Submitted
                        && p.CompanyId == companyId);

            if (workFlows.Count() == 0)
                throw new Exception("Work flows not found.");
            if (workFlows.Count() > 1)
                throw new Exception("More than one work flow found.");

            var workFlow = await workFlows.SingleAsync();
            var workFlowLines = workFlow.WorkFlowLines.Where(p => p.SequenceNumber == 1);
            if (workFlowLines.Count() == 0)
                throw new Exception("Invalid work flow line sequence numbers.");

            var txnWorkFlow = new TxnWorkFlow
            {
                CompanyId = companyId,
                WorkFlowId = workFlow.WorkFlowId,
                StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                CreatedUserId = userId,
                CreationDate = DateTime.Now
            };

            foreach (var workFlowLine in workFlowLines)
            {
                var txnWorkFlowLine = new TxnWorkFlowLine
                {
                    WorkFlowLineId = workFlowLine.WorkFlowLineId,
                    SequenceNumber = workFlowLine.SequenceNumber,
                    DesignationId = workFlowLine.UserId.HasValue ? null : workFlowLine.DesignationId,
                    UserId = workFlowLine.UserId,
                    CombinationEnum = workFlowLine.CombinationEnum,
                    StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                    CreatedUserId = userId,
                    CreationDate = DateTime.Now
                };

                txnWorkFlow.TxnWorkFlowLines.Add(txnWorkFlowLine);
            }

            _context.TxnWorkFlows.Add(txnWorkFlow);

            stockTake.TxnWorkFlow = txnWorkFlow;
            stockTake.ModifiedUserId = userId;
            stockTake.StatusEnum = (byte)Domain.Entities.Inventory.StockTake.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(stockTake.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockTake
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , stockTake.CompanyId.Value
                       , userId);

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.StockTake>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Inventory.StockTake>("GetStockTakesForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: System.Data.CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbStockTake = await _context.StockTakes.FindAsync(id);
            var txnWorkFlow = await _context.TxnWorkFlows.Include(p => p.TxnWorkFlowLines).FirstAsync(p => p.TxnWorkFlowId == txnWorkFlowId);
            var txnWorkFlowLines = txnWorkFlow.TxnWorkFlowLines;
            var txnWorkFlowLine = await _context.TxnWorkFlowLines.FindAsync(txnWorkFlowLineId);

            var workFlowLines = await _context.WorkFlowLines.Where(p => p.WorkFlowId == txnWorkFlow.WorkFlowId).ToListAsync();

            txnWorkFlowLine.ModifiedUserId = userId;
            txnWorkFlowLine.StatusEnum = (byte)status;
            txnWorkFlowLine.ModifiedDate = DateTime.Now;

            if (status == Domain.Entities.Common.TxnWorkFlow.Status.Approved)
            {
                if (txnWorkFlowLine.CombinationEnum == (byte)Domain.Entities.Common.WorkFlowLine.Combination.AND)
                {
                    var sameLevelPendingLines = txnWorkFlowLines.Where(p => p.StatusEnum == (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval && p.TxnWorkFlowLineId != txnWorkFlowLineId);
                    if (sameLevelPendingLines.Count() == 0)
                    {
                        int nextSequenceNumber = txnWorkFlowLine.SequenceNumber + 1;
                        var nextLevelPendingLines = workFlowLines.Where(p => p.SequenceNumber == nextSequenceNumber);

                        if (nextLevelPendingLines.Count() == 0)
                        {
                            txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Approved;
                            txnWorkFlow.ModifiedUserId = userId;

                            dbStockTake.StatusEnum = (byte)Domain.Entities.Inventory.StockTake.Status.Approved;
                            dbStockTake.ModifiedUserId = userId;

                            await _auditLogRepository.SaveAsync(dbStockTake.DocNumber
                               , Domain.Entities.Administration.Module.DocumentType.StockTake
                               , Domain.Entities.Common.AuditLog.APPROVED
                               , dbStockTake.CompanyId.Value
                               , userId);
                        }
                        else
                        {
                            foreach (var workFlowLine in nextLevelPendingLines)
                            {
                                var newTxnWorkFlowLine = new TxnWorkFlowLine
                                {
                                    WorkFlowLineId = workFlowLine.WorkFlowLineId,
                                    SequenceNumber = workFlowLine.SequenceNumber,
                                    DesignationId = workFlowLine.DesignationId,
                                    UserId = workFlowLine.UserId,
                                    CombinationEnum = workFlowLine.CombinationEnum,
                                    StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                                    CreatedUserId = userId,
                                    CreationDate = DateTime.Now
                                };

                                txnWorkFlow.TxnWorkFlowLines.Add(newTxnWorkFlowLine);
                            }
                        }

                    }
                }
                else // N/A , OR
                {
                    var sameLevelPendingLines = txnWorkFlowLines.Where(p => p.StatusEnum == (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval && p.TxnWorkFlowLineId != txnWorkFlowLineId);
                    foreach (var workFlowLine in sameLevelPendingLines)
                    {
                        workFlowLine.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.NA;
                        workFlowLine.ExpiryDate = DateTime.Now;
                    }

                    int nextSequenceNumber = txnWorkFlowLine.SequenceNumber + 1;
                    var nextLevelPendingLines = workFlowLines.Where(p => p.SequenceNumber == nextSequenceNumber);

                    if (nextLevelPendingLines.Count() == 0)
                    {
                        txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Approved;
                        txnWorkFlow.ModifiedUserId = userId;

                        dbStockTake.StatusEnum = (byte)Domain.Entities.Inventory.StockTake.Status.Approved;
                        dbStockTake.ModifiedUserId = userId;

                        await _auditLogRepository.SaveAsync(dbStockTake.DocNumber
                           , Domain.Entities.Administration.Module.DocumentType.StockTake
                           , Domain.Entities.Common.AuditLog.APPROVED
                           , dbStockTake.CompanyId.Value
                           , userId);
                    }
                    else
                    {
                        foreach (var workFlowLine in nextLevelPendingLines)
                        {
                            var newTxnWorkFlowLine = new TxnWorkFlowLine
                            {
                                WorkFlowLineId = workFlowLine.WorkFlowLineId,
                                SequenceNumber = workFlowLine.SequenceNumber,
                                DesignationId = workFlowLine.DesignationId,
                                UserId = workFlowLine.UserId,
                                CombinationEnum = workFlowLine.CombinationEnum,
                                StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                                CreatedUserId = userId,
                                CreationDate = DateTime.Now
                            };

                            txnWorkFlow.TxnWorkFlowLines.Add(newTxnWorkFlowLine);
                        }
                    }
                }
            }   //Approved
            else
            {
                txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Rejected;
                txnWorkFlow.ModifiedUserId = userId;

                dbStockTake.StatusEnum = (byte)Domain.Entities.Inventory.StockTake.Status.Rejected;
                dbStockTake.ModifiedUserId = userId;

                await _auditLogRepository.SaveAsync(dbStockTake.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockTake
                       , Domain.Entities.Common.AuditLog.REJECTED
                       , dbStockTake.CompanyId.Value
                       , userId);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }
    }
}
