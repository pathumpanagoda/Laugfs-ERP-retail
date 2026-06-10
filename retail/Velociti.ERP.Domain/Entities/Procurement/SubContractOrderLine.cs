using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class SubContractOrderLine : ProductQuantity
    {
        public enum Type  
        {
            FinishedItem = 1,
            IssuedItem = 2
        }

        public int SubContractOrderLineId { get; set; }
        public int? SubContractOrderId { get; set; }
        public int? SalesOrderLineId { get; set; }
        public string RefDocNumber { get; set; }
        public int? ProductId { get; set; }
        public int? BillOfMaterialId { get; set; }  
        public int? BaseUnitOfMeasureId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public byte? TypeEnum { get; set; }
        public int? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? DueDate { get; set; }
        [StringLength(1000)]
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public string ProductName { get; set; }
        public string BaseUnitOfMesureName { get; set; }
        public string DocUnitOfMesureName { get; set; }

        //public UnitOfMeasure BaseUnitOfMeasure { get; set; }
        //public UnitOfMeasure DocUnitOfMeasure { get; set; }
        //public Product Product { get; set; }
        //public SubContractOrder SubContractOrder { get; set; }
    }
}
