using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ShipmentQualityControlLine
    {
        public int ShipmentQualityControlLineId { get; set; }
        public int? ShipmentQualityControlId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public decimal? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public decimal? RejectedQuantity { get; set; }
        public int? RejectReasonId { get; set; }
        public string RejectReasonName { get; set; }
        public string SerialNumber { get; set; }
        public int? SerialNo { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ProductExpiryDate { get; set; }
        public string LotNumber { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }
    }
}
