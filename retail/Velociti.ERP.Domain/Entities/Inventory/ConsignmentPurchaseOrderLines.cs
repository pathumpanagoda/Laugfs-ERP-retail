using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
   public class ConsignmentPurchaseOrderLines
    {
        public int ConsignmentPurchaseOrderLineId { get; set; }
        public int GeneratedId { get; set; }
        public int? ConsignmentStockTransferId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        [StringLength(50)]
        public string LotNumber { get; set; }
        [StringLength(50)]
        public string BatchNumber { get; set; }
        [StringLength(50)]
        public string SerialNumber { get; set; }

        public decimal? UnitPrice { get; set; }
        public decimal? GrossValue { get; set; }
        public int? UnitQuantity { get; set; }
        public string UnitOfMeasureName { get; set; }

        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public long? FromOnHandQuantityBaseUOM { get; set; }
        public long? ToOnHandQuantityBaseUOM { get; set; }
    }
}
