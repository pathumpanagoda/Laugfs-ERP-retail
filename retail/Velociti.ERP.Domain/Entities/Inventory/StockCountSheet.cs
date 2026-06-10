using System;
using System.Collections.Generic;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class StockCountSheet
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            ConvertedToSalesInvoice = 3,
            Reversed = 4
        }

        public int StockCountSheetId { get; set; }
        public int CompanyId { get; set; }
        public string StockCountSheetCode { get; set; }
        public short StatusEnum { get; set; }
        public DateTime DocDate { get; set; }
        public string RefDocCode { get; set; }
        public int CustomerId { get; set; }
        public int? PriceListId { get; set; }
        public int WarehouseId { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalDiscountAmount { get; set; }
        public decimal? TotalNetAmount { get; set; }
        public decimal? CreditCardPayment { get; set; }
        public decimal? DueAmount { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public string CustomerName { get; set; }
        public string WarehouseName { get; set; }
        public string PriceListName { get; set; }
        public string Action { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public IList<StockCountSheetLine> StockCountSheetLines { get; set; }
    }
}
