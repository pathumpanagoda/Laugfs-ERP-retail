using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseRequisitionNoteLine
    {
        public string GeneratedId { get; set; }
        public int PurchaseRequisitionNoteLineId { get; set; }
        public int PurchaseRequisitionNoteId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductCategory { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public string BaseUnitOfMeasureName { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public decimal? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public long? OnHandQuantity { get; set; }
        public long? AllocatedQuantity { get; set; }
        public decimal? OnShipmentQuantity { get; set; }
        public decimal? Price { get; set; }
        public string Remarks { get; set; }
        public string WarrantyPeriod { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string DocNumber { get; set; }
        public DateTime? DocDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public string StatusName { get; set; }
        public byte? StatusEnum { get; set; }
    }
}
