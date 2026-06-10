using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ProductPackingMethod
    {
        public int ProductPackingMethodId { get; set; }
        public int? ProductId { get; set; }
        public int? ShipmentPackingMethodId { get; set; }
        public int? UnitQty { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string PackingMethodName { get; set; }
    }
}
