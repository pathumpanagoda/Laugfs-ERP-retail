using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class ExchangeOrder : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Converted = 3,
            Reversed = 4,
            Cancelled = 5,
            PendingApproval = 6,
            Approved = 7,
            Rejected = 8
        }

        public int ExchangeOrderId { get; set; }
        public int? CompanyId { get; set; }
        public int? SupplierId { get; set; }
        public int? DepartmentId { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public int? GoodsReceiveNoteId { get; set; }
        [StringLength(50)]
        public string RefDocNumber { get; set; }
        [StringLength(255)]
        public string DeliveryAddress { get; set; }
        [StringLength(255)]
        public string SupplierAddress { get; set; }
        public int? ShipmentPackingMethodId { get; set; }
        [StringLength(255)]
        public string PortOfShipment { get; set; }
        public byte? ShippingTermEnum { get; set; }
        [StringLength(1000)]
        public string Remarks { get; set; }
        public int? AssignedTxnWorkFlowId { get; set; }
        public int? TxnWorkFlowId { get; set; }
        public int? TxnWorkFlowLineId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public string SupplierName { get; set; }
        public string ShipmentPackingMethodName { get; set; }
        public string GoodsReceiveNoteDocNumber { get; set; }
        public string ShippingTermName { get; set; }
        //public GoodsReceiveNote GoodsReceiveNote { get; set; }
        //public virtual SupportData ShipmentPackingMethod { get; set; }
        //public virtual Supplier Supplier { get; set; }
        public IEnumerable<ExchangeOrderLine> ExchangeOrderLines { get; set; }
    }
}
