using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IShipmentQualityControlReturnLinesRepository
    {
        Task<IEnumerable<ShipmentQualityControlReturnLine>> GetAsync(int shipmentQCReturnId); 
        Task SaveAsync(ShipmentQualityControlReturnLine shipmentQualityControlReturnLine);
    }
}
