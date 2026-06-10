using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Common
{
    public class ShortList
    {
        public int? Id { get; set; }
        public string Description { get; set; }
        public string ProductCode { get; set; } 
        public decimal Price { get; set; }
        public int ProductId { get; set; }

    }
}
