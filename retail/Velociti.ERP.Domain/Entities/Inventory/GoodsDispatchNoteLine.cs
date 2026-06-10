using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class GoodsDispatchNoteLine
    {
        public int GoodsDispatchNoteLineId { get; set; }
        public int? GoodsDispatchNoteId { get; set; }
        public int? WarehouseId { get; set; }
        public int? ProductId { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public decimal? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public decimal? Price { get; set; }
        public decimal? DiscountPct { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? TaxValue { get; set; }
        public int ? TaxGroupId { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? UnitCost { get; set; }
        [StringLength(50)]
        public string SerialNumber { get; set; }
        [StringLength(50)]
        public string BatchNumber { get; set; }
        public DateTime? WarrantyDate { get; set; }
        [StringLength(32)]
        public string LotNumber { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string ProductName { get; set; }
        public string TaxGroupName { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public byte? ProductNatureEnum { get; set; }
        public string CustomerReferenceNo { get; set; }
        public decimal? BalanceQuantity { get; set; }
        public decimal? UnitWeight { get; set; }
        public decimal? TotalWeight { get; set; }
        public IEnumerable<GoodsDispatchNoteLineDetail> GoodsDispatchNoteLineDetails { get; set; }
        //public UnitOfMeasure BaseUnitOfMeasure { get; set; }
        //public UnitOfMeasure DocUnitOfMeasure { get; set; }
        //public GoodsDispatchNote GoodsDispatchNote { get; set; }
        //public Product Product { get; set; }
    }
}
