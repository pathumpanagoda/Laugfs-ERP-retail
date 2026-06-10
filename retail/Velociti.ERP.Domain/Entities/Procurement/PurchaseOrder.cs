using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseOrder : AbstractDTO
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
            Shipped = 3,
            ReachedPort = 4,
            Cancelled = 5,
            Converted = 6,
            Closed = 7,
            Reversed = 8,
            Confirmed = 9,
            PendingApproval = 10,
            Approved = 11,
            Rejected = 12
        }

        public enum OrderType
        {
            Local = 1,
            Import = 2,
            Repair = 3,
            Other = 4,
            FixedAsset = 5
        }

        public enum AssetType
        {
            NA = 0,
            AssetPurchase = 1,
            AssetValueAddition = 2
        }

        public int PurchaseOrderId { get; set; }
        public int? CompanyId { get; set; }
        public int? PurchaseRequisitionNoteId { get; set; }
        public int? GoodsReceiveNoteId { get; set; }
        public string GRNDocNumber { get; set; }
        public int? QuotationId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }
        public string RefDocNumber { get; set; }
        [Column(TypeName = "date")]
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? AssetTypeEnum { get; set; }
        public byte? OrderTypeEnum { get; set; }
        public string TypeName { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public int? VersionNo { get; set; }
        [StringLength(50)]
        public string SupplierReference { get; set; }
        public int? CurrencyId { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal? ExchangeRate { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        [StringLength(255)]
        public string SupplierAddress { get; set; }
        [StringLength(255)]
        public string ShippingAddress { get; set; }
        public int? PaymentTermId { get; set; }
        [StringLength(50)]
        public string PortOfShipment { get; set; }
        public int? ShippingTermId { get; set; }
        public int? AccountId { get; set; }
        public int? ParentId { get; set; }
        public string PriceList { get; set; }
        public int? PriceListId { get; set; }
        public int? AssignedTxnWorkFlowId { get; set; }
        public int? TxnWorkFlowId { get; set; }
        public int? TxnWorkFlowLineId { get; set; }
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
        public int? ShipmentPackingMethodId { get; set; }
        [StringLength(255)]
        public string OrderTerms { get; set; }
        [StringLength(255)]
        public string Remarks { get; set; }
        public int? EmployeeId { get; set; }
        public string AodNumber { get; set; }
        public int? DepartmentId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? SubmittedDate { get; set; }
        public int? CreatedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpectedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public IEnumerable<PurchaseOrderLine> PurchaseOrderLines { get; set; }
        public IEnumerable<PurchaseOrderSalesInvoice> PurchaseOrderSalesInvoices { get; set; }
        public PurchaseOrderAdditionalCharge PurchaseOrderAdditionalCharge { get; set; }

    }
}