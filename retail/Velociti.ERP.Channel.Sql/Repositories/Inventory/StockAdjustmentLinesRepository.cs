using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class StockAdjustmentLinesRepository : IStockAdjustmentLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public StockAdjustmentLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockAdjustmentLine>> GetAsync(int stockAdjustmentId)
        {
            var result = await _context.StockAdjustmentLines
                            .Include(p => p.Product)
                            .Include(p => p.UnitOfMeasure)
                            .Where(p => p.StockAdjustmentId == stockAdjustmentId).ToListAsync();

            return result;
        }

        public async Task SaveAsync(StockAdjustmentLine stockAdjustmentLine)  
        {
            var line = await _context.StockAdjustmentLines.Include(ql => ql.StockAdjustment).FirstAsync(ql => ql.StockAdjustmentLineId == stockAdjustmentLine.StockAdjustmentLineId);

            line.ModifiedUserId = stockAdjustmentLine.ModifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var line = await _context.StockAdjustmentLines.FirstAsync(p => p.StockAdjustmentLineId == id);
            _context.StockAdjustmentLines.Remove(line);
            await _context.SaveChangesAsync();
        }
    }
}
