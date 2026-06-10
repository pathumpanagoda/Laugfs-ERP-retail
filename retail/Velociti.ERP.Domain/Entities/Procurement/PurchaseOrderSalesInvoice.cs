using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseOrderSalesInvoice : AbstractDTO  
    {
        public int PurchaseOrderSalesInvoiceId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int SalesInvoiceId { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

    }
}
