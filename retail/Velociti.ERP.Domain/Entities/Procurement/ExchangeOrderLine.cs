using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class ExchangeOrderLine : ProductQuantity
    {
        public int ExchangeOrderLineId { get; set; }
        public int? ExchangeOrderId { get; set; }
        public int? ProductId { get; set; }
        public int? WarehouseId { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public int? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public int? ReasonId { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        [StringLength(50)]
        public string WarrantyPeriod { get; set; }
        public int? LeadDays { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string BaseUnitOfMesureName { get; set; }
        public string DocUnitOfMesureName { get; set; }
        public string ProductName { get; set; }
        public string ReasonName { get; set; }

        //public UnitOfMeasure BaseUnitOfMeasure { get; set; }
        //public UnitOfMeasure DocUnitOfMeasure { get; set; }
        //public ExchangeOrder ExchangeOrder { get; set; }
        //public Product Product { get; set; }
        //public SupportData Reason { get; set; }
    }
}
