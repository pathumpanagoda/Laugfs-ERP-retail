using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class ProductQuantity
    {
        public long OnHandQuantity { get; set; }
        public long AllocatedQuantity { get; set; }
        public long PhysicalQuantity { get; set; }       
        public decimal OnShipmentQuantity { get; set; }
        public decimal BalanceQuantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string BaseUOMName { get; set; }
        public int? BaseUOMId { get; set; }
        public string ProductCode { get; set; }
        public string RegistrationName { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public long OnHandQuantityLong { get; set; }
        public long OnShipmentQuantityLong { get; set; }
        public long AllocatedQuantityLong { get; set; }
    }
}
