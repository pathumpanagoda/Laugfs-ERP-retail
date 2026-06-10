using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class MaterialRequisitionNoteLine
    {
        public string GeneratedId { get; set; }
        public int MaterialRequisitionNoteLineId { get; set; }
        public int? MaterialRequisitionNoteId { get; set; }
        public int? DeliveryWarehouseId { get; set; }
        public string DeliveryWarehouseName { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public decimal? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public string Remarks { get; set; }
        public bool? AllowStockAllocation { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public long? OnHandQuantity { get; set; }
        public long? AllocatedQuantity { get; set; }
        public decimal? BalanceQuantity { get; set; }
    }
}
