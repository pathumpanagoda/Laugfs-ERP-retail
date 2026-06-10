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
using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{ 
    public class StockAdjustmentsRepository : IStockAdjustmentsRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IUsersRepository _usersRepository;

        private readonly MarangoniERPContext _context;

        public StockAdjustmentsRepository(MarangoniERPContext context  
            , ICompanyRepository companyRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IProductRepository productRepository
            , IAuditLogRepository auditLogRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IUsersRepository usersRepository)
        {
            _companyRepository = companyRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _usersRepository = usersRepository;
            _context = context;
        }

        public async Task<StockAdjustment> FindByIdAsync(int id)
        {
            return await _context.StockAdjustments.Include(sa => sa.StockAdjustmentLines).ThenInclude(li => li.Product).FirstOrDefaultAsync(c => c.StockAdjustmentId == id);
        }  

        public async Task<IEnumerable<Domain.Entities.Inventory.StockAdjustment>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.StockAdjustments
                         join w in _context.Warehouses on q.WarehouseId equals w.WarehouseId
                         join r in _context.SupportDatas on q.ReasonId equals r.SupportDataId into r_join
                         from r in r_join.DefaultIfEmpty()
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                         select new Domain.Entities.Inventory.StockAdjustment
                         {
                             StockAdjustmentId = q.StockAdjustmentId,
                             DocNumber = q.DocNumber,
                             DocDate = q.DocDate,
                             WarehouseName = w.WarehouseName,
                             ReasonName = r.SupportDataDescription,
                             TypeEnum = q.TypeEnum,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.StockAdjustment.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.StockAdjustment.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.StockAdjustment.Status.Cancelled ? "Cancelled" : "-",
                             Remarks = q.Remarks,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.StockAdjustmentId).ToListAsync();
        }
        public async Task SaveAsync(StockAdjustment stockAdjustment)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                //Check if doc UOM is equal to default UOM but quantity is in decimal
                foreach (var line in stockAdjustment.StockAdjustmentLines)
                {
                    await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.UnitOfMeasureId, line.AdjustmentQuantity.Value);
                }

                stockAdjustment.StatusEnum = (byte)Domain.Entities.Inventory.StockAdjustment.Status.New;

                if (stockAdjustment.StockAdjustmentId == default)
                {
                    stockAdjustment.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.StockAdjustment, stockAdjustment.CompanyId.Value);
                    stockAdjustment.CreatedUserId = stockAdjustment.ModifiedUserId;
                    stockAdjustment.CreationDate = DateTime.Now;

                    var lines = stockAdjustment.StockAdjustmentLines;
                    foreach (var line in lines)
                    {
                        line.CreatedUserId = stockAdjustment.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    await _context.StockAdjustments.AddAsync(stockAdjustment);

                    await _auditLogRepository.SaveAsync(stockAdjustment.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                       , Domain.Entities.Common.AuditLog.CREATE
                       , stockAdjustment.CompanyId.Value
                       , stockAdjustment.ModifiedUserId.Value);
                }
                else
                {
                    var statusEnum = _context.StockAdjustments.Where(p => p.StockAdjustmentId == stockAdjustment.StockAdjustmentId).AsNoTracking().First().StatusEnum;
                    if (statusEnum != (byte)Domain.Entities.Inventory.StockAdjustment.Status.New)
                        throw new Exception("Document is not in open state.");

                    var newLines = stockAdjustment.StockAdjustmentLines.Where(p => p.StockAdjustmentId == 0);
                    foreach (var line in newLines)
                    {
                        line.CreatedUserId = stockAdjustment.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    var existingLines = stockAdjustment.StockAdjustmentLines.Where(p => p.StockAdjustmentLineId != 0);
                    foreach (var line in existingLines)
                    {
                        line.ModifiedUserId = stockAdjustment.ModifiedUserId;

                        _context.StockAdjustmentLines.Attach(line);
                        _context.Entry(line).State = EntityState.Modified;
                    }

                    var currentLineIds = stockAdjustment.StockAdjustmentLines.Where(p => p.StockAdjustmentLineId != 0).Select(p => p.StockAdjustmentLineId).ToList();
                    var removedLines = _context.StockAdjustmentLines.Where(p => p.StockAdjustmentId == stockAdjustment.StockAdjustmentId && !currentLineIds.Contains(p.StockAdjustmentLineId));
                    _context.StockAdjustmentLines.RemoveRange(removedLines);

                    stockAdjustment.StatusEnum = (byte)Domain.Entities.Inventory.StockAdjustment.Status.New;

                    _context.StockAdjustments.Attach(stockAdjustment);
                    _context.Entry(stockAdjustment).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(stockAdjustment.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , stockAdjustment.CompanyId.Value
                       , stockAdjustment.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

        }    
        public async Task CancelAsync(int stockAdjustmentId, int modifiedUserId)
        {
            var record = await _context.StockAdjustments.FirstAsync(c => c.StockAdjustmentId == stockAdjustmentId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.StockAdjustment.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                       , Domain.Entities.Common.AuditLog.CANCEL
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }
        public async Task SubmitAsync(StockAdjustment stockAdjustment)  
        {
            try
            {
                stockAdjustment.StatusEnum = (byte)Domain.Entities.Inventory.StockAdjustment.Status.Submitted;
                stockAdjustment.SubmittedDate = DateTime.Now;

                WarehouseProduct warehouseProduct = new WarehouseProduct();

                foreach (var line in stockAdjustment.StockAdjustmentLines)
                {
                    if (line.UnitCost == default)
                        throw new Exception("Invalid unit cost");

                    var product = await _context.Products.FindAsync(line.ProductId);
                    var productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, line.UnitOfMeasureId);
                    var quantity = line.AdjustmentQuantity * productUOM.Conversion;

                    if (!String.IsNullOrEmpty(line.SerialNumber))
                    {

                        warehouseProduct = await _context.WarehouseProducts.SingleOrDefaultAsync(c => c.WarehouseId == stockAdjustment.WarehouseId && c.ProductId == line.ProductId && c.SerialNumber == line.SerialNumber && c.UnitCost == line.UnitCost);
                    }
                    else if (!String.IsNullOrEmpty(line.BatchNumber))
                        warehouseProduct = await _context.WarehouseProducts.FirstOrDefaultAsync(c => c.WarehouseId == stockAdjustment.WarehouseId && c.ProductId == line.ProductId && c.BatchNumber == line.BatchNumber && c.UnitCost == line.UnitCost);
                    else
                        warehouseProduct = await _context.WarehouseProducts.FirstOrDefaultAsync(c => c.WarehouseId == stockAdjustment.WarehouseId && c.ProductId == line.ProductId && c.UnitCost == line.UnitCost);

                    if (warehouseProduct != default)
                    {
                        warehouseProduct.OnHandQuantity += quantity;
                        warehouseProduct.ModifiedUserId = stockAdjustment.ModifiedUserId;
                        _context.Entry(warehouseProduct).Property(p => p.OnHandQuantity).IsModified = true;
                    }
                    else
                    {
                        warehouseProduct = new WarehouseProduct();
                        warehouseProduct.WarehouseId = stockAdjustment.WarehouseId.Value;
                        warehouseProduct.CompanyId = stockAdjustment.CompanyId;
                        warehouseProduct.ProductId = line.ProductId.Value;

                        if(product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                            warehouseProduct.BatchNumber = line.BatchNumber;
                        else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                            warehouseProduct.SerialNumber = line.SerialNumber;

                        warehouseProduct.UnitCost = line.UnitCost;
                        warehouseProduct.UnitOfMeasureId = product.DefaultUnitOfMeasureId.Value;
                        warehouseProduct.AllocatedQuantity = 0;
                        warehouseProduct.OnHandQuantity = quantity;
                        warehouseProduct.CreationDate = DateTime.Now;
                        warehouseProduct.ModifiedUserId = stockAdjustment.ModifiedUserId;

                        _context.WarehouseProducts.Add(warehouseProduct);
                    }

                    if (warehouseProduct.OnHandQuantity < 0)
                        throw new Exception("Stock cannot be minus");

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = warehouseProduct.CompanyId,
                        RefDocId = stockAdjustment.StockAdjustmentId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.StockAdjustment,
                        RefDocNumber = stockAdjustment.DocNumber,
                        SrcWarehouseId = warehouseProduct.WarehouseId,
                        ProductId = warehouseProduct.ProductId,
                        LotNumber = warehouseProduct.LotNumber,
                        BatchNumber = warehouseProduct.BatchNumber,
                        SerialNumber = warehouseProduct.SerialNumber,
                        UnitCost = warehouseProduct.UnitCost,
                        UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                        Quantity = quantity,
                        CreatedUserId = stockAdjustment.ModifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion

                    await _context.SaveChangesAsync();
                }
                
                await _auditLogRepository.SaveAsync(stockAdjustment.DocNumber
                           , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                           , Domain.Entities.Common.AuditLog.SUBMIT
                           , stockAdjustment.CompanyId.Value
                           , stockAdjustment.ModifiedUserId.Value);
            }catch(Exception e)
            {
                throw e;
            }
        }

        public async Task SendForApprovalAsync(int stockAdjustmentId, int companyId, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var stockAdjustment = await _context.StockAdjustments.FindAsync(stockAdjustmentId);

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.StockAdjustment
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

            stockAdjustment.TxnWorkFlow = txnWorkFlow;
            stockAdjustment.ModifiedUserId = userId;
            stockAdjustment.StatusEnum = (byte)Domain.Entities.Inventory.StockAdjustment.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(stockAdjustment.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , companyId
                       , userId);

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.StockAdjustment>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Inventory.StockAdjustment>("GetStockAdjustmentsForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbStockAdjustments = await _context.StockAdjustments.FindAsync(id);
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

                            dbStockAdjustments.StatusEnum = (byte)Domain.Entities.Inventory.StockAdjustment.Status.Approved;
                            dbStockAdjustments.ModifiedUserId = userId;

                            await _auditLogRepository.SaveAsync(dbStockAdjustments.DocNumber
                               , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                               , Domain.Entities.Common.AuditLog.APPROVED
                               , dbStockAdjustments.CompanyId.Value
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

                        dbStockAdjustments.StatusEnum = (byte)Domain.Entities.Inventory.StockAdjustment.Status.Approved;
                        dbStockAdjustments.ModifiedUserId = userId;

                        await _auditLogRepository.SaveAsync(dbStockAdjustments.DocNumber
                           , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                           , Domain.Entities.Common.AuditLog.APPROVED
                           , dbStockAdjustments.CompanyId.Value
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

                dbStockAdjustments.StatusEnum = (byte)Domain.Entities.Inventory.StockAdjustment.Status.Rejected;
                dbStockAdjustments.ModifiedUserId = userId;

                await _auditLogRepository.SaveAsync(dbStockAdjustments.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.StockAdjustment
                       , Domain.Entities.Common.AuditLog.REJECTED
                       , dbStockAdjustments.CompanyId.Value
                       , userId);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }
    }
}
