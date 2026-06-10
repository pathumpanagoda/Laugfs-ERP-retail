using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class ProfileBuildingWarehouseProduct
    {
        public int ProfileBuildingWarehouseProductId { get; set; }
        public int? MachineId { get; set; }
        public int? WarehouseProductId { get; set; }
        public int? SequenceNumber { get; set; }
    }
}
