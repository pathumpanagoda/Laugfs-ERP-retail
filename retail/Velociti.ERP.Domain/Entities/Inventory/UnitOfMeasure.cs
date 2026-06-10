using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
   public class UnitOfMeasure
    {
        public int UnitOfMeasureId { get; set; }
        public int? CompanyId { get; set; }
        [StringLength(50)]
        public string UnitOfMeasure1 { get; set; }

        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
