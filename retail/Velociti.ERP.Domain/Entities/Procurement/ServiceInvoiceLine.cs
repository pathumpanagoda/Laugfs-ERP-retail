using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class ServiceInvoiceLine
    {
        public int ServiceInvoiceLineId { get; set; }
        public int? ServiceInvoiceId { get; set; }
        public int? ServiceOrderLineId { get; set; }
        public int? ProductId { get; set; }
        public DateTime? ServiceDate { get; set; }
        public int? TaxGroupId { get; set; }
        public decimal? Price { get; set; }
        public decimal? DiscountPct { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? TaxValue { get; set; }
        public decimal? NetValue { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string TaxGroupName { get; set; }
        //public Product Product { get; set; }
    }
}
