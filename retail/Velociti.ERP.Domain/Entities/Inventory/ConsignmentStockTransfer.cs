using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ConsignmentStockTransfer : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Converted = 3,
            Cancelled = 4,
            PendingApproval = 5,
            Rejected = 6,
            Approved = 7
        }

        public int ConsignmentStockTransferId { get; set; }
        public int? CompanyId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }

        public DateTime DocDate { get; set; }
        public string Aodnumber { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public int? FromWarehouseId { get; set; }
        public string FromWarehouseName { get; set; }
        public string ToWarehouseName { get; set; }
        public string StatusName { get; set; }
        public int? ToWarehouseId { get; set; }
        [StringLength(255)]
        public string VehicleDetails { get; set; }
        [StringLength(1000)]
        public string Remarks { get; set; }

        public DateTime? CreationDate { get; set; }

        public DateTime? SubmittedDate { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public IEnumerable<ConsignmentStockTransferLine> ConsignmentStockTransferLines { get; set; }
        public int? DepartmentId { get; set; }
    }
}
