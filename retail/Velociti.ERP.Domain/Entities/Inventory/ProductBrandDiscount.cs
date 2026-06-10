using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ProductBrandDiscount
    {
        public int? ProductBrandDiscountId { get; set; }
        public int CompanyId { get; set; }
        public int? ProductBrandId { get; set; }
        public decimal? StockCountSheetDiscountPct { get; set; }
        public string BrandName { get; set; }
    }
}
