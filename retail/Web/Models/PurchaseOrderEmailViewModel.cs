using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Models
{
    public class PurchaseOrderEmailViewModel
    {
        public int Id { get; set; }
        public string DocNumber { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierEmail { get; set; }
    }
}