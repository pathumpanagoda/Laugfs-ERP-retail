using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class InternalDispatch : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Completed = 3,
            Cancelled = 4,
            Reversed = 5,
            Accepted = 6
        }

        public int InternalDispatchId { get; set; }
        public int? MaterialRequisitionNoteId { get; set; }
        public int? CompanyId { get; set; }
        public int? DepartmentId { get; set; }
        public int? EmployeeId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public string RefDocNumber { get; set; }
        public DateTime? RequestedDate { get; set; }
        public DateTime? PostDate { get; set; }
        public byte? StatusEnum { get; set; }
        public int? DeliveryWarehouseId { get; set; }
        public int? RequestReasonId { get; set; }
        [StringLength(1000)]
        public string Remarks { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? TxnWorkFlowId { get; set; }
        public int? TxnWorkFlowLineId { get; set; }

        //public Warehous DeliveryWarehouse { get; set; }
        //public Department Department { get; set; }
        //public MaterialRequisitionNote MaterialRequisitionNote { get; set; }
        //public SupportData RequestReason { get; set; }
        //public IEnumerable<InternalDispatchLine> InternalDispatchLines { get; set; }

        public string StatusName { get; set; }
        public string DeliveryWarehouseName { get; set; }
        public string DepartmentName { get; set; }
        public string ReasonName { get; set; }
        public string EmployeeName { get; set; }
        public MaterialRequisitionNote MaterialRequisitionNote { get; set; }
    }
}
