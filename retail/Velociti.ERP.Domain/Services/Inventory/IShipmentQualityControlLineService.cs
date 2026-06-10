using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IShipmentQualityControlLineService
    {
        Task<IEnumerable<ShipmentQualityControlLine>> GetAsync(int shipmentQCId, int companyId);
        Task SaveAsync(ShipmentQualityControlLine shipmentQualityControlLine);
        Task SaveListAsync(List<ShipmentQualityControlLine> shipmentQualityControlLines);
    }
}
