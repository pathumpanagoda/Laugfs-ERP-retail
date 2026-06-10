using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class ProductDy
    {
        public int ProductDieId { get; set; }
        public int? CompanyId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? DieId { get; set; }
        public string DieName { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public List<string> ProductIds { get; set; }
    }
}
