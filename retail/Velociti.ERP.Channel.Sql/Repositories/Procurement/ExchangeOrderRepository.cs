using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class ExchangeOrderRepository : IExchangeOrderRepository
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUsersRepository _usersRepository;
        private readonly MarangoniERPContext _context;

        public ExchangeOrderRepository(IUsersRepository usersRepository, IAuditLogRepository auditLogRepository, MarangoniERPContext context)
        {
            _usersRepository = usersRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<IEnumerable<ExchangeOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            return await _context.ExchangeOrders
                                 .Include(eo => eo.Supplier)
                                 .Include(eo => eo.GoodsReceiveNote)
                                 .Include(eo => eo.ShipmentPackingMethod)
                                 .Where(eo => eo.CompanyId == companyId && eo.DocDate >= startDate && eo.DocDate <= endDate
                                    && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(eo.DepartmentId))))
                                 .OrderByDescending(p => p.DocDate).ThenByDescending(p => p.ExchangeOrderId)
                                 .ToListAsync();
        }

        public async Task<ExchangeOrder> GetByIdAsync(int exchangeOrderId)
        {
            return await _context.ExchangeOrders
                                 .Include(eo => eo.GoodsReceiveNote)
                                 .Include(eo => eo.ExchangeOrderLines)
                                    .ThenInclude(eol => eol.Product)
                                 .Include(eo => eo.ExchangeOrderLines)
                                    .ThenInclude(eol => eol.DocUnitOfMeasure)
                                 .Include(eo => eo.ExchangeOrderLines)
                                    .ThenInclude(eol => eol.Reason)
                                 .AsNoTracking()
                                 .FirstAsync(eo => eo.ExchangeOrderId == exchangeOrderId);
        }

        public async Task<ExchangeOrder> GetByIdToConvertAsync(int exchangeOrderId)
        {
            return await _context.ExchangeOrders
                                 .Include(eo => eo.ExchangeOrderLines)
                                 .AsNoTracking()
                                 .FirstAsync(eo => eo.ExchangeOrderId == exchangeOrderId);
        }

        public async Task SaveAsync(ExchangeOrder exchangeOrder)
        {
            if (exchangeOrder.ExchangeOrderId == default)
            {
                exchangeOrder.VersionNo = 1;
                await _context.ExchangeOrders.AddAsync(exchangeOrder);

                await _auditLogRepository.SaveAsync(exchangeOrder.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                        , Domain.Entities.Common.AuditLog.CREATE
                        , exchangeOrder.CompanyId.Value
                        , exchangeOrder.ModifiedUserId.Value);
            }
            else
            {
                ExchangeOrder exchangeOrderInDb = await _context.ExchangeOrders.FirstAsync(eo => eo.ExchangeOrderId == exchangeOrder.ExchangeOrderId);
                if (exchangeOrderInDb.StatusEnum != (byte)Domain.Entities.Procurement.ExchangeOrder.Status.New)
                    throw new Exception("Document is not in open state.");

                exchangeOrderInDb.ModifiedUserId = exchangeOrder.ModifiedUserId;
                exchangeOrderInDb.Remarks = exchangeOrder.Remarks;
                exchangeOrderInDb.ShippingTermEnum = exchangeOrder.ShippingTermEnum;
                exchangeOrderInDb.GoodsReceiveNoteId = exchangeOrder.GoodsReceiveNoteId;
                exchangeOrderInDb.RefDocNumber = exchangeOrder.RefDocNumber;
                exchangeOrderInDb.ShipmentPackingMethodId = exchangeOrder.ShipmentPackingMethodId;
                exchangeOrderInDb.PortOfShipment = exchangeOrder.PortOfShipment;
                exchangeOrderInDb.SupplierAddress = exchangeOrder.SupplierAddress;
                exchangeOrderInDb.DeliveryAddress = exchangeOrder.DeliveryAddress;

                await _auditLogRepository.SaveAsync(exchangeOrder.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                        , Domain.Entities.Common.AuditLog.UPDATE
                        , exchangeOrder.CompanyId.Value
                        , exchangeOrder.ModifiedUserId.Value);
            }

            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(ExchangeOrder exchangeOrder)
        {
            _context.ExchangeOrders.Attach(exchangeOrder);

            var entry = _context.Entry(exchangeOrder);

            entry.Property(co => co.ModifiedUserId).IsModified = true;
            entry.Property(co => co.StatusEnum).IsModified = true;
            entry.Property(co => co.SubmittedDate).IsModified = true;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(exchangeOrder.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                        , Domain.Entities.Common.AuditLog.SUBMIT
                        , exchangeOrder.CompanyId.Value
                        , exchangeOrder.ModifiedUserId.Value);
        }

        public async Task CancelAsync(ExchangeOrder exchangeOrder)
        {
            _context.ExchangeOrders.Attach(exchangeOrder);

            var entry = _context.Entry(exchangeOrder);

            entry.Property(co => co.ModifiedUserId).IsModified = true;
            entry.Property(co => co.StatusEnum).IsModified = true;
            entry.Property(co => co.ExpiryDate).IsModified = true;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(exchangeOrder.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                        , Domain.Entities.Common.AuditLog.CANCEL
                        , exchangeOrder.CompanyId.Value
                        , exchangeOrder.ModifiedUserId.Value);
        }

        public async Task ReverseAsync(int exchangeOrderId, int? modifiedUserId)
        {
            ExchangeOrder exchangeOrder = await _context.ExchangeOrders.FirstAsync(eo => eo.ExchangeOrderId == exchangeOrderId);

            var duplicateGDN = await _context.GoodsDispatchNotes.FirstOrDefaultAsync(p => p.RefDocNumber == exchangeOrder.DocNumber
                                && p.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                                && p.CompanyId == exchangeOrder.CompanyId
                                && p.StatusEnum != (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Cancelled
                                && p.StatusEnum != (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Reversed);

            if (duplicateGDN != null)
            {
                throw new Exception("GDN already created. Cannot reverse.");
            }

            exchangeOrder.SubmittedDate = null;
            exchangeOrder.StatusEnum = (byte)Domain.Entities.Procurement.ExchangeOrder.Status.Reversed;
            exchangeOrder.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(exchangeOrder.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                        , Domain.Entities.Common.AuditLog.REVERSED
                        , exchangeOrder.CompanyId.Value
                        , modifiedUserId.Value);
        }

        public async Task ConvertAsync(ExchangeOrder exchangeOrder)
        {
            _context.ExchangeOrders.Attach(exchangeOrder);

            _context.Entry(exchangeOrder).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(exchangeOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                       , Domain.Entities.Common.AuditLog.CONVERT
                       , exchangeOrder.CompanyId.Value
                       , exchangeOrder.ModifiedUserId.Value);
        }

        public async Task SendForApprovalAsync(int exchangeOrderId, int companyId, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var exchangeOrder = await _context.ExchangeOrders.FindAsync(exchangeOrderId);

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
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

            exchangeOrder.TxnWorkFlow = txnWorkFlow;
            exchangeOrder.ModifiedUserId = userId;
            exchangeOrder.StatusEnum = (byte)Domain.Entities.Procurement.ExchangeOrder.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(exchangeOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , exchangeOrder.CompanyId.Value
                       , userId);

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.ExchangeOrder>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Procurement.ExchangeOrder>("GetExchangeOrdersForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbExchangeOrder = await _context.ExchangeOrders.FindAsync(id);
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

                            dbExchangeOrder.StatusEnum = (byte)Domain.Entities.Procurement.ExchangeOrder.Status.Approved;
                            dbExchangeOrder.ModifiedUserId = userId;

                            await _auditLogRepository.SaveAsync(dbExchangeOrder.DocNumber
                               , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                               , Domain.Entities.Common.AuditLog.APPROVED
                               , dbExchangeOrder.CompanyId.Value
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

                        dbExchangeOrder.StatusEnum = (byte)Domain.Entities.Procurement.ExchangeOrder.Status.Approved;
                        dbExchangeOrder.ModifiedUserId = userId;

                        await _auditLogRepository.SaveAsync(dbExchangeOrder.DocNumber
                           , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                           , Domain.Entities.Common.AuditLog.APPROVED
                           , dbExchangeOrder.CompanyId.Value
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

                dbExchangeOrder.StatusEnum = (byte)Domain.Entities.Procurement.ExchangeOrder.Status.Rejected;
                dbExchangeOrder.ModifiedUserId = userId;

                await _auditLogRepository.SaveAsync(dbExchangeOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                       , Domain.Entities.Common.AuditLog.REJECTED
                       , dbExchangeOrder.CompanyId.Value
                       , userId);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }

        public async Task CopyAsync(int exchangeOrderId, int modifiedUserId)
        {
            var record = await _context.ExchangeOrders.AsNoTracking()
                                .Include(p => p.ExchangeOrderLines).FirstAsync(c => c.ExchangeOrderId == exchangeOrderId);

            var maxVersionNumber = _context.ExchangeOrders.Where(p => p.DocNumber == record.DocNumber).Max(p => p.VersionNo) ?? 1;

            record.ParentId = record.ExchangeOrderId;
            record.ExchangeOrderId = default;
            record.StatusEnum = (byte)Domain.Entities.Procurement.ExchangeOrder.Status.New;
            record.CreationDate = DateTime.Now;
            record.CreatedUserId = modifiedUserId;
            record.VersionNo = maxVersionNumber + 1;

            record.ExchangeOrderLines.ToList().ForEach(ql =>
            {
                ql.ExchangeOrderId = default;
                ql.CreationDate = DateTime.Now;
                ql.ModifiedUserId = modifiedUserId;
            });

            _context.ExchangeOrders.Add(record);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.ExchangeOrder
                       , Domain.Entities.Common.AuditLog.CREATE_NEW_VERSION
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }
    }
}
