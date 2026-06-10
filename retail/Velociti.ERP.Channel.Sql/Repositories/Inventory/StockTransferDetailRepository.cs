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
    public class StockTransferDetailRepository : IStockTransferDetailRepository
    {
        private readonly MarangoniERPContext _context;

        public StockTransferDetailRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockTransferDetail>> GetByStockTransferLineIdsAsync(IEnumerable<int> stockTansferLineIds)
        {
            return await _context.StockTransferDetails.Where(std => stockTansferLineIds.Contains(std.StockTransferLineId ?? 0))
                                                      .AsNoTracking()
                                                      .ToListAsync();
        }
    }
}
