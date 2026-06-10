using System;
using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class GDNsViewModel    
    {
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerReference { get; set; }  
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public string DocUnitOfMeasureName { get; set; }

    }
}