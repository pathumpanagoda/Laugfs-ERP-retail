using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ShipmentQualityControlReturnLine  
    {
        public int ShipmentQualityControlReturnLineId { get; set; }
        public int? ShipmentQualityControlReturnId { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }  
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }  
        public decimal? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }  
        public int? RejectedQuantity { get; set; }
        public int? RejectReasonId { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ProductExpiryDate { get; set; }
        public string LotNumber { get; set; }
        public int? TaxGroupId { get; set; }
        public string TaxGroupName { get; set; }
        public decimal? Price { get; set; }
        public decimal? DiscountPct { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? TaxValue { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? UnitCost { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
