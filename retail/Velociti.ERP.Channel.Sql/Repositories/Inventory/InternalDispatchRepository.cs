using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{

    public class InternalDispatchRepository : IInternalDispatchRepository
    {
        private readonly MarangoniERPContext _context;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUsersRepository _usersRepository;

        public InternalDispatchRepository(MarangoniERPContext context
            , IAuditLogRepository auditLogRepository
            , IProductRepository productRepository
            , IUsersRepository usersRepository)
        {
            _context = context;
            _auditLogRepository = auditLogRepository;
            _productRepository = productRepository;
            _usersRepository = usersRepository;
        }

        public async Task<InternalDispatch> GetByIdAsync(int internalDispatchId)
        {
            return await _context.InternalDispatches.Include(p => p.MaterialRequisitionNote).Include(id => id.Department).AsNoTracking()
                                                                                 .FirstAsync(id => id.InternalDispatchId == internalDispatchId);
        }

        public async Task<InternalDispatch> GetByIdWithLinesAsync(int internalDispatchId)
        {
            return await _context.InternalDispatches.Include(p => p.MaterialRequisitionNote).Include(id => id.InternalDispatchLines)
                                                       .ThenInclude(idl => idl.InternalDispatchLineDetails)
                                                    .Include(id => id.InternalDispatchLines)
                                                        .ThenInclude(idl => idl.Product)
                                                    .FirstAsync(id => id.InternalDispatchId == internalDispatchId);
        }

        public async Task<List<InternalDispatch>> GetByRefDocNumberAsync(string refDocNumber)
        {
            return await _context.InternalDispatches.Include(id => id.InternalDispatchLines).AsNoTracking().Where(id => id.RefDocNumber == refDocNumber && id.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<InternalDispatch>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            var internalDispatches = _context.InternalDispatches.Where(id => id.CompanyId == companyId && id.DocDate >= startDate && id.DocDate <= endDate && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(id.DepartmentId))))
                                                                .Include(id => id.DeliveryWarehouse)
                                                                .Include(id => id.Department)
                                                                .Include(id => id.RequestReason)
                                                                .Include(id => id.Employee)
                                                                .AsNoTracking();

            return await (from id in internalDispatches
                          join ud in _context.UserDepartments on id.DepartmentId equals ud.DepartmentId
                          where ud.UserId == userId
                          select id).OrderByDescending(p => p.DocDate)
                                        .ThenByDescending(p => p.InternalDispatchId)
                                    .ToListAsync();
        }

        public async Task SaveAsync(InternalDispatch internalDispatch)
        {
            //Check if doc UOM is equal to default UOM but quantity is in decimal
            foreach (var line in internalDispatch.InternalDispatchLines)
            {
                await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value, line.Quantity.Value);
            }

            if (internalDispatch.InternalDispatchId == default)
            {
                internalDispatch.CreationDate = DateTime.Now;
                internalDispatch.StatusEnum = (byte)Domain.Entities.Inventory.InternalDispatch.Status.New;

                await _context.InternalDispatches.AddAsync(internalDispatch);
            }
            else
            {
                var statusEnum = _context.InternalDispatches.Where(p => p.InternalDispatchId == internalDispatch.InternalDispatchId).AsNoTracking().First().StatusEnum;
                if (statusEnum != (byte)Domain.Entities.Inventory.InternalDispatch.Status.New)
                    throw new Exception("Document is not in open state.");

                _context.InternalDispatches.Attach(internalDispatch);

                var entry = _context.Entry(internalDispatch);

                entry.Property(p => p.Remarks).IsModified = true;
                entry.Property(p => p.DeliveryWarehouseId).IsModified = true;
                entry.Property(p => p.DocDate).IsModified = true;
                entry.Property(p => p.PostDate).IsModified = true;
                entry.Property(p => p.EmployeeId).IsModified = true;
                entry.Property(p => p.DepartmentId).IsModified = true;
                entry.Property(p => p.ModifiedUserId).IsModified = true;
                entry.Property(p => p.RequestReasonId).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(InternalDispatch internalDispatch)
        {
            internalDispatch.SubmittedDate = DateTime.Now;
            internalDispatch.StatusEnum = (byte)Domain.Entities.Inventory.InternalDispatch.Status.Submitted;

            await _context.SaveChangesAsync();
        }

        public async Task AcceptAsync(int internalDispatchId, int? modifiedUserId)  
        {
            InternalDispatch internalDispatch = await _context.InternalDispatches.FirstAsync(id => id.InternalDispatchId == internalDispatchId);

            internalDispatch.StatusEnum = (byte)Domain.Entities.Inventory.InternalDispatch.Status.Accepted;
            internalDispatch.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ReverseAsync(int internalDispatchId, int? modifiedUserId)
        {
            InternalDispatch internalDispatch = await _context.InternalDispatches.FirstAsync(id => id.InternalDispatchId == internalDispatchId);

            if (internalDispatch.StatusEnum == (byte)Domain.Entities.Inventory.InternalDispatch.Status.Reversed)
                throw new Exception("Already reversed.");

            internalDispatch.SubmittedDate = null;
            internalDispatch.ModifiedUserId = modifiedUserId;
            internalDispatch.StatusEnum = (byte)Domain.Entities.Inventory.InternalDispatch.Status.Reversed;

            await _context.SaveChangesAsync();
        }

        public async Task CancelAsync(int internalDispatchId, int? modifiedUserId)
        {
            InternalDispatch internalDispatch = await _context.InternalDispatches.FirstAsync(id => id.InternalDispatchId == internalDispatchId);

            internalDispatch.ExpiryDate = DateTime.Now;
            internalDispatch.ModifiedUserId = modifiedUserId;
            internalDispatch.StatusEnum = (byte)Domain.Entities.Inventory.InternalDispatch.Status.Cancelled;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<InternalDispatch>> GetShortListAsync(int companyId)
        {
            return await _context.InternalDispatches.Where(id => id.CompanyId == companyId && id.StatusEnum == (byte)Domain.Entities.Inventory.InternalDispatch.Status.Submitted)
                                                                                          .AsNoTracking()
                                                                                          .ToListAsync();
        }

        public async Task<InternalDispatch> GetByDocNumberWithLinesAsync(string docNumber, int companyId)
        {
            return await _context.InternalDispatches.Include(id => id.MaterialRequisitionNote)
                                                    .Include(id => id.InternalDispatchLines)
                                                      .ThenInclude(idl => idl.InternalDispatchLineDetails)
                                                    .Include(id => id.InternalDispatchLines)
                                                      .ThenInclude(idl => idl.Product)
                                                    .FirstOrDefaultAsync(id => id.DocNumber == docNumber && id.CompanyId == companyId);
        }

        public async Task SendForApprovalAsync(int internalDispatchId, int companyId, int userId)
        {
           
            await SendInternalDispatchForApprovalAsync(internalDispatchId, companyId, userId);
            
        }

        private async Task SendInternalDispatchForApprovalAsync(int internalDispatchId, int companyId, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InternalDispatch
                        && p.DocStatusEnum == (byte)Domain.Entities.Common.WorkFlow.TxnStatus.Submitted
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

            var internalDispatch = await _context.InternalDispatches.FindAsync(internalDispatchId);
            internalDispatch.TxnWorkFlow = txnWorkFlow;
            internalDispatch.ModifiedUserId = userId;
            internalDispatch.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(internalDispatch.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalDispatch
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , internalDispatch.CompanyId.Value
                       , userId);

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.InternalDispatch>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate, int typeEnum)
        {
           
             return await GetInternalDispatchForApprovalAsync(companyId, userId, startDate, endDate);
            
        }

        private async Task<IEnumerable<Domain.Entities.Inventory.InternalDispatch>> GetInternalDispatchForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Inventory.InternalDispatch>("GetInternalDispatchForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }
        public async Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbInternalDispatches = await _context.InternalDispatches.FindAsync(id);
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

                            dbInternalDispatches.StatusEnum = (byte)Domain.Entities.Inventory.InternalDispatch.Status.Submitted;
                            dbInternalDispatches.ModifiedUserId = userId;

                            await _auditLogRepository.SaveAsync(dbInternalDispatches.DocNumber
                               , Domain.Entities.Administration.Module.DocumentType.InternalDispatch
                               , Domain.Entities.Common.AuditLog.APPROVED
                               , dbInternalDispatches.CompanyId.Value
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
                                    StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Approved,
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

                        dbInternalDispatches.StatusEnum = (byte)Domain.Entities.Inventory.InternalDispatch.Status.Submitted;
                        dbInternalDispatches.ModifiedUserId = userId;

                        await _auditLogRepository.SaveAsync(dbInternalDispatches.DocNumber
                           , Domain.Entities.Administration.Module.DocumentType.InternalDispatch
                           , Domain.Entities.Common.AuditLog.APPROVED
                           , dbInternalDispatches.CompanyId.Value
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
                                StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Approved,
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

                dbInternalDispatches.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Rejected;
                dbInternalDispatches.ModifiedUserId = userId;

                await _auditLogRepository.SaveAsync(dbInternalDispatches.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalDispatch
                       , Domain.Entities.Common.AuditLog.REJECTED
                       , dbInternalDispatches.CompanyId.Value
                       , userId);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }
    }
}
