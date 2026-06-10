using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class InternalDispatchLineDetail
    {
        public int InternalDispatchLineDetailId { get; set; }
        public int? InternalDispatchLineId { get; set; }
        public int? ProductId { get; set; }
        [StringLength(50)]
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public decimal? Quantity { get; set; }
        public int? QuantityInBase { get; set; }
        public int? OnHandQuantity { get; set; }
    }
}
