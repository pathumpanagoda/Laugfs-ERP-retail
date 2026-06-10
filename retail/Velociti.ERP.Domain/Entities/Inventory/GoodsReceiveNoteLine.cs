using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class GoodsReceiveNoteLine
    {
        public string GeneratedId { get; set; }
        public int GoodsReceiveNoteLineId { get; set; }
        public int? GoodsReceiveNoteId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? ReceivedQuantity { get; set; }
        public decimal? TotalReceivedQuantity { get; set; }
        public decimal? QCPassedQuantity { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int? TaxGroupId { get; set; }
        public bool? IsDisableTaxGroup { get; set; }  
        public string TaxGroupName { get; set; }
        public decimal? Price { get; set; }
        public decimal? DiscountPct { get; set; }
        public decimal? Tolerance { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? TaxValue { get; set; }
        public decimal? ApportionedValue { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? UnitCost { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ProductExpiryDate { get; set; }
        public DateTime? WarrantyDate { get; set; }
        public string LotNumber { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }
        public byte? ProductNatureEnum { get; set; }
    }
}
