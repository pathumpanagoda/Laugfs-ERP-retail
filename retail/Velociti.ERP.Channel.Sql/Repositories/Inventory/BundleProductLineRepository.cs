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
    public class BundleProductLineRepository : IBundleProductLineRepository
    {
        private readonly MarangoniERPContext _context;

        public BundleProductLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BundleProductLine>> GetByBundleProductIdAsync(int bundleProductId)
        {
            return await _context.BundleProductLines.Where(bp => bp.BundleProductId == bundleProductId)
                                                    .Include(bp => bp.Product)
                                                    .Include(bp => bp.DocUnitOfMeasure)
                                                    .AsNoTracking()
                                                    .ToListAsync();
        }

        public async Task AddRangeAsync(IEnumerable<BundleProductLine> bundleProductLines)
        {
            await _context.BundleProductLines.AddRangeAsync(bundleProductLines);

            await _context.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<BundleProductLine> bundleProductLines)
        {
            _context.BundleProductLines.AddRange(bundleProductLines);

            await _context.SaveChangesAsync();
        }
    }
}
