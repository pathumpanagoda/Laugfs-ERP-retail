using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
   public class Qcparameter
    {
        public int ParameterId { get; set; }
        public int? CompanyId { get; set; }
        [StringLength(255)]
        public string ParameterDescription { get; set; }
        [StringLength(15)]
        public string UnitOfMeasure { get; set; }
        public int? ParameterSequence { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
