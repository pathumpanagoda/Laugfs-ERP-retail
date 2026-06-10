using System;
using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class SalesOrderViewModel  
    {
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public string CustomerName { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string RequestingUom { get; set; }
        public int? Quantity { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public string Error { get; set; }

    }
}