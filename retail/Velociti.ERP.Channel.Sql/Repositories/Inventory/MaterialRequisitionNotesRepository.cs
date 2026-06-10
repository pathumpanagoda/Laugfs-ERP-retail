using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Transactions;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class MaterialRequisitionNotesRepository : IMaterialRequisitionNotesRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUsersRepository _usersRepository;

        private readonly MarangoniERPContext _context;

        public MaterialRequisitionNotesRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , IWarehouseProductsRepository warehouseProductsRepository
            , IProductRepository productRepository
            , IAuditLogRepository auditLogRepository
            , IUsersRepository usersRepository)
        {
            _context = context;
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _productRepository = productRepository;
            _usersRepository = usersRepository;
        }

        public async Task<MaterialRequisitionNote> FindByIdAsync(int id)
        {
            return await _context.MaterialRequisitionNotes.FirstOrDefaultAsync(c => c.MaterialRequisitionNoteId == id);
        }

        public async Task<MaterialRequisitionNote> GetByIdWithLinesAsync(int id)
        {
            return await _context.MaterialRequisitionNotes.Include(c => c.MaterialRequisitionNoteLines)
                                                          .FirstAsync(c => c.MaterialRequisitionNoteId == id);
        }

        public async Task<MaterialRequisitionNote> GetByDocNumberWithLinesAsync(string docNumber)
        {
            return await _context.MaterialRequisitionNotes.Include(c => c.MaterialRequisitionNoteLines)
                                                          .FirstAsync(c => c.DocNumber == docNumber);
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.MaterialRequisitionNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            //var designation = await _context.UserCompanies.Where(p => p.CompanyId == companyId && p.UserId == userId).Select(p => p.Designation).SingleAsync();
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.MaterialRequisitionNotes
                         join d in _context.Departments on q.DepartmentId equals d.DepartmentId
                         join ud in _context.UserDepartments on d.DepartmentId equals ud.DepartmentId
                         join e in _context.Employees on q.EmployeeId equals e.EmployeeId
                         join rr in _context.SupportDatas on q.RequestReasonId equals rr.SupportDataId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && ud.UserId == userId
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(ud.DepartmentId)))
                         select new Domain.Entities.Inventory.MaterialRequisitionNote
                         {
                             MaterialRequisitionNoteId = q.MaterialRequisitionNoteId,
                             DocNumber = q.DocNumber,
                             EmployeeName = e.FullName,
                             DepartmentName = d.DepartmentName,
                             RequestReasonName = rr.SupportDataDescription,
                             DocDate = q.DocDate,
                             TypeName = q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.General ? "General"
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.SampleRequest ? "Sample Request"
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.ServiceRequest ? "Service Request"
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.FixedAssetAddition ? "Fixed Asset Addition"
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.Production ? "Production"
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.Repair ? "Repair"
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.Maintenance ? "Maintenance"
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.Consumable ? "Consumable"
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.FixedAssetRegister ? "Fixed Asset Register" 
                                : q.TypeEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Type.SampleRequest_QualityCheck ? "Sample Request - Quality Check " : "-",

                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Converted ? "Converted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Completed ? "Completed"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Cancelled ? "Cancelled" : "-",
                             Remarks = q.Remarks,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.MRN
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.MaterialRequisitionNoteId).ToListAsync();
        }

        public async Task SaveAsync(MaterialRequisitionNote materialRequisitionNote)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            //Check if doc UOM is equal to default UOM but quantity is in decimal
            foreach (var line in materialRequisitionNote.MaterialRequisitionNoteLines)
            {
                await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value, line.Quantity.Value);
            }

            if (materialRequisitionNote.MaterialRequisitionNoteId == default)
            {
                materialRequisitionNote.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.MRN, materialRequisitionNote.CompanyId.Value);
                materialRequisitionNote.StatusEnum = (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.New;
                materialRequisitionNote.CreatedUserId = materialRequisitionNote.ModifiedUserId;
                materialRequisitionNote.CreationDate = DateTime.Now;

                var lines = materialRequisitionNote.MaterialRequisitionNoteLines;
                foreach (var line in lines)
                {
                    line.CreatedUserId = materialRequisitionNote.ModifiedUserId;
                    line.CreationDate = DateTime.Now;
                }

                await _context.MaterialRequisitionNotes.AddAsync(materialRequisitionNote);

                await _auditLogRepository.SaveAsync(materialRequisitionNote.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.MRN
                        , Domain.Entities.Common.AuditLog.CREATE
                        , materialRequisitionNote.CompanyId.Value
                        , materialRequisitionNote.ModifiedUserId.Value);
            }
            else
            {
                var statusEnum = _context.MaterialRequisitionNotes.Where(p => p.MaterialRequisitionNoteId == materialRequisitionNote.MaterialRequisitionNoteId).AsNoTracking().First().StatusEnum;
                if (statusEnum != (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.New)
                    throw new Exception("Document is not in open state.");

                var newLines = materialRequisitionNote.MaterialRequisitionNoteLines.Where(p => p.MaterialRequisitionNoteLineId == 0);
                foreach (var line in newLines)
                {
                    line.CreatedUserId = materialRequisitionNote.ModifiedUserId;
                    line.CreationDate = DateTime.Now;
                }

                var currentLines = materialRequisitionNote.MaterialRequisitionNoteLines.Where(p => p.MaterialRequisitionNoteLineId != 0);
                foreach (var line in currentLines)
                {
                    _context.MaterialRequisitionNoteLines.Attach(line);
                    _context.Entry(line).State = EntityState.Modified;
                }

                var currentLineIds = materialRequisitionNote.MaterialRequisitionNoteLines.Where(p => p.MaterialRequisitionNoteLineId != 0).Select(p => p.MaterialRequisitionNoteLineId).ToList();
                var removedLines = _context.MaterialRequisitionNoteLines.Where(p => p.MaterialRequisitionNoteId == materialRequisitionNote.MaterialRequisitionNoteId && !currentLineIds.Contains(p.MaterialRequisitionNoteLineId));
                _context.MaterialRequisitionNoteLines.RemoveRange(removedLines);

                _context.MaterialRequisitionNotes.Attach(materialRequisitionNote);
                _context.Entry(materialRequisitionNote).State = EntityState.Modified;

                await _auditLogRepository.SaveAsync(materialRequisitionNote.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.MRN
                        , Domain.Entities.Common.AuditLog.UPDATE
                        , materialRequisitionNote.CompanyId.Value
                        , materialRequisitionNote.ModifiedUserId.Value);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }

        public async Task CancelAsync(int id, int modifiedUserId)
        {
            var record = await _context.MaterialRequisitionNotes.FirstAsync(c => c.MaterialRequisitionNoteId == id);

            record.StatusEnum = (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.MRN
                        , Domain.Entities.Common.AuditLog.CANCEL
                        , record.CompanyId.Value
                        , record.ModifiedUserId.Value);
        }

        public async Task SubmitAsync(int id, int modifiedUserId)
        {
            var record = await _context.MaterialRequisitionNotes.FirstAsync(c => c.MaterialRequisitionNoteId == id);

            record.StatusEnum = (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Submitted;
            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.MRN
                        , Domain.Entities.Common.AuditLog.SUBMIT
                        , record.CompanyId.Value
                        , record.ModifiedUserId.Value);
        }

        public async Task CompleteAsync(int id, int modifiedUserId)
        {
            var record = await _context.MaterialRequisitionNotes.FirstAsync(c => c.MaterialRequisitionNoteId == id);

            var internalDispatch = await _context.InternalDispatches.FirstOrDefaultAsync(p => p.MaterialRequisitionNoteId == id
                               && p.StatusEnum != (byte)Domain.Entities.Inventory.InternalDispatch.Status.Cancelled
                               && p.StatusEnum != (byte)Domain.Entities.Inventory.InternalDispatch.Status.Reversed);

            if (internalDispatch == null)
                throw new Exception("Cannot complete. Internal dispatch not created.");

            record.StatusEnum = (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Completed;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.MRN
                        , Domain.Entities.Common.AuditLog.COMPLETED
                        , record.CompanyId.Value
                        , record.ModifiedUserId.Value);
        }

        public async Task<int> ConvertToPRNAsync(int id, int modifiedUserId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var record = await _context.MaterialRequisitionNotes.Include(p => p.MaterialRequisitionNoteLines).FirstAsync(c => c.MaterialRequisitionNoteId == id);
            record.StatusEnum = (byte)Domain.Entities.Inventory.MaterialRequisitionNote.Status.Converted;
            record.ModifiedUserId = modifiedUserId;

            var mrnLines = record.MaterialRequisitionNoteLines;

            var prn = new PurchaseRequisitionNote
            {
                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.PRN, record.CompanyId.Value),
                DocDate = DateTime.Now,
                StatusEnum = (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.New,
                CompanyId = record.CompanyId,
                DepartmentId = record.DepartmentId,
                EmployeeId = record.EmployeeId,
                Remarks = record.Remarks,
                CreatedUserId = modifiedUserId,
                CreationDate = DateTime.Now
            };

            List<int> matchingLines = new List<int>();
            foreach(var mrnLine in mrnLines)
            {
                var prnLine = new PurchaseRequisitionNoteLine
                {
                    ProductId = mrnLine.ProductId,
                    BaseUnitOfMeasureId = mrnLine.BaseUnitOfMeasureId,
                    DocUnitOfMeasureId = mrnLine.DocUnitOfMeasureId,
                    WarehouseId = mrnLine.DeliveryWarehouseId,
                    Quantity = mrnLine.Quantity,
                    Remarks = mrnLine.Remarks,
                    CreatedUserId = modifiedUserId,
                    CreationDate = DateTime.Now
                };

                prn.PurchaseRequisitionNoteLines.Add(prnLine);
            }

            _context.PurchaseRequisitionNotes.Add(prn);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.MRN
                        , Domain.Entities.Common.AuditLog.CONVERT
                        , record.CompanyId.Value
                        , record.ModifiedUserId.Value);

            transactionScope.Complete();

            return prn.PurchaseRequisitionNoteId;
        }

        public async Task ConvertToIDAsync(MaterialRequisitionNote materialRequisitionNote)
        {
            _context.MaterialRequisitionNotes.Attach(materialRequisitionNote);

            await _context.SaveChangesAsync();
        }

        public async Task ReverseAsync(int id, int? modifiedUserId)
        {
            var record = await _context.MaterialRequisitionNotes.FirstAsync(po => po.MaterialRequisitionNoteId == id);

            var internalDispatch = await _context.InternalDispatches.FirstOrDefaultAsync(p => p.MaterialRequisitionNoteId == id
                                && p.StatusEnum != (byte)Domain.Entities.Inventory.InternalDispatch.Status.Cancelled
                                && p.StatusEnum != (byte)Domain.Entities.Inventory.InternalDispatch.Status.Reversed);

            if (internalDispatch != null)
                throw new Exception("Internal dispatch already created, cannot reverse.");

            var prn = await _context.PurchaseRequisitionNotes.FirstOrDefaultAsync(p => p.MaterialRequisitionNoteId == id
                                && p.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.Cancelled
                                && p.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.Reversed);

            if (prn != null)
                throw new Exception("PRN already created, cannot reverse.");

            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.MRN
                       , Domain.Entities.Common.AuditLog.REVERSED
                       , record.CompanyId.Value
                       , modifiedUserId.Value);
        }

        public async Task<IEnumerable<MaterialRequisitionNote>> GetActiveAllAsync(int companyId)
        {
            return await _context.MaterialRequisitionNotes.Where(c => c.CompanyId == companyId && c.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<MaterialRequisitionNote>> GetByStatusAsync(int companyId, byte statusEnum)
        {
            return await _context.MaterialRequisitionNotes.Where(c => c.CompanyId == companyId && c.StatusEnum == statusEnum).ToListAsync();
        }
    }
}
