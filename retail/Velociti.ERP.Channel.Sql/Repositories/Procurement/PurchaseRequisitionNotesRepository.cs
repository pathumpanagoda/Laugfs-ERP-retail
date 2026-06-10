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
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class PurchaseRequisitionNotesRepository : IPurchaseRequisitionNotesRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IProductRepository _productRepository;
        private readonly MarangoniERPContext _context;
        private readonly IUsersRepository _usersRepository;

        public PurchaseRequisitionNotesRepository(MarangoniERPContext context
            , IAuditLogRepository auditLogRepository
            , IProductRepository productRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IUsersRepository usersRepository)
        {
            _auditLogRepository = auditLogRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _productRepository = productRepository;
            _context = context;
            _usersRepository = usersRepository;
        }

        public async Task<PurchaseRequisitionNote> FindByIdAsync(int id)
        {
            return await _context.PurchaseRequisitionNotes.FirstOrDefaultAsync(c => c.PurchaseRequisitionNoteId == id);
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.PurchaseRequisitionNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from prn in _context.PurchaseRequisitionNotes
                         join d in _context.Departments on prn.DepartmentId equals d.DepartmentId
                         join e in _context.Employees on prn.EmployeeId equals e.EmployeeId
                         join r in _context.SupportDatas on prn.RequestReasonId equals r.SupportDataId into r_join
                         from r in r_join.DefaultIfEmpty()
                         where prn.CompanyId == companyId
                            && prn.DocDate >= startDate
                            && prn.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(prn.DepartmentId)))
                         select new Domain.Entities.Procurement.PurchaseRequisitionNote
                         {
                             PurchaseRequisitionNoteId = prn.PurchaseRequisitionNoteId,
                             CompanyId = prn.CompanyId,
                             DocNumber = prn.DocNumber,
                             DocDate = prn.DocDate,
                             StatusEnum = prn.StatusEnum,
                             StatusName = prn.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.New ? "New"
                                : prn.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.Submitted ? "Submitted"
                                : prn.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.Converted ? "Converted"
                                : prn.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.Cancelled ? "Cancelled" : "-",
                             DepartmentId = prn.DepartmentId,
                             DepartmentName = d.DepartmentName,
                             EmployeeName = e.FullName,
                             ExpectedDeliveryDate = prn.ExpectedDeliveryDate,
                             RequestReason = r.SupportDataDescription,
                             RequestReasonId = r.SupportDataId,
                             Remarks = prn.Remarks,
                             CreationDate = prn.CreationDate,
                             SubmittedDate = prn.SubmittedDate,
                             ExpiryDate = prn.ExpiryDate
                         };

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.PurchaseRequisitionNoteId).ToListAsync();
        }

        public async Task SaveAsync(PurchaseRequisitionNote purchaseRequisitionNote)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                //Check if doc UOM is equal to default UOM but quantity is in decimal
                foreach (var line in purchaseRequisitionNote.PurchaseRequisitionNoteLines)
                {
                    await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value, line.Quantity.Value);
                }

                if (purchaseRequisitionNote.PurchaseRequisitionNoteId == default)
                {
                    purchaseRequisitionNote.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.PRN, purchaseRequisitionNote.CompanyId.Value);
                    purchaseRequisitionNote.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.New;
                    purchaseRequisitionNote.CreatedUserId = purchaseRequisitionNote.ModifiedUserId;
                    purchaseRequisitionNote.CreationDate = DateTime.Now;

                    var lines = purchaseRequisitionNote.PurchaseRequisitionNoteLines;
                    foreach (var line in lines)
                    {
                        line.CreationDate = DateTime.Now;
                    }

                    await _context.PurchaseRequisitionNotes.AddAsync(purchaseRequisitionNote);
                }
                else
                {
                    var statusEnum = _context.PurchaseRequisitionNotes.Where(p => p.PurchaseRequisitionNoteId == purchaseRequisitionNote.PurchaseRequisitionNoteId).AsNoTracking().First().StatusEnum;
                    if (statusEnum != (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.New)
                        throw new Exception("Document is not in open state.");

                    var newLines = purchaseRequisitionNote.PurchaseRequisitionNoteLines.Where(p => p.PurchaseRequisitionNoteLineId == 0);
                    foreach (var line in newLines)
                    {
                        line.CreationDate = DateTime.Now;
                    }

                    var currentLineIds = purchaseRequisitionNote.PurchaseRequisitionNoteLines.Where(p => p.PurchaseRequisitionNoteLineId != 0).Select(p => p.PurchaseRequisitionNoteLineId).ToList();
                    var removedLines = _context.PurchaseRequisitionNoteLines.Where(p => p.PurchaseRequisitionNoteId == purchaseRequisitionNote.PurchaseRequisitionNoteId && !currentLineIds.Contains(p.PurchaseRequisitionNoteLineId));
                    _context.PurchaseRequisitionNoteLines.RemoveRange(removedLines);

                    //_context.PurchaseRequisitionNotes.Attach(purchaseRequisitionNote);
                    //_context.Entry(purchaseRequisitionNote).State = EntityState.Modified;
                    // Fetch the existing note and its lines from the DB
                    var existingNote = await _context.PurchaseRequisitionNotes
                        .Include(prn => prn.PurchaseRequisitionNoteLines)
                        .FirstOrDefaultAsync(prn => prn.PurchaseRequisitionNoteId == purchaseRequisitionNote.PurchaseRequisitionNoteId);

                    if (existingNote == null)
                        throw new Exception("Purchase Requisition Note not found.");

                    // Update header fields
                    _context.Entry(existingNote).CurrentValues.SetValues(purchaseRequisitionNote);

                    // Handle lines
                    // 1. Delete removed lines
                    foreach (var existingLine in existingNote.PurchaseRequisitionNoteLines.ToList())
                    {
                        if (!purchaseRequisitionNote.PurchaseRequisitionNoteLines.Any(l => l.PurchaseRequisitionNoteLineId == existingLine.PurchaseRequisitionNoteLineId))
                        {
                            _context.PurchaseRequisitionNoteLines.Remove(existingLine);
                        }
                    }

                    // 2. Add or update lines
                    foreach (var line in purchaseRequisitionNote.PurchaseRequisitionNoteLines)
                    {
                        var existingLine = existingNote.PurchaseRequisitionNoteLines
                            .FirstOrDefault(l => l.PurchaseRequisitionNoteLineId == line.PurchaseRequisitionNoteLineId);

                        if (existingLine != null)
                        {
                            // Update existing
                            _context.Entry(existingLine).CurrentValues.SetValues(line);
                        }
                        else
                        {
                            // Add new
                            line.CreationDate = DateTime.Now;
                            existingNote.PurchaseRequisitionNoteLines.Add(line);
                        }
                    }

                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }

            transactionScope.Complete();

        }

        public async Task CancelAsync(int purchaseRequisitionNoteId, int modifiedUserId, string remarks = null)
        {
            var record = await _context.PurchaseRequisitionNotes.FirstAsync(c => c.PurchaseRequisitionNoteId == purchaseRequisitionNoteId);

            record.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            // Add this line to update remarks
            if (!string.IsNullOrEmpty(remarks))
            {
                record.Remarks = remarks;
            }

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PRN
                       , Domain.Entities.Common.AuditLog.CANCEL
                       , record.CompanyId.Value
                       , modifiedUserId);
        }

        public async Task SubmitAsync(int purchaseRequisitionNoteId, int modifiedUserId)
        {
            var record = await _context.PurchaseRequisitionNotes.FirstAsync(c => c.PurchaseRequisitionNoteId == purchaseRequisitionNoteId);

            record.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.Submitted;
            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PRN
                       , Domain.Entities.Common.AuditLog.SUBMIT
                       , record.CompanyId.Value
                       , modifiedUserId);
        }

        public async Task ReverseAsync(int purchaseRequisitionNoteId, int? modifiedUserId)
        {
            //var linkedPOs = _context.PurchaseOrderLines.Include(p => p.PurchaseRequisitionNoteLine).Include(p=> p.PurchaseOrder)
            //        .Where(p => p.PurchaseRequisitionNoteLine.PurchaseRequisitionNoteId == purchaseRequisitionNoteId
            //            && p.PurchaseOrder.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Cancelled
            //            && p.PurchaseOrder.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Reversed);
            
            //var linkedQuotations = _context.QuotationLines.Include(p => p.PurchaseRequisitionNoteLine).Include(p => p.Quotation)
            //        .Where(p => p.PurchaseRequisitionNoteLine.PurchaseRequisitionNoteId == purchaseRequisitionNoteId
            //            && p.Quotation.StatusEnum != (byte)Domain.Entities.Procurement.Quotation.Status.Cancelled
            //            && p.Quotation.StatusEnum != (byte)Domain.Entities.Procurement.Quotation.Status.Reversed);

            //if (linkedPOs.Count() > 0 || linkedQuotations.Count() > 0)
            //    throw new Exception("PRN is linked to other documents, cannot be reversed.");

            var prn = await _context.PurchaseRequisitionNotes.FirstAsync(po => po.PurchaseRequisitionNoteId == purchaseRequisitionNoteId);
            prn.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.New;
            prn.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(prn.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PRN
                       , Domain.Entities.Common.AuditLog.REVERSED
                       , prn.CompanyId.Value
                       , modifiedUserId.Value);
        }
    }
}
