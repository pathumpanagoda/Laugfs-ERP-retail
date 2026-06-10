using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Entities.Procurement
{

    public  class LoanOrderLine
    {
        public int LoanOrderLineId { get; set; }
        public int LoanOrderId { get; set; }
        public int? ProductId { get; set; }
        public int? Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }

        public long OnHandQuantity { get; set; }
        public long AllocatedQuantity { get; set; }
        public decimal OnShipmentQuantity { get; set; }
        public string ProductName { get; set; }
        public string BaseUOMName { get; set; }
        public string ReasonName { get; set; }
        public int? ReasonId { get; set; }
        public string DocUnitOfMesureName { get; set; }
        public string GeneratedId { get; set; }
        public decimal? UnitCost { get; set; }

        public decimal? TotalCost { get; set; }

        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
       
        public DateTime? ExpiryDate { get; set; }
        public  UnitOfMeasure BaseUnitOfMeasure { get; set; }
        public  UnitOfMeasure DocUnitOfMeasure { get; set; }
      //  public  LoanOrder LoanOrder { get; set; }
        public  Product Product { get; set; }
    }
}
