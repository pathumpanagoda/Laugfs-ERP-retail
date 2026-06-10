using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class InternalReturnLine  
    {
        public int InternalReturnLineId { get; set; }
        public int? InternalReturnId { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }  
        public int? WarehouseId { get; set; }
        public int? FromWarehouseId { get; set; }
        public string WarehouseName { get; set; }  
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public decimal? UnitCost { get; set; }
        public long? OnHandQuantity { get; set; }
        public int? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public int? ReturnQuantity { get; set; }
        public bool? AllowStockAllocation { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
