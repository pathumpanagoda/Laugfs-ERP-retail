using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class InternalServiceInvoiceLine  
    {
        public string GeneratedId { get; set; }
        public int InternalServiceInvoiceLineId { get; set; }
        public int? InternalServiceInvoiceId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public DateTime? ServiceDate { get; set; }
        public int Duration { get; set; }
        public byte? ComponentEnum { get; set; }
        public string ComponentName { get; set; }  
        public decimal? Cost { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public virtual IEnumerable<InternalServiceInvoiceLineDetail> InternalServiceInvoiceLineDetails { get; set; }
    }
}
