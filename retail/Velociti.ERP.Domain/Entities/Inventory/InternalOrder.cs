using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class InternalOrder : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
            Reversed = 4,
            Converted = 5
        }

        public int InternalOrderId { get; set; }
        public int EmployeeId { get; set; }
        public int? CompanyId { get; set; }
        public string EmployeeName { get; set; }  
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }  
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime ExpectedDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public string RefDocNumber { get; set; }
        public int? RequestReasonId { get; set; }
        public string RequestReasonName { get; set; }    
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public virtual IEnumerable<InternalOrderLine> InternalOrderLines { get; set; }  
    }
}
