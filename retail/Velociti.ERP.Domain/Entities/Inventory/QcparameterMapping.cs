using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
   public class QcparameterMapping  
    {
        public int ParameterId { get; set; }
        public string ParameterDescription { get; set; }    
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string UnitOfMeasure { get; set; }  
        public byte? TypeEnum { get; set; }
        public decimal? Min { get; set; }
        public decimal? Max { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
