using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IShipmentQualityControlLinesRepository
    {
        Task<IEnumerable<ShipmentQualityControlLine>> GetAsync(int shipmentQCId);
        Task SaveAsync(ShipmentQualityControlLine shipmentQualityControlLine);
    }
}
