using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class StockAllocationLine
    {
        public int StockAllocationId { get; set; }
        public int TxnLineId { get; set; }
        public byte? DocTypeEnum { get; set; }
        public string DocTypeName { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? Quantity { get; set; }
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }
        public long? TotalAllocatedQuantity { get; set; }
    }
}
