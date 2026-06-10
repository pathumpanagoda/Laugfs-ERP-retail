using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class InternalDispatchLineDetailRepository : IInternalDispatchLineDetailRepository
    {
        private readonly MarangoniERPContext _context;

        public InternalDispatchLineDetailRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InternalDispatchLineDetail>> GetByHeaderIdAsync(int lineId)
        {
            return await _context.InternalDispatchLineDetails.Where(ld => ld.InternalDispatchLineId == lineId)
                                                             .AsNoTracking()
                                                             .ToListAsync();
        }

        public async Task DeleteByIdsAsync(IEnumerable<int> lineDetailIds)
        {
            IEnumerable<InternalDispatchLineDetail> internalDispatchLineDetails = await _context.InternalDispatchLineDetails
                                                                                        .Where(ld => lineDetailIds.Contains(ld.InternalDispatchLineDetailId))
                                                                                        .ToListAsync();

            _context.InternalDispatchLineDetails.RemoveRange(internalDispatchLineDetails);

            await _context.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<InternalDispatchLineDetail> internalDispatchLineDetails)
        {
            _context.RemoveRange(internalDispatchLineDetails);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateRangeAsync(IEnumerable<InternalDispatchLineDetail> internalDispatchLineDetails)
        {
            _context.InternalDispatchLineDetails.UpdateRange(internalDispatchLineDetails);

            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync(InternalDispatchLineDetail internalDispatchLineDetail)
        {
            await _context.InternalDispatchLineDetails.AddAsync(internalDispatchLineDetail);

            await _context.SaveChangesAsync();
        }
    }
}
