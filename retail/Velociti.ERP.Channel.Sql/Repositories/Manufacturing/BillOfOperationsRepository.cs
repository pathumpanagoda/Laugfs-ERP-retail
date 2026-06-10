using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class BillOfOperationsRepository : IBillOfOperationsRepository  
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public BillOfOperationsRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , IAuditLogRepository auditLogRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<BillOfOperation> FindByIdAsync(int id)
        {
            return await _context.BillOfOperations.Include(m => m.BillOfOperationLines).FirstOrDefaultAsync(c => c.BillOfOperationId == id);
        }

        public async Task<BillOfOperation> FindByProductIdAsync(int productId)
        {
            return await _context.BillOfOperations.Include(m => m.BillOfOperationLines).SingleOrDefaultAsync(c => c.ProductId == productId && c.ExpiryDate == null);
        }

        public async Task<BillOfOperation> GetByBillOfMaterialIdAsync(int billOfMaterialId)
        {
            return await _context.BillOfOperations.Include(m => m.BillOfOperationLines).SingleOrDefaultAsync(c => c.BillOfMaterialId == billOfMaterialId && c.ExpiryDate == null);
        }

        public async Task<Domain.Entities.Manufacturing.BillOfOperation> FindByBOMAsync(int id, int productId)  
        {
            var result = from b in _context.BillOfOperations
                         join bl in _context.BillOfOperationLines on b.BillOfOperationId equals bl.BillOfOperationId
                         join bld in _context.BillOfOperationLineDetails on bl.BillOfOperationLineId equals bld.BillOfOperationLineId
                         where b.BillOfOperationId == id
                         && bld.ProductId == productId
                         group new {b, bl,bld} by new {bld.ProductId } into g
                         select new Domain.Entities.Manufacturing.BillOfOperation
                         {
                             ProductId = g.Key.ProductId,
                             Quantity = g.Sum(p => p.bld.Quantity)
                         };

            return await result.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<BillOfOperation>> GetActiveAllAsync(int companyId)
        {
            return await _context.BillOfOperations.AsNoTracking().Where(p => p.CompanyId == companyId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<BillOfOperation>> GetActiveBillOfOperationsAsync(int companyId)  
        {
            return await _context.BillOfOperations
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId 
                && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.BillOfOperation>> GetAllAsync(int companyId, int userId)
        {
            var result = from q in _context.BillOfOperations
                         join p in _context.Products on q.ProductId equals p.ProductId
                         join b in _context.BillOfMaterials on q.BillOfMaterialId equals b.BillOfMaterialId
                         where q.CompanyId == companyId
                         select new Domain.Entities.Manufacturing.BillOfOperation
                         {
                             BillOfOperationId = q.BillOfOperationId,
                             Boocode = q.Boocode,
                             Boodescription = q.Boodescription,
                             CategoryEnum = q.CategoryEnum,
                             CategoryName = q.CategoryEnum == (byte)Domain.Entities.Manufacturing.BillOfOperation.Category.FinishedGoods ? "Finished Goods"
                                : q.CategoryEnum == (byte)Domain.Entities.Manufacturing.BillOfOperation.Category.SemiFinishedGoods ? "Semi-Finished Goods" : "-",
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             BillOfMaterialName = b.Bomdescription,
                             SubmittedDate = q.SubmittedDate,
                             StatusEnum = q.ExpiryDate != null ? (byte)3 : q.SubmittedDate != null ? (byte)2 : (byte)1,
                             StatusName = q.ExpiryDate != null ? "Cancelled" : q.SubmittedDate != null ? "Submitted" : "New",
                             ExpiryDate = q.ExpiryDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.BillOfOperation
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.ToListAsync();
        }

        public async Task<int> SaveAsync(BillOfOperation billOfOperation)  
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                var duplicateBOO = await _context.BillOfOperations.FirstOrDefaultAsync(p => p.BillOfOperationId != billOfOperation.BillOfOperationId && p.ProductId == billOfOperation.ProductId && p.ExpiryDate == null);
                if (duplicateBOO != null)
                    throw new Exception("Bill of operation already exists for the product.");

                if (billOfOperation.BillOfOperationId == default)
                {
                    billOfOperation.Boocode = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.BillOfOperation, billOfOperation.CompanyId.Value);
                    billOfOperation.CreatedUserId = billOfOperation.ModifiedUserId;
                    billOfOperation.CreationDate = DateTime.Now;

                    await _context.BillOfOperations.AddAsync(billOfOperation);

                    await _auditLogRepository.SaveAsync(billOfOperation.Boocode
                       , Domain.Entities.Administration.Module.DocumentType.BillOfOperation
                       , Domain.Entities.Common.AuditLog.CREATE
                       , billOfOperation.CompanyId.Value
                       , billOfOperation.ModifiedUserId.Value);
                }
                else
                {
                    var existingLines = billOfOperation.BillOfOperationLines.Where(p => p.BillOfOperationLineId != 0);
                    foreach (var line in existingLines)
                    {
                        _context.BillOfOperationLines.Attach(line);
                        var entry = _context.Entry(line);

                        entry.Property(p => p.SecondaryMachineId).IsModified = true;
                        entry.Property(p => p.SecondaryMachineStandardDuration).IsModified = true;
                        entry.Property(p => p.SecondaryMachineHandlingTime).IsModified = true;

                        var currentLineDetailIds = line.BillOfOperationLineDetails.Where(p => p.BillOfOperationLineDetailId != 0).Select(p => p.BillOfOperationLineDetailId).ToList();
                        var removedLineDetails = _context.BillOfOperationLineDetails.Where(p => p.BillOfOperationLineId == line.BillOfOperationLineId && !currentLineDetailIds.Contains(p.BillOfOperationLineDetailId));
                        _context.BillOfOperationLineDetails.RemoveRange(removedLineDetails);
                    }

                    var currentLineIds = billOfOperation.BillOfOperationLines.Where(p => p.BillOfOperationLineId != 0).Select(p => p.BillOfOperationLineId).ToList();
                    var removedLines = _context.BillOfOperationLines.Include(p => p.BillOfOperationLineDetails).Where(p => p.BillOfOperationId == billOfOperation.BillOfOperationId && !currentLineIds.Contains(p.BillOfOperationLineId));

                    foreach(var booLine in removedLines)
                    {
                        _context.BillOfOperationLineDetails.RemoveRange(booLine.BillOfOperationLineDetails);
                    }
                    
                    _context.BillOfOperationLines.RemoveRange(removedLines);

                    _context.BillOfOperations.Attach(billOfOperation);
                    _context.Entry(billOfOperation).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(billOfOperation.Boocode
                       , Domain.Entities.Administration.Module.DocumentType.BillOfOperation
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , billOfOperation.CompanyId.Value
                       , billOfOperation.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();
            return billOfOperation.BillOfOperationId;
        }

        public async Task SubmitAsync(int billOfOperationId, int modifiedUserId)
        {
            var record = await _context.BillOfOperations.FirstAsync(c => c.BillOfOperationId == billOfOperationId);

            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int billOfOperationId, int modifiedUserId, int companyId)  
        {
            try
            {
                BillOfOperation billOfOperation = await _context.BillOfOperations.FirstAsync(p => p.BillOfOperationId == billOfOperationId);

                if (billOfOperation.ExpiryDate != null)
                {
                    var duplicateBOO = await _context.BillOfOperations.FirstOrDefaultAsync(p => p.BillOfOperationId != billOfOperation.BillOfOperationId && p.ProductId == billOfOperation.ProductId && p.ExpiryDate == null);
                    if (duplicateBOO != null)
                        throw new Exception("Bill of operation already exists for the product.");
                }
                
                billOfOperation.ExpiryDate = billOfOperation.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
                billOfOperation.ModifiedUserId = modifiedUserId;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
