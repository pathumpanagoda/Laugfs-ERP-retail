using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class QuotationLine
    {
        public int QuotationLineId { get; set; }
        public int? QuotationId { get; set; }
        public int? PurchaseRequisitionNoteLineId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public int? TaxGroupId { get; set; }
        public decimal? Quantity { get; set; }
        public int? QuantityInBase { get; set; }
        [Column(TypeName = "date")]
        public DateTime? ExpectedDeliveryDate { get; set; }
        [Column(TypeName = "money")]
        public decimal? TargetRate { get; set; }
        public decimal? SupplierQuantity { get; set; }
        public decimal Price { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal? DiscountPct { get; set; }
        [Column(TypeName = "money")]
        public decimal? DiscountValue { get; set; }
        [Column(TypeName = "money")]
        public decimal? GrossValue { get; set; }
        [Column(TypeName = "money")]
        public decimal? TaxValue { get; set; }
        [Column(TypeName = "money")]
        public decimal? NetValue { get; set; }
        public decimal? TargetRateGrossValue { get; set; }
        [Column(TypeName = "date")]
        public DateTime? DeliveryDate { get; set; }
        public int? DeliveryWeek { get; set; }
        public int? LeadDays { get; set; }
        [StringLength(50)]
        public string WarrantyPeriod { get; set; }
        [StringLength(255)]
        public string Remarks { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }
        public UnitOfMeasure BaseUnitOfMeasure { get; set; }
        public UnitOfMeasure DocUnitOfMeasure { get; set; }
        public Product Product { get; set; }
        public PurchaseRequisitionNoteLine PurchaseRequisitionNoteLine { get; set; }

        public string ReferenceDocNumber { get; set; }
        public QuotationHeader QuotationHeader { get; set; }
        public int OnHandQuantity { get; set; }
        //public Quotation Quotation { get; set; }
        // public TaxGroup TaxGroup { get; set; }
    }
}
