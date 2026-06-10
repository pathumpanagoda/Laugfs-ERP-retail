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
    public class ShipmentQualityControlReturnLinesRepository : IShipmentQualityControlReturnLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public ShipmentQualityControlReturnLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShipmentQualityControlReturnLine>> GetAsync(int shipmentQCReturnId)
        {
            var result = await _context.ShipmentQualityControlReturnLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Where(p => p.ShipmentQualityControlReturnId == shipmentQCReturnId).ToListAsync();

            return result;
        }

        public async Task SaveAsync(ShipmentQualityControlReturnLine shipmentQualityControlReturnLine)
        {
            var line = await _context.ShipmentQualityControlReturnLines.FindAsync(shipmentQualityControlReturnLine.ShipmentQualityControlReturnLineId);
            line.RejectedQuantity = shipmentQualityControlReturnLine.RejectedQuantity;
            line.RejectReasonId = shipmentQualityControlReturnLine.RejectReasonId;
            line.ModifiedUserId = shipmentQualityControlReturnLine.ModifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
