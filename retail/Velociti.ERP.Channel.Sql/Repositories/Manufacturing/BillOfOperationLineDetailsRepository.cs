using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class BillOfOperationLineDetailsRepository : IBillOfOperationLineDetailsRepository
    {
        private readonly MarangoniERPContext _context;

        public BillOfOperationLineDetailsRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.BillOfOperationLineDetail>> GetAsync(int billOfOperationLineId)    
        {
            var result = from q in _context.BillOfOperationLineDetails
                         join p in _context.Products on q.ProductId equals p.ProductId
                         join u in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals u.UnitOfMeasureId
                         where q.BillOfOperationLineId == billOfOperationLineId
                         select new Domain.Entities.Manufacturing.BillOfOperationLineDetail
                         {
                             GeneratedId = q.BillOfOperationLineDetailId.ToString(),
                             BillOfOperationLineGeneratedId = q.BillOfOperationLineId.ToString(),
                             BillOfOperationLineId = q.BillOfOperationLineId,
                             BillOfOperationLineDetailId = q.BillOfOperationLineDetailId,
                             ProductId = q.ProductId,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             UnitOfMeasure = u.UnitOfMeasure1,
                             Quantity = q.Quantity,
                             AllocatedPct = q.AllocatedPct,
                             TypeEnum = q.TypeEnum,
                             ExpiryDate = q.ExpiryDate
                         };

            return await result.ToListAsync();
        }

        public async Task SaveAsync(BillOfOperationLineDetail billOfOperationLineDetail)  
        {
            try
            {
                billOfOperationLineDetail.CreatedUserId = billOfOperationLineDetail.ModifiedUserId;
                billOfOperationLineDetail.CreationDate = DateTime.Now;

                _context.BillOfOperationLineDetails.Add(billOfOperationLineDetail);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.BillOfOperationLineDetails.SingleAsync(p => p.BillOfOperationLineDetailId == id);
            _context.BillOfOperationLineDetails.Remove(record);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BillOfOperationLineDetail>> GetByIdsAsync(IEnumerable<int> billOfOperationLineDetailIds)
        {
            return await _context.BillOfOperationLineDetails.Where(ld => billOfOperationLineDetailIds.Contains(ld.BillOfOperationLineDetailId))
                                                            .Include(ld => ld.BillOfOperationLine.BillOfOperation)
                                                            .AsNoTracking()
                                                            .ToListAsync();
        }

    }
}
