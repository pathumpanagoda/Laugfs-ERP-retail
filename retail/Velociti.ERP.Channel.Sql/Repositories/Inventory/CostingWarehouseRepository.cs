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
    public class CostingWarehouseRepository : ICostingWarehouseRepository
    {
        private readonly MarangoniERPContext _context;

        public CostingWarehouseRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task UpdateRangeAsync(IEnumerable<CostingWarehous> costingWarehouses, int? modifiedUserId)
        {
            foreach (var costingWarehouse in costingWarehouses)
            {
                costingWarehouse.ModifiedUserId = modifiedUserId;

                _context.CostingWarehouses.Attach(costingWarehouse);

                var entry = _context.Entry(costingWarehouse);
                entry.Property(p => p.ApportionedPct).IsModified = true;
                entry.Property(p => p.ApportionedValue).IsModified = true;
                entry.Property(p => p.ModifiedUserId).IsModified = true;
                entry.Property(p => p.FinalValue).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CostingWarehous>> GetByHeaderAsync(int shipmentCostId)
        {
            return await _context.CostingWarehouses.Where(wh => wh.ShipmentCostId == shipmentCostId)
                                                   .Include(wh => wh.GoodsReceiveNoteLine.GoodsReceiveNoteLineDetails)
                                                   .Include(wh => wh.Product)
                                                   .AsNoTracking()
                                                   .ToListAsync();
        }
    }
}
