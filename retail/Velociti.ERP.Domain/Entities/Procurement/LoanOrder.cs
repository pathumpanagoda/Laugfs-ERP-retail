using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class LoanOrder: AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Converted = 3,
            Cancelled = 4,
            Completed = 5,
            ConvertedToGDN = 6,
            Reversed = 7,
            Dispatched = 8,
            Recovered = 9,
            Received = 10
        }

        public int LoanOrderId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }
        public DateTime? DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public int? CompanyId { get; set; }
        public int? SupplementaryManufacturerId { get; set; }
        [StringLength(50)]
        public string RefDocNumber { get; set; }
        public int? PurchaseOrderId { get; set; }
        [StringLength(1000)]
        public string Description { get; set; }
        [StringLength(255)]
        public string DeliveryAddress { get; set; }
        [StringLength(255)]
        public string SupplierAddress { get; set; }
        public int? ShipmentPackingMethodId { get; set; }
        [StringLength(255)]
        public string LoanTerms { get; set; }
        public string PackingMethod { get; set; }
        public string PucharseOrderDocNumber { get; set; }
        public string ShipmentPackingMethod { get; set; }
        public string SupplementaryManufacturerDescription { get; set; }

        public DateTime? DeliveryDate { get; set; }
        public int? DeliveryWeek { get; set; }

        public DateTime? RepaymentDueDate { get; set; }

        public DateTime? CreationDate { get; set; }
     
        public DateTime? SubmittedDate { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public IEnumerable<LoanOrderLine> LoanOrderLines { get; set; }
        public int? DepartmentId { get; set; }
    }
}
