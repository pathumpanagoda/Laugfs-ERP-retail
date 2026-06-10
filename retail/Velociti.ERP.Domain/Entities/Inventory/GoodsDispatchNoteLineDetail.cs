using System;
namespace Retail.ERP.Domain.Entities.Inventory
{
    public class GoodsDispatchNoteLineDetail
    {
        public int GoodsDispatchNoteLineDetailId { get; set; }
        public int? GoodsDispatchNoteLineId { get; set; }
        public int? WarehouseId { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }

        public DateTime? ProductExpiryDate { get; set; }

        public string LotNumber { get; set; }

        public DateTime? WarrantyDate { get; set; }
        public decimal? Quantity { get; set; }
        public string WarehouseName { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public DateTime? ExpiryDate { get; set; }

    }
}
