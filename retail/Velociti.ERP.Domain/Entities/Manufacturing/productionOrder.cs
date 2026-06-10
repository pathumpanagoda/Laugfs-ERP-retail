using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class ProductionOrder : AbstractDTO
    {
        public enum Type
        {
            MakeToOrder = 1,
            MakeToStock = 2,
            ReWork = 3
        }

        public int ProductionOrderId { get; set; }
        public int CompanyId { get; set; }
        public int? ParentId { get; set; }
        public string DocNumber { get; set; }
        public int? RefDocId { get; set; }
        public byte? RefDocTypeEnum { get; set; }
        public string RefDocType { get; set; }
        public byte? TypeEnum { get; set; }
        public string TypeText { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }
        public int? WarehouseId { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public DateTime? BarcodeScannedStartDateTime { get; set; }
        public DateTime? ActualStartDateTime { get; set; }
        public DateTime? ActualEndDateTime { get; set; }
        public DateTime? BarcodePrintedDate { get; set; }
        public int? BillOfMaterialId { get; set; }
        public int? BillOfOperationId { get; set; }
        public string Barcode { get; set; }
        public string Scrap { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public string ScrappedReason { get; set; }
        public int? Quantity { get; set; }
        public byte? BomLevel { get; set; }
        public decimal? PlannedWeight { get; set; }
        public decimal? ActualWeight { get; set; }
        public decimal? CumWeight { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? CompletedDateTime { get; set; }
        public string MachineName { get; set; }

        public ICollection<ProductionOrderLine> ProductionOrderLines { get; set; }
    }
}
