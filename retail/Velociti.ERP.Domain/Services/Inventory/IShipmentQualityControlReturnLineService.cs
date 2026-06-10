using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IShipmentQualityControlReturnLineService
    {
        Task<IEnumerable<ShipmentQualityControlReturnLine>> GetAsync(int shipmentQCReturnId, int companyId);
        Task SaveAsync(ShipmentQualityControlReturnLine shipmentQualityControlReturnLine);
        Task SaveListAsync(List<ShipmentQualityControlReturnLine> shipmentQualityControlReturnLines);  
    }
}
