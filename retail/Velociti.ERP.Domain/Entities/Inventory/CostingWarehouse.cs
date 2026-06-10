using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class CostingWarehouse
    {
        public int CostingWarehouseId { get; set; }
        public int? ShipmentCostId { get; set; }
        public int? ProductId { get; set; }
        public int? GoodsReceiveNoteLineId { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? ApportionedPct { get; set; }
        public decimal? ApportionedValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? FinalValue { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public decimal? DiscountPct { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? TaxValue { get; set; }
        public decimal? SubTotal { get; set; }
        public int? TaxGroupId { get; set; }
        public string TaxGroupName { get; set; }
    }
}
