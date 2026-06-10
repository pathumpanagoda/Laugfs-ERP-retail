using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseOrderLine
    {
        public string GeneratedId { get; set; }
        public int PurchaseOrderLineId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int? PurchaseRequisitionNoteLineId { get; set; }
        public int? QuotationLineId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string RegistrationName { get; set; }
        public string ProductName { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public int? TaxGroupId { get; set; }
        public string TaxGroupName { get; set; }
        public decimal? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        [Column(TypeName = "date")]
        public DateTime? ExpectedDeliveryDate { get; set; }
        [Column(TypeName = "money")]
        public decimal? TargetRate { get; set; }
        public decimal? SupplierQuantity { get; set; }
        [Column(TypeName = "money")]
        public decimal? Price { get; set; }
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
        [Column(TypeName = "date")]
        public DateTime? DeliveryDate { get; set; }
        public int? DeliveryWeek { get; set; }
        public int? LeadDays { get; set; }
        [StringLength(50)]
        public string WarrantyPeriod { get; set; }
        [StringLength(255)]
        public string Remarks { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal? Tolerance { get; set; }
        public int? FixedAssetGroupId { get; set; }
        public int? FixedAssetRegisterId { get; set; }
        public int? FixedAssetId { get; set; }
        public bool? IsIndividualRegistryMech { get; set; }
        public bool? IsAcquisitionWithTax { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }

        public string RefDocNumber { get; set; }
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }
        public decimal? OnShipmentQuantity { get; set; }
        public long? BalanceQuantity { get; set; }
        public decimal? QCPassedQuantity { get; set; }

        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public decimal? LastPurchasePrice { get; set; }
        public virtual IEnumerable<PurchaseOrderLineDetail> PurchaseOrderLineDetails { get; set; }  

    }
}
