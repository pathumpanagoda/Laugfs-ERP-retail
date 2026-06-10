using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class Quotation : AbstractDTO
    {
        public enum Type
        {
            Normal = 1,
            Service = 2
        }

        public enum Status
        {
            New = 1,
            Submitted = 2,
            Confirmed = 3,
            Reversed = 4,
            Converted = 5,
            Cancelled = 6,
            Complete = 7,
            PendingApproval = 8,
            Approved = 9,
            Rejected = 10
        }

        public int QuotationId { get; set; }
        public int? CompanyId { get; set; }
        public int? PurchaseRequisitionNoteId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }
        [Column(TypeName = "date")]
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public string TypeName { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public int? VersionNo { get; set; }
        public int? CurrencyId { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal? ExchangeRate { get; set; }
        [StringLength(255)]
        public string Remarks { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        [StringLength(255)]
        public string SupplierAddress { get; set; }
        public int? PaymentTermId { get; set; }
        [StringLength(50)]
        public string PortOfShipment { get; set; }
        public int? ShippingTermId { get; set; }
        public int? AccountId { get; set; }
        public int? ParentId { get; set; }
        [Column(TypeName = "money")]
        public decimal? GrossValueTotal { get; set; }
        [Column(TypeName = "money")]
        public decimal? LineDiscTotal { get; set; }
        [Column(TypeName = "money")]
        public decimal? DocDiscPct { get; set; }
        [Column(TypeName = "money")]
        public decimal? DocDiscValue { get; set; }
        [Column(TypeName = "money")]
        public decimal? TaxValueTotal { get; set; }
        [Column(TypeName = "money")]
        public decimal? NetValue { get; set; }
        public decimal? FinalValue { get; set; }  
        public int? AssignedTxnWorkFlowId { get; set; }
        public int? TxnWorkFlowId { get; set; }
        public int? TxnWorkFlowLineId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? SubmittedDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public int? CreatedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }

        public decimal TargetRateGrossValueTotal { get; set; }
        public IEnumerable<QuotationLine> QuotationLines { get; set; }
        public int? DepartmentId { get; set; }
    }
}
