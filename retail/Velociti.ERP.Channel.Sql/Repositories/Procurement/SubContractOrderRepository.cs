using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class SubContractOrderRepository : ISubContractOrderRepository
    {
        private readonly IUsersRepository _usersRepository;
        private readonly MarangoniERPContext _context;

        public SubContractOrderRepository(IUsersRepository usersRepository, MarangoniERPContext context)
        {
            _usersRepository = usersRepository;
            _context = context;
        }

        public async Task<IEnumerable<SubContractOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            return await _context.SubContractOrders
                                 .Include(co => co.Customer)
                                 .Include(co => co.Supplier)
                                 .Where(co => co.CompanyId == companyId && co.DocDate >= startDate && co.DocDate <= endDate && co.TypeEnum == typeEnum
                                    && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(co.DepartmentId))))
                                 .AsNoTracking()
                                 .OrderByDescending(p => p.DocDate)
                                    .ThenByDescending(p => p.SubContractOrderId)
                                 .ToListAsync();
        }

        public async Task<SubContractOrder> GetByIdAsync(int subContractOrderId)
        {
            return await _context.SubContractOrders
                                 .Include(co => co.SubContractOrderLines)
                                    .ThenInclude(ol => ol.Product)
                                        .ThenInclude(p => p.DefaultUnitOfMeasure)
                                 .Include(co => co.SubContractOrderLines)
                                    .ThenInclude(ol => ol.DocUnitOfMeasure)
                                 .Include(co => co.SubContractOrderLines)
                                    .ThenInclude(ol => ol.SalesOrderLine)
                                 .AsNoTracking()
                                 .FirstAsync(co => co.SubContractOrderId == subContractOrderId);
        }

        public async Task<SubContractOrder> GetByDocNumberAsync(int companyId, string docNumber)
        {
            return await _context.SubContractOrders
                                 .Include(co => co.Product)
                                 .Include(co => co.SubContractOrderLines)
                                    .ThenInclude(ol => ol.Product)
                                    .ThenInclude(p => p.DefaultUnitOfMeasure)
                                 .Include(co => co.SubContractOrderLines)
                                    .ThenInclude(ol => ol.DocUnitOfMeasure)
                                 .AsNoTracking()
                                 .FirstAsync(co => co.CompanyId == companyId && co.DocNumber == docNumber);
        }

        public async Task<SubContractOrder> GetByIdToConvertAsync(int subContractOrderId)
        {
            return await _context.SubContractOrders
                                 .Include(co => co.SubContractOrderLines)
                                    .ThenInclude(co => co.Product)
                                 .AsNoTracking()
                                 .FirstAsync(co => co.SubContractOrderId == subContractOrderId);
        }

        public async Task SaveAsync(SubContractOrder subContractOrder)
        {
            try
            {
                if (subContractOrder.SubContractOrderId == default)
                {
                    await _context.SubContractOrders.AddAsync(subContractOrder);
                }
                else
                {
                    SubContractOrder subContractOrderInDb = await _context.SubContractOrders.FirstAsync(co => co.SubContractOrderId == subContractOrder.SubContractOrderId);
                    if (subContractOrderInDb.StatusEnum != (byte)Domain.Entities.Procurement.SubContractOrder.Status.New)
                        throw new Exception("Document is not in open state.");

                    subContractOrderInDb.SupplierId = subContractOrder.SupplierId;
                    subContractOrderInDb.CustomerId = subContractOrder.CustomerId;
                    subContractOrderInDb.DocDate = subContractOrder.DocDate;
                    subContractOrderInDb.ModifiedUserId = subContractOrder.ModifiedUserId;
                    subContractOrderInDb.DeliveryAddress = subContractOrder.DeliveryAddress;
                    subContractOrderInDb.Remarks = subContractOrder.Remarks;
                    subContractOrderInDb.ProductId = subContractOrder.ProductId;
                    subContractOrderInDb.DocUnitOfMeasureId = subContractOrder.DocUnitOfMeasureId;
                    subContractOrderInDb.Quantity = subContractOrder.Quantity;
                    subContractOrderInDb.BillOfMaterialId = subContractOrder.BillOfMaterialId;
                }

                await _context.SaveChangesAsync();
            }
            catch(Exception e)
            {
                throw e;
            }
        }

        public async Task SubmitAsync(SubContractOrder subContractOrder)
        {
            _context.SubContractOrders.Attach(subContractOrder);

            var entry = _context.Entry(subContractOrder);

            entry.Property(co => co.ModifiedUserId).IsModified = true;
            entry.Property(co => co.StatusEnum).IsModified = true;
            entry.Property(co => co.SubmittedDate).IsModified = true;

            await _context.SaveChangesAsync();
        }

        public async Task CancelAsync(SubContractOrder subContractOrder)
        {
            _context.SubContractOrders.Attach(subContractOrder);

            var entry = _context.Entry(subContractOrder);

            entry.Property(co => co.ModifiedUserId).IsModified = true;
            entry.Property(co => co.StatusEnum).IsModified = true;
            entry.Property(co => co.ExpiryDate).IsModified = true;

            await _context.SaveChangesAsync();
        }

        public async Task ConvertAsync(SubContractOrder subContractOrder)
        {
            _context.SubContractOrders.Attach(subContractOrder);

            _context.Entry(subContractOrder).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
    }
}
