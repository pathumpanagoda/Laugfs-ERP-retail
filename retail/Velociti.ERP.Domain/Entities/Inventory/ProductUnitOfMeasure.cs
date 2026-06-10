using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
   public class ProductUnitOfMeasure
    {
        public int ProductId { get; set; }
        public int UnitOfMeasureId { get; set; }
        public string Description { get; set; }
        public int ? Conversion { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
