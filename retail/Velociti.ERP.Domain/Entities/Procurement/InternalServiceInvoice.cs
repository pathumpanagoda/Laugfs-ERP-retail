using System;
using System.Collections.Generic;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class InternalServiceInvoice : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
            Reversed = 4
        }
        public int InternalServiceInvoiceId { get; set; }
        public int CompanyId { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }  
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime? PostDate { get; set; }
        public string RefDocNumber { get; set; }
        public decimal? Cost { get; set; }
        public string Reason { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public IEnumerable<InternalServiceInvoiceLine> InternalServiceInvoiceLines { get; set; }
        public IEnumerable<InternalServiceInvoiceLineDetail> internalServiceInvoiceLineDetails { get; set; }  
        public IEnumerable<ServiceInvoiceMatarialRequestNote> ServiceInvoiceMatarialRequestNotes { get; set; }
        public int? DepartmentId { get; set; }
    }
}
