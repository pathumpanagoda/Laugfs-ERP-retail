using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class BundleProduct : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3
        }

        public int BundleProductId { get; set; }
        public string DocNumber { get; set; }
        public int? CompanyId { get; set; }
        public byte? StatusEnum { get; set; }
        public DateTime DocDate { get; set; }
        public int? ProductId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public int? Quantity { get; set; }
        public int? WarehouseId { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string DocUnitOfMeasureName { get; set; }
        public string ProductName { get; set; }
        public string WarehouseName { get; set; }
        public string StatusName { get; set; }

        public IEnumerable<BundleProductLine> BundleProductLines { get; set; }
    }
}
