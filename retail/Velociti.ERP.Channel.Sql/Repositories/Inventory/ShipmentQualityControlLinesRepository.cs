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
    public class ShipmentQualityControlLinesRepository : IShipmentQualityControlLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public ShipmentQualityControlLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShipmentQualityControlLine>> GetAsync(int shipmentQCId)
        {
            var result = await _context.ShipmentQualityControlLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Include(p => p.RejectReason)
                            .Where(p => p.ShipmentQualityControlId == shipmentQCId).ToListAsync();

            return result;
        }

        public async Task SaveAsync(ShipmentQualityControlLine shipmentQualityControlLine)
        {
            var line = await _context.ShipmentQualityControlLines.FindAsync(shipmentQualityControlLine.ShipmentQualityControlLineId);
            line.RejectedQuantity = shipmentQualityControlLine.RejectedQuantity;
            line.RejectReasonId = shipmentQualityControlLine.RejectReasonId;
            line.ProductExpiryDate = shipmentQualityControlLine.ProductExpiryDate;
            line.ModifiedUserId = shipmentQualityControlLine.ModifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
