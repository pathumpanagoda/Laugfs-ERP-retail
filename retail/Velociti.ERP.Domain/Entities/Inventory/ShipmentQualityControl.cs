using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ShipmentQualityControl : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
            Reversed = 4,
            Converted = 5,
            SubmittedForCosting = 6
        }

        public int ShipmentQualityControlId { get; set; }
        public int? CompanyId { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? GoodsReceiveNoteId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? LoanOrderId { get; set; }
        public int? SupplierId { get; set; }
        public int? SupplementaryManufacturerId { get; set; }
        public int? CustomerId { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string CustomerName { get; set; }
        public string DocNumber { get; set; }
        public string RefDocNumber { get; set; }
        public byte? RefDocTypeEnum { get; set; }
        public byte? GDNRefDocTypeEnum { get; set; }
        public byte? ReturnTypeEnum { get; set; }
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public string Remarks { get; set; }
        public bool CanConvertToGDN { get; set; }
        public byte? AssetTypeEnum { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public bool? IsFromInboundSubContractOrder { get; set; }
        public bool CanSubmitForStock { get; set; }
        public bool CanSubmitForCosting { get; set; }

        public List<ShipmentQualityControlLine> shipmentQualityControlLines { get; set; }
    }
}
