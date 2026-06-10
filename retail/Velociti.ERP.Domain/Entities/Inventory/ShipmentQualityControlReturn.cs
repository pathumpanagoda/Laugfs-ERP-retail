using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ShipmentQualityControlReturn : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
            Reversed = 4
        }

        public int ShipmentQualityControlReturnId { get; set; }
        public int? CompanyId { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public string CurrencyName { get; set; }  
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int? ShipmentQualityControlId { get; set; }
        public int? GoodsReceiveNoteId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? LoanOrderId { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierCode { get; set; }  
        public int? SupplementaryManufacturerId { get; set; }
        public string SupplementaryManufacturerName { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public string RefDocNumber { get; set; }
        public string Reference { get; set; }
        public string DeliveryAddress { get; set; }
        public string SupplierAddress { get; set; }
        public virtual IEnumerable<ShipmentQualityControlReturnLine> ShipmentQualityControlReturnLines { get; set; }
        public int? DepartmentId { get; set; }
    }
}
