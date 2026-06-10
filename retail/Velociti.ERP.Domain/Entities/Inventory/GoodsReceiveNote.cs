using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class GoodsReceiveNote : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            SentToQC = 3,
            Cancelled = 4,
            Completed = 5,
            Reversed = 6,
            Approved = 7,
            Rejected = 8,
            PendingApproval = 9,
            ConvertedToSC = 10
        }

        public int GoodsReceiveNoteId { get; set; }
        public int? CompanyId { get; set; }
        public int? DepartmentId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? LoanOrderId { get; set; }
        public int? SupplierId { get; set; }
        public int? SupplementaryManufacturerId { get; set; }
        public int? CustomerId { get; set; }
        public string SupplierAddress { get; set; }
        public string ShippingAddress { get; set; }
        public string SupplierName { get; set; }
        public string CustomerName { get; set; }
        public string SupplementaryManufacturerName { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? PostDate { get; set; }
        public string RefDocNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public byte? RefDocTypeEnum { get; set; }
        public string StatusName { get; set; }
        public string SupplierReference { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public int? ShipmentPackingMethodId { get; set; }
        public string TermsAndConditionsId { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public DateTime? ShipmentOriginatedDate { get; set; }
        public int? ShipmentOriginatedWeek { get; set; }
        public int? PaymentTermId { get; set; }
        public string PortOfShipment { get; set; }
        public string VehicleNo { get; set; }
        public string VesselNo { get; set; }
        public string ContainerNo { get; set; }
        public int? ShippingTermId { get; set; }
        public int? AccountId { get; set; }
        public decimal? GrossValueTotal { get; set; }
        public decimal? LineDiscTotal { get; set; }
        public decimal? DocDiscPct { get; set; }
        public decimal? DocDiscValue { get; set; }
        public decimal? TaxValueTotal { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? FinalValue { get; set; }  
        public decimal? UnpaidAmount { get; set; }  
        public string Remarks { get; set; }
        public byte? AssetTypeEnum { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public int? AssignedTxnWorkFlowId { get; set; }
        public int? TxnWorkFlowId { get; set; }
        public int? TxnWorkFlowLineId { get; set; }
        public int? ShipmentQualityControlId { get; set; }
        public bool IsGeneratedFromInboundSubContractOrder { get; set; }
        public decimal? FinalValueInBaseCurrency { get; set; }

        public IEnumerable<GoodsReceiveNoteLine> GoodsReceiveNoteLines { get; set; }
    }
}
