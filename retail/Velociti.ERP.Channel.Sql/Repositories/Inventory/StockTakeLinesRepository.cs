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
    public class StockTakeLinesRepository : IStockTakeLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public StockTakeLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.StockTakeLine>> GetAsync(int stockTakeId)
        {
            var result = from q in _context.StockTakeLines
                         join p in _context.Products on q.ProductId equals p.ProductId
                         join w in _context.UnitOfMeasures on q.UnitOfMeasureId equals w.UnitOfMeasureId into w_join
                         from w in w_join.DefaultIfEmpty()
                         where q.StockTakeId == stockTakeId
                         select new Domain.Entities.Inventory.StockTakeLine
                         {
                             StockTakeId = q.StockTakeId,
                             StockTakeLineId = q.StockTakeLineId,
                             ProductId = q.ProductId,
                             ProductName = p.ProductDescription,
                             LotNumber = q.LotNumber,
                             BatchNumber = q.BatchNumber,
                             SerialNumber = q.SerialNumber,
                             UnitCost = q.UnitCost,
                             UnitOfMeasureId = q.UnitOfMeasureId,
                             UnitOfMeasureName = w.UnitOfMeasure1,
                             AllocatedQuantity = q.AllocatedQuantity,
                             OnHandQuantity = q.OnHandQuantity,
                             PhysicalQuantity = q.PhysicalQuantity,
                             ExpiryDate = q.ExpiryDate,
                             Remarks = q.Remarks
                         };

            return await result.ToListAsync();
        }
    }
}
