using System;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class StockCountSheetLine
    {
        public int StockCountSheetLineId { get; set; }
        public int StockCountSheetId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductBrand { get; set; }
        public string BaseUOM { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUOM { get; set; }
        public int? OpeningStockQuantity { get; set; }
        public int? TransferredQuantity { get; set; }
        public int? TotalStockQuantity { get; set; }
        public int? RemainingQuantity { get; set; }
        public int? VarianceQuantity { get; set; }
        public int? FreeIssuesQuantity { get; set; }
        public int? SoldQuantity { get; set; }
        public string PriceList { get; set; }
        public decimal? Price { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? NetValue { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

    }
}
