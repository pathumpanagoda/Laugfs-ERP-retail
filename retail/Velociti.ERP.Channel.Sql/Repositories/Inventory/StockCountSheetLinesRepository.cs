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
    public class StockCountSheetLinesRepository : IStockCountSheetLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public StockCountSheetLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockCountSheetLine>> GetLastSubmittedStockAsync(int warehouseId, int companyId)
        {
            IList<StockCountSheetLine> lines = new List<StockCountSheetLine>();
            var stockCountSheet = await _context.StockCountSheets.Where(s => s.SubmittedDate != null && s.WarehouseId == warehouseId && s.CompanyId == companyId).OrderByDescending(s => s.SubmittedDate).FirstOrDefaultAsync();
            if (stockCountSheet != null)
            {
                lines = await _context.StockCountSheetLines
                .Where(s => s.StockCountSheetId == stockCountSheet.StockCountSheetId)
                .ToListAsync();
            }
            return lines;
        }
        public async Task<IList<StockCountSheetLine>> GetStockCountSheetLinesByStockCountSheetIdAsync(int stockCountSheetId)
        {
            return await _context.StockCountSheetLines.Include(s => s.DocUnitOfMeasure).Where(s => s.StockCountSheetId == stockCountSheetId).ToListAsync();
        }
    }
}
