using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class InternalServiceInvoiceLineDetail
    {
        public string GeneratedId { get; set; }
        public int InternalServiceInvoiceLineDetailId { get; set; }
        public int? InternalServiceInvoiceLineId { get; set; }
        public string InternalServiceInvoiceLineGeneratedId { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }  
        public int? Quantity { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasure { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
