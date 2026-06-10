using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class GoodsDispatchNoteLineSummary
    {
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public int? DispatchWarehouseId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public int? ProductId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? RefDocQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }
        public string ProductName { get; set; }
        public string Reason { get; set; }
        public string GeneratedId { get; set; }
        public decimal? Price { get; set; }

        public decimal? DiscountPct { get; set; }

        public decimal? DiscountValue { get; set; }

        public decimal? GrossValue { get; set; }
        public int? TaxGroupId { get; set; }
        public int? ReturnReasonId { get; set; }
        public decimal? TaxValue { get; set; }

        public decimal? NetValue { get; set; }

        public string Remarks { get; set; }
        public int? TyreSpecificationId { get; set; }

        public DateTime? CreationDate { get; set; }

        public DateTime? SubmittedDate { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
