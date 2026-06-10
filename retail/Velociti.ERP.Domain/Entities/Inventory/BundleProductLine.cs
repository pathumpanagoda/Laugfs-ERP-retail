using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class BundleProductLine
    {
        public int BundleProductLineId { get; set; }
        public int? BundleProductId { get; set; }
        public int? ProductId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public int? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        [StringLength(50)]
        public string SerialNumber { get; set; }
        [StringLength(50)]
        public string BatchNumber { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string DocUnitOfMeasureName { get; set; }
        public string ProductName { get; set; }
    }
}
