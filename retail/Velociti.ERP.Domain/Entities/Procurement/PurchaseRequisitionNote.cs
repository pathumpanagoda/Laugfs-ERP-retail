using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseRequisitionNote : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Converted = 3,
            Cancelled = 4,
            Reversed = 5
        }

        public int PurchaseRequisitionNoteId { get; set; }
        public string DocNumber { get; set; }
        public DateTime? DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public int? CompanyId { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public int? RequestReasonId { get; set; }
        public string RequestReason { get; set; }
        public string Remarks { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public IEnumerable<PurchaseRequisitionNoteLine> PurchaseRequisitionNoteLines { get; set; }
    }
}
