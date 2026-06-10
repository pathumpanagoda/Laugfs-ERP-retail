using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class GoodsDispatchNote : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
            ConvertToInvoice = 4,
            ConvertToGRN = 5,
            Reversed = 6,
            ConvertToPackingList = 7,
            PendingApproval = 8,
            Approved = 9,
            Rejected = 10,
            Pending = 11,
            Completed = 12,
            InProgress = 13,
        }

        public int GoodsDispatchNoteId { get; set; }
        public int? CompanyId { get; set; }
        public int? LoanOrderId { get; set; }
        public int? SalesOrderId { get; set; }
        public int? LoadingPlanId { get; set; }
        public int? PurchaseReturnId { get; set; }
        [StringLength(50)]
        public string RefDocNumber { get; set; }
        public byte? RefDocTypeEnum { get; set; }
        public byte? RefTypeEnum { get; set; }
        public byte? OrderType { get; set; }
        public string SupplementaryManufacturerName { get; set; }
        public int? CustomerId { get; set; }
        [StringLength(50)]
        public string CustomerReference { get; set; }
        public int? SupplierId { get; set; }
        public int? SalesInvoiceId { get; set; }
        public int? DepartmentId { get; set; }
        public int? SalesInvoiceDepartmentId { get; set; }
        [Required]
        [StringLength(50)]
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public byte? StatusEnum { get; set; }
        [StringLength(50)]
        public string InvoiceNumber { get; set; }
        [StringLength(255)]
        public string ShippingAddress { get; set; }
        [StringLength(255)]
        public string CustomerAddress { get; set; }
        public int? ShipmentPackingMethodId { get; set; }
        [StringLength(255)]
        public string TermsAndConditions { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int? TaxGroupId { get; set; }
        public int? PaymentTermId { get; set; }
        [StringLength(255)]
        public string PortOfShipment { get; set; }
        [StringLength(50)]
        public string VehicleNo { get; set; }
        [StringLength(50)]
        public string VesselNo { get; set; }
        [StringLength(50)]
        public string ContainerNo { get; set; }
        public int? ShippingTermId { get; set; }
        public decimal GrossValueTotal { get; set; }
        public decimal LineDiscTotal { get; set; }
        public decimal DocDiscPct { get; set; }
        public decimal DocDiscValue { get; set; }
        public decimal TaxValueTotal { get; set; }
        public decimal NetValue { get; set; }
        public decimal? FinalValue { get; set; }  
        [StringLength(1000)]
        public string Remarks { get; set; }
        [StringLength(50)]
        public string Aodnumber { get; set; }
        [StringLength(50)]
        public string SealNumber { get; set; }
        public string TimeOut { get; set; }
        [StringLength(20)]
        public string DriverName { get; set; }
        [StringLength(20)]
        public string DriverId { get; set; }
        [StringLength(50)]
        public string Reason { get; set; }
        public int? AssignedTxnWorkFlowId { get; set; }
        public int? TxnWorkFlowId { get; set; }
        public int? TxnWorkFlowLineId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public string CurrencyName { get; set; }
        public string CustomerCode { get; set; }  
        public string CustomerName { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public string ShipmentPackingMethodName { get; set; }
        public string ShippingTermName { get; set; }
        public string PaymentTermName { get; set; }
        public string SupplierName { get; set; }
        public string TaxGroupName { get; set; }
        public string StatusName { get; set; }
        public bool CanAddLines { get; set; }
        //public Company Company { get; set; }
        //public Currency Currency { get; set; }
        //public Customer Customer { get; set; }
        //public LoanOrder LoanOrder { get; set; }
        //public SupportData PaymentTerm { get; set; }
        //public PurchaseReturn PurchaseReturn { get; set; }
        //public SalesOrder SalesOrder { get; set; }
        //public SupportData ShipmentPackingMethod { get; set; }
        //public SupportData ShippingTerm { get; set; }
        //public Supplier Supplier { get; set; }
        //public TaxGroup TaxGroup { get; set; }
        public IEnumerable<GoodsDispatchNoteLine> GoodsDispatchNoteLines { get; set; }
    }
}
