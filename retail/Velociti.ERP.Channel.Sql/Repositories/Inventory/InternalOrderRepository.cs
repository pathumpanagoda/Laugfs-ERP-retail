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
    public class InternalOrderRepository : IInternalOrderRepository  
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUsersRepository _usersRepository;

        private readonly MarangoniERPContext _context;

        public InternalOrderRepository(MarangoniERPContext context  
            , ICompanyRepository companyRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IProductRepository productRepository
            , IAuditLogRepository auditLogRepository
            , IUsersRepository usersRepository)
        {
            _companyRepository = companyRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
            _usersRepository = usersRepository;
        }

        public async Task<InternalOrder> FindByIdAsync(int id)
        {
            return await _context.InternalOrders.Include(io => io.InternalOrderLines).FirstOrDefaultAsync(c => c.InternalOrderId == id);
        }  

        public async Task<IEnumerable<Domain.Entities.Inventory.InternalOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.InternalOrders
                         join e in _context.Employees on q.EmployeeId equals e.EmployeeId
                         join d in _context.Departments on q.DepartmentId equals d.DepartmentId
                         join rr in _context.SupportDatas on q.RequestReasonId equals rr.SupportDataId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                         select new Domain.Entities.Inventory.InternalOrder
                         {
                             InternalOrderId = q.InternalOrderId,
                             DocNumber = q.DocNumber,
                             DocDate = q.DocDate,
                             TypeEnum = q.TypeEnum,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.InternalOrder.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.InternalOrder.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.InternalOrder.Status.Cancelled ? "Cancelled" : "-",
                             EmployeeName = e.FullName,
                             DepartmentName = d.DepartmentName,
                             Remarks = q.Remarks,
                             RequestReasonName = rr.SupportDataDescription,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.InternalOrder
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.InternalOrderId).ToListAsync();
        }
        public async Task SaveAsync(InternalOrder internalOrder)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                if (internalOrder.InternalOrderId == default)
                {
                    internalOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.InternalOrder, internalOrder.CompanyId.Value);
                    internalOrder.StatusEnum = (byte)Domain.Entities.Inventory.InternalOrder.Status.New;
                    internalOrder.CreatedUserId = internalOrder.ModifiedUserId;
                    internalOrder.CreationDate = DateTime.Now;

                    var lines = internalOrder.InternalOrderLines;
                    foreach (var line in lines)
                    {
                        line.CreatedUserId = internalOrder.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    await _context.InternalOrders.AddAsync(internalOrder);

                    await _auditLogRepository.SaveAsync(internalOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalOrder
                       , Domain.Entities.Common.AuditLog.CREATE
                       , internalOrder.CompanyId.Value
                       , internalOrder.ModifiedUserId.Value);
                }
                else
                {
                    var statusEnum = _context.InternalOrders.Where(p => p.InternalOrderId == internalOrder.InternalOrderId).AsNoTracking().First().StatusEnum;
                    if (statusEnum != (byte)Domain.Entities.Inventory.InternalOrder.Status.New)
                        throw new Exception("Document is not in open state.");

                    var newLines = internalOrder.InternalOrderLines.Where(p => p.InternalOrderId == 0);
                    foreach (var line in newLines)
                    {
                        {
                            var productionOrder = await _context.ProductionOrders.SingleOrDefaultAsync(p => p.Barcode == line.BatchNumber);
                            line.ProductionOrderIdLinkedToRework = productionOrder.ProductionOrderId;
                        }

                        line.CreatedUserId = internalOrder.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    var existingLines = internalOrder.InternalOrderLines.Where(p => p.InternalOrderLineId != 0);
                    foreach (var line in existingLines)
                    {
                        line.ModifiedUserId = internalOrder.ModifiedUserId;

                        _context.InternalOrderLines.Attach(line);
                        _context.Entry(line).State = EntityState.Modified;
                    }

                    var currentLineIds = internalOrder.InternalOrderLines.Where(p => p.InternalOrderLineId != 0).Select(p => p.InternalOrderLineId).ToList();
                    var removedLines = _context.InternalOrderLines.Where(p => p.InternalOrderId == internalOrder.InternalOrderId && !currentLineIds.Contains(p.InternalOrderLineId));
                    _context.InternalOrderLines.RemoveRange(removedLines);

                    _context.InternalOrders.Attach(internalOrder);
                    _context.Entry(internalOrder).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(internalOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalOrder
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , internalOrder.CompanyId.Value
                       , internalOrder.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

        }    
        public async Task CancelAsync(int internalOrderId, int modifiedUserId)
        {
            var record = await _context.InternalOrders.FirstAsync(c => c.InternalOrderId == internalOrderId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.InternalOrder.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalOrder
                       , Domain.Entities.Common.AuditLog.CANCEL
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }

        public async Task SubmitAsync(int internalOrderId, int modifiedUserId)  
        {
            var record = await _context.InternalOrders.FirstAsync(c => c.InternalOrderId == internalOrderId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.InternalOrder.Status.Submitted;
            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalOrder
                       , Domain.Entities.Common.AuditLog.SUBMIT
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }

        public async Task ConvertAsync(int internalOrderId, int modifiedUserId)
        {
            InternalOrder internalOrder = await _context.InternalOrders.FirstAsync(c => c.InternalOrderId == internalOrderId);

            internalOrder.StatusEnum = (byte)Domain.Entities.Inventory.InternalOrder.Status.Converted;
            internalOrder.SubmittedDate = DateTime.Now;
            internalOrder.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(internalOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalOrder
                       , Domain.Entities.Common.AuditLog.CONVERT
                       , internalOrder.CompanyId.Value
                       , internalOrder.ModifiedUserId.Value);
        }
    }
}
