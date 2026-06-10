using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class StockAdjustmentLine  
    {
        public int StockAdjustmentLineId { get; set; }
        public int? StockAdjustmentId { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; } 
        public string LotNumber { get; set; }
        public string BatchNumber { get; set; }
        public string SerialNumber { get; set; }
        public string natureNumber { get; set; }  
        public decimal? UnitCost { get; set; }
        public int UnitOfMeasureId { get; set; }
        public string UnitOfMeasureName { get; set; }
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }
        public long? PhysicalQuantity { get; set; }
        public int? AdjustmentQuantity { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public virtual StockAdjustment StockAdjustment { get; set; }
    }
}
