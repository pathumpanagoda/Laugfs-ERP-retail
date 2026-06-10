using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Data;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class StockTransferReceiptLinesRepository : IStockTransferReceiptLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public StockTransferReceiptLinesRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.StockTransferReceiptLine>> GetAsync(int stockTransferReceiptId)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Inventory.StockTransferReceiptLine>("GetStockTransferReceiptLines",
                        new { StockTransferReceiptId = stockTransferReceiptId },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task SaveAsync(StockTransferReceiptLine stockTransferReceiptLine)  
        {
            var line = await _context.StockTransferReceiptLines.Include(ql => ql.StockTransferReceipt).FirstAsync(ql => ql.StockTransferReceiptLineId == stockTransferReceiptLine.StockTransferReceiptLineId);

            line.ModifiedUserId = stockTransferReceiptLine.ModifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var line = await _context.StockTransferReceiptLines.FirstAsync(p => p.StockTransferReceiptLineId == id);
            _context.StockTransferReceiptLines.Remove(line);
            await _context.SaveChangesAsync();
        }
    }
}
