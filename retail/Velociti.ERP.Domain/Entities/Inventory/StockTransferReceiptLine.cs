using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class StockTransferReceiptLine
    {
        public int StockTransferReceiptLineId { get; set; }
        public int? StockTransferReceiptId { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }  
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public string BatchNumber { get; set; }
        public string SerialNumber { get; set; }
        public int? TransferQuantity { get; set; }
        public int? Quantity { get; set; }    
        public int? BalanceQuantity { get; set; }
        public long? OnHandFromWHQuantity { get; set; }
        public long? OnHandToWHQuantity { get; set; }
        public long? AllocatedFromWHQuantity { get; set; }
        public long? AllocatedToWHQuantity { get; set; }    
        public decimal? UnitCost { get; set; }
        public decimal? TransferCost { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
