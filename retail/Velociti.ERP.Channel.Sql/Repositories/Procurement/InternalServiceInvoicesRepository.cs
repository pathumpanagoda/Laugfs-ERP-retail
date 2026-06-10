using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class InternalServiceInvoicesRepository : IInternalServiceInvoicesRepository  
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUsersRepository _usersRepository;
        private readonly MarangoniERPContext _context;

        public InternalServiceInvoicesRepository(MarangoniERPContext context  
            , IDocCodeConfigRepository docCodeConfigRepository
            , IAuditLogRepository auditLogRepository
            , IUsersRepository usersRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _usersRepository = usersRepository;
            _context = context;
        }

        public async Task<InternalServiceInvoice> FindByIdAsync(int id)
        {
            return await _context.InternalServiceInvoices.FindAsync(id);
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.InternalServiceInvoice>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from so in _context.InternalServiceInvoices
                         join sr in _context.Employees on so.EmployeeId equals sr.EmployeeId
                         where so.CompanyId == companyId
                           && so.DocDate >= startDate
                           && so.DocDate < endDate
                           && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(so.DepartmentId)))
                         select new Domain.Entities.Procurement.InternalServiceInvoice
                         {
                             InternalServiceInvoiceId = so.InternalServiceInvoiceId,
                             DocDate = so.DocDate,
                             DocNumber = so.DocNumber,
                             RefDocNumber = so.RefDocNumber,
                             StatusEnum = so.StatusEnum,
                             EmployeeName = so.Employee.NameWithInitials,
                             Cost = so.Cost,
                             Reason = so.Reason,
                             Remarks = so.Remarks,
                             SubmittedDate = so.SubmittedDate
                             
                         };

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.InternalServiceInvoiceId).ToListAsync();
        }
        
        public async Task<int> SaveAsync(InternalServiceInvoice internalServiceInvoice)  
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                if (internalServiceInvoice.InternalServiceInvoiceId == default)
                {
                    internalServiceInvoice.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.InternalServiceInvoice, internalServiceInvoice.CompanyId);                    
                    internalServiceInvoice.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.New;
                    internalServiceInvoice.Cost = 0;

                    await _context.InternalServiceInvoices.AddAsync(internalServiceInvoice);  

                    await _auditLogRepository.SaveAsync(internalServiceInvoice.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.InternalServiceInvoice
                        , Domain.Entities.Common.AuditLog.CREATE
                        , internalServiceInvoice.CompanyId
                        , internalServiceInvoice.CreatedUserId.Value);
                }
                else
                {
                    var statusEnum = _context.InternalServiceInvoices.Where(p => p.InternalServiceInvoiceId == internalServiceInvoice.InternalServiceInvoiceId).AsNoTracking().First().StatusEnum;
                    if (statusEnum != (byte)Domain.Entities.Procurement.InternalServiceInvoice.Status.New)
                        throw new Exception("Document is not in open state.");

                    internalServiceInvoice.Cost = 0;

                    var existingLines = internalServiceInvoice.InternalServiceInvoiceLines.Where(p => p.InternalServiceInvoiceLineId != 0);
                    foreach (var line in existingLines)
                    {
                        var currentLineDetailIds = line.InternalServiceInvoiceLineDetails.Where(p => p.InternalServiceInvoiceLineDetailId != 0).Select(p => p.InternalServiceInvoiceLineDetailId).ToList();
                        var removedLineDetails = _context.InternalServiceInvoiceLineDetails.Where(p => p.InternalServiceInvoiceLineId == line.InternalServiceInvoiceLineId && !currentLineDetailIds.Contains(p.InternalServiceInvoiceLineDetailId));
                        _context.InternalServiceInvoiceLineDetails.RemoveRange(removedLineDetails);
                    }

                    var currentLineIds = internalServiceInvoice.InternalServiceInvoiceLines.Where(p => p.InternalServiceInvoiceLineId != 0).Select(p => p.InternalServiceInvoiceLineId).ToList();
                    var removedLines = _context.InternalServiceInvoiceLines.Where(p => p.InternalServiceInvoiceId == internalServiceInvoice.InternalServiceInvoiceId && !currentLineIds.Contains(p.InternalServiceInvoiceLineId));
                    _context.InternalServiceInvoiceLines.RemoveRange(removedLines);

                    #region ServiceInvoiceMatarialRequestNotes
                    string cmdTxt = $"DELETE FROM prc.ServiceInvoiceMatarialRequestNotes WHERE InternalServiceInvoiceId = {internalServiceInvoice.InternalServiceInvoiceId}";
                    await _context.Database.ExecuteSqlRawAsync(cmdTxt);

                    foreach (var mrn in internalServiceInvoice.ServiceInvoiceMatarialRequestNotes)
                    {
                        var smrl = new ServiceInvoiceMatarialRequestNote
                        {
                            InternalServiceInvoiceId = mrn.InternalServiceInvoiceId,
                            MaterialRequisitionNoteId = mrn.MaterialRequisitionNoteId,
                            CreatedUserId = internalServiceInvoice.CreatedUserId,
                            CreationDate = DateTime.Now
                        };

                        _context.ServiceInvoiceMatarialRequestNotes.Add(smrl);
                    }
                    internalServiceInvoice.ServiceInvoiceMatarialRequestNotes = null; 
                    #endregion

                    _context.InternalServiceInvoices.Attach(internalServiceInvoice);
                    _context.Entry(internalServiceInvoice).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(internalServiceInvoice.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.InternalServiceInvoice
                        , Domain.Entities.Common.AuditLog.UPDATE
                        , internalServiceInvoice.CompanyId
                        , internalServiceInvoice.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();

                //calculate header values
                var internalServiceInvoiceLines = _context.InternalServiceInvoiceLines.Where(p => p.InternalServiceInvoiceId == internalServiceInvoice.InternalServiceInvoiceId);
                foreach (var line in internalServiceInvoiceLines)
                {
                    internalServiceInvoice.Cost += line.Cost;
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

            return internalServiceInvoice.InternalServiceInvoiceId;
        }

        public async Task CancelAsync(int internalServiceInvoiceId, int modifiedUserId)    
        {
            var record = await _context.InternalServiceInvoices.FirstAsync(c => c.InternalServiceInvoiceId == internalServiceInvoiceId);  

            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task SubmitAsync(int internalServiceInvoiceId, int modifiedUserId)  
        {
            var record = await _context.InternalServiceInvoices.FirstAsync(c => c.InternalServiceInvoiceId == internalServiceInvoiceId);

            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ReverseAsync(int internalServiceInvoiceId, int modifiedUserId)
        {
            var record = await _context.InternalServiceInvoices.FirstAsync(c => c.InternalServiceInvoiceId == internalServiceInvoiceId);

            record.StatusEnum = (byte)Domain.Entities.Procurement.InternalServiceInvoice.Status.Reversed;
            record.SubmittedDate = null;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.InternalServiceInvoice
                        , Domain.Entities.Common.AuditLog.REVERSED
                        , record.CompanyId
                        , record.ModifiedUserId.Value);
        }
    }
}
