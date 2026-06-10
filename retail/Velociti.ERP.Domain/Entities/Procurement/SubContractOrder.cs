using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class SubContractOrder : AbstractDTO
    {
        public enum Type
        {
            InBound = 1,
            OutBound = 2
        }

        public enum Status
        {
            New = 1,
            Submitted = 2,
            Converted = 3,
            Cancelled = 4
        }

        public int SubContractOrderId { get; set; }
        public int? CompanyId { get; set; }
        public int? SupplierId { get; set; }
        public int? CustomerId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        [StringLength(50)]
        public string RefDocNumber { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        [StringLength(255)]
        public string DeliveryAddress { get; set; }
        [StringLength(1000)]
        public string Remarks { get; set; }
        public int? ProductId { get; set; }
        public int? BillOfMaterialId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public int? Quantity { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public string CustomerName { get; set; }
        public string SupplierName { get; set; }

        //public Customer Customer { get; set; }
        //public Supplier Supplier { get; set; }
        public IEnumerable<SubContractOrderLine> SubContractOrderLines { get; set; }
        public int? DepartmentId { get; set; }
    }
}
