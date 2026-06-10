using System;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class AppSetting
    {
        public int AppSettingsId { get; set; }
        public int? CompanyId { get; set; }
        public string TouchScreenPin { get; set; }
        public bool? TaxInclusivePricing { get; set; }
        public decimal? StockCountSheetDiscountPct { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public int? ModifiedUserId { get; set; }
    }
    
}
