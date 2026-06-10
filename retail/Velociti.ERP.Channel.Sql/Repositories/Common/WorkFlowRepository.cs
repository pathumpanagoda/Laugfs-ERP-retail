using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Retail.ERP.Channel.Sql.Repositories.Common
{
    public class WorkFlowRepository : IWorkFlowRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public WorkFlowRepository(MarangoniERPContext context
            , IAuditLogRepository auditLogRepository
            , IDocCodeConfigRepository docCodeConfigRepository)
        {
            _auditLogRepository = auditLogRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _context = context;
        }

        public async Task<WorkFlow> FindByIdAsync(int workFlowId)
        {
            return await _context.WorkFlows.FirstAsync(p => p.WorkFlowId == workFlowId);
        }

        public async Task<IEnumerable<WorkFlow>> GetAllAsync(int companyId, int userId)
        {
            var result = await _context.WorkFlows.Include(p => p.Designation).Where(p => p.CompanyId == companyId).ToListAsync();

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.WorkFlow
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return result.OrderByDescending(p => p.WorkFlowId);
        }

        public async Task SaveAsync(WorkFlow workFlow)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                if (workFlow.WorkFlowId == default)
                {
                    workFlow.WorkFlowNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.WorkFlow, workFlow.CompanyId);
                    workFlow.StatusEnum = (byte)Domain.Entities.Common.WorkFlow.Status.New;
                    workFlow.CreatedUserId = workFlow.ModifiedUserId;
                    workFlow.CreationDate = DateTime.Now;

                    var lines = workFlow.WorkFlowLines;
                    foreach (var line in lines)
                    {
                        line.CreationDate = DateTime.Now;
                        line.CreatedUserId = workFlow.CreatedUserId;
                    }

                    await _context.WorkFlows.AddAsync(workFlow);

                    await _auditLogRepository.SaveAsync(workFlow.WorkFlowNumber
                        , Domain.Entities.Administration.Module.DocumentType.WorkFlow
                        , Domain.Entities.Common.AuditLog.CREATE
                        , workFlow.CompanyId
                        , workFlow.CreatedUserId.Value);
                }
                else
                {
                    var newLines = workFlow.WorkFlowLines.Where(p => p.WorkFlowLineId == 0);
                    foreach (var line in newLines)
                    {
                        line.CreationDate = DateTime.Now;
                        line.CreatedUserId = workFlow.CreatedUserId;
                    }

                    var currentLineIds = workFlow.WorkFlowLines.Where(p => p.WorkFlowLineId != 0).Select(p => p.WorkFlowLineId).ToList();
                    var removedLines = _context.WorkFlowLines.Where(p => p.WorkFlowId == workFlow.WorkFlowId && !currentLineIds.Contains(p.WorkFlowLineId));
                    _context.WorkFlowLines.RemoveRange(removedLines);

                    _context.WorkFlows.Attach(workFlow);
                    _context.Entry(workFlow).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(workFlow.WorkFlowNumber
                        , Domain.Entities.Administration.Module.DocumentType.WorkFlow
                        , Domain.Entities.Common.AuditLog.UPDATE
                        , workFlow.CompanyId
                        , workFlow.CreatedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

        }

        public async Task ToggleActivationAsync(int id, int modifiedUserId)
        {
            var workFlow = await _context.WorkFlows.FirstAsync(p => p.WorkFlowId == id);

            workFlow.StatusEnum = workFlow.ExpiryDate == null ? (byte)Domain.Entities.Common.WorkFlow.Status.Cancelled : (byte)Domain.Entities.Common.WorkFlow.Status.New;
            workFlow.ExpiryDate = workFlow.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            workFlow.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(workFlow.WorkFlowNumber
                        , Domain.Entities.Administration.Module.DocumentType.WorkFlow
                        , workFlow.ExpiryDate != null ? Domain.Entities.Common.AuditLog.DEACTIVATED : Domain.Entities.Common.AuditLog.ACTIVATED
                        , workFlow.CompanyId
                        , modifiedUserId);
        }

        public async Task SubmitAsync(int id, int modifiedUserId)
        {
            var record = await _context.WorkFlows.FirstAsync(c => c.WorkFlowId == id);

            record.StatusEnum = (byte)Domain.Entities.Common.WorkFlow.Status.Submitted;
            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.WorkFlowNumber
                       , Domain.Entities.Administration.Module.DocumentType.WorkFlow
                       , Domain.Entities.Common.AuditLog.SUBMIT
                       , record.CompanyId
                       , modifiedUserId);
        }
    }
}
