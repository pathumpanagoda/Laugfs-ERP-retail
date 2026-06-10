using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class GRNLineDetailSummary
    {
        public int GoodsReceiveNoteId { get; set; }
        public int GoodsReceiveNoteLineId { get; set; }
        public byte ProductNatureEnum { get; set; }
        public string BatchNumber { get; set; }
        public string StartSerialNumber { get; set; }
        public string EndSerialNumber { get; set; }
        public decimal Quantity { get; set; }
        public int? WarehouseId { get; set; }
        public DateTime? ProductExpiryDate { get; set; }
        public DateTime? WarrantyDate { get; set; }
        public int? CreatedUserId { get; set; }
        public bool GenerateBarcodes { get; set; }
        public int BatchCount { get; set; }
        public int? ProductId { get; set; }
    }
}
