using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class InternalDispatchLine : ProductQuantity
    {
        public int InternalDispatchLineId { get; set; }
        public int? InternalDispatchId { get; set; }
        public int? DeliveryWarehouseId { get; set; }
        public int? DestinationWarehouseId { get; set; }
        public int? ProductId { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public decimal? RequestedQuantity { get; set; }
        public decimal? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public byte? ProductNatureEnum { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string BaseUnitOfMeasureName { get; set; }
        public string DocUnitOfMeasureName { get; set; }
        public string ProductName { get; set; }
        public string DeliveryWarehouseName { get; set; }
        public string DestinationWarehouseName { get; set; }
        public IEnumerable<InternalDispatchLineDetail> InternalDispatchLineDetails { get; set; }
    }
}
