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
    public class ShipmentCostLineRepository : IShipmentCostLineRepository
    {
        private readonly MarangoniERPContext _context;

        public ShipmentCostLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(ShipmentCostLine shipmentCostLine)
        {
            if(shipmentCostLine.ShipmentCostLineId == default)
            {
                shipmentCostLine.CreationDate = DateTime.Now;

                await _context.ShipmentCostLines.AddAsync(shipmentCostLine);
            }
            else
            {
                _context.ShipmentCostLines.Attach(shipmentCostLine);

                var entry = _context.Entry(shipmentCostLine);
                entry.Property(p => p.ChargeGroupId).IsModified = true;
                entry.Property(p => p.ChargeValue).IsModified = true;
                entry.Property(p => p.ChargeValueInBaseCurrency).IsModified = true;
                entry.Property(p => p.NatureEnum).IsModified = true;
                entry.Property(p => p.IsAllocated).IsModified = true;
                entry.Property(p => p.ExchangeRate).IsModified = true;
                entry.Property(p => p.CurrencyId).IsModified = true;
                entry.Property(p => p.ModifiedUserId).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ShipmentCostLine>> GetByHeaderIdAsync(int shipmentCostId)
        {
            return await _context.ShipmentCostLines.Where(l => l.ShipmentCostId == shipmentCostId)
                                                   .Include(l => l.ChargeGroup)
                                                   .Include(l => l.Currency)
                                                   .Include(l => l.PaymentAdviceLines)
                                                        .ThenInclude(h => h.PaymentAdvice)
                                                   //.Include(l => l.ShipmentCost)
                                                   // .ThenInclude(h => h.PaymentAdvices)
                                                   .AsNoTracking()
                                                   .ToListAsync();
        }

        public async Task RemoveAsync(ShipmentCostLine shipmentCostLine)
        {
            _context.ShipmentCostLines.Remove(shipmentCostLine);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ShipmentCostLine>> GetByShipmentCostLineIds(IEnumerable<int> shipmentCostLineIds)
        {
            return await _context.ShipmentCostLines.Include(li => li.ShipmentCost)
                                                   .Where(li => shipmentCostLineIds.Contains(li.ShipmentCostLineId))
                                                   .AsNoTracking()
                                                   .ToListAsync();
        }
    }
}
