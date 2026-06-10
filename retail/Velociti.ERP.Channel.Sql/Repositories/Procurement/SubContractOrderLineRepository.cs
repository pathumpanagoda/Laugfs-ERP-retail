using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class SubContractOrderLineRepository : ISubContractOrderLineRepository
    {
        private readonly MarangoniERPContext _context;

        public SubContractOrderLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubContractOrderLine>> GetByHeaderIdAsync(int subContractOrderId)
        {
            return await _context.SubContractOrderLines
                                 .Include(ol => ol.Product.DefaultUnitOfMeasure)
                                 .Include(ol => ol.DocUnitOfMeasure)
                                 .Where(ol => ol.SubContractOrderId == subContractOrderId)
                                 .AsNoTracking()
                                 .ToListAsync();
        }

        public async Task<SubContractOrderLine> GetByIdAsync(int subContractOrderId)
        {
            var result = await _context.SubContractOrderLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .FirstAsync(p => p.SubContractOrderLineId == subContractOrderId);

            return result;
        }

        public async Task<IEnumerable<SubContractOrderLine>> GetSubmittedLinesAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = await _context.SubContractOrderLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Include(p => p.SubContractOrder)
                                .ThenInclude(p => p.Customer)
                            .Where(p => p.SubContractOrder.SubmittedDate != null
                                && p.SubContractOrder.SubmittedDate >= startDate && p.SubContractOrder.SubmittedDate < endDate
                                && p.SubContractOrder.TypeEnum == (byte)Domain.Entities.Procurement.SubContractOrder.Type.OutBound
                                && p.SubContractOrder.StatusEnum > (byte)Domain.Entities.Procurement.SubContractOrder.Status.New
                                && p.SubContractOrder.StatusEnum != (byte)Domain.Entities.Procurement.SubContractOrder.Status.Cancelled
                                && p.SubContractOrder.CompanyId == companyId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<SubContractOrderLine>> GetSelectedLinesAsync(List<int> subContractOrderLineIds)
        {
            var result = await _context.SubContractOrderLines
                            .Include(p => p.Product)
                            .Include(p => p.SubContractOrder.Customer)
                            .Where(p => subContractOrderLineIds.Contains(p.SubContractOrderLineId)).ToListAsync();

            return result;
        }

        public async Task AddRangeAsync(IEnumerable<SubContractOrderLine> subContractOrderLines)
        {
            await _context.SubContractOrderLines.AddRangeAsync(subContractOrderLines);

            await _context.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<SubContractOrderLine> subContractOrderLines)
        {
            _context.SubContractOrderLines.RemoveRange(subContractOrderLines);

            await _context.SaveChangesAsync();
        }

        public void UpdateDelivery(int id, DateTime? deliveryDate)
        {
            var record = _context.SubContractOrderLines.Find(id);
            record.DeliveryDate = deliveryDate;

            _context.SaveChanges();
        }
    }
}
