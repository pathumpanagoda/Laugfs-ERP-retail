using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
  public  class TyreSpecification
    {
        public int TyreSpecificationId { get; set; }
        public int CompanyId { get; set; }
        public string TyreSpecificationCode { get; set; }
   
        public decimal? NetWeight { get; set; }
        public decimal? GrossWeight { get; set; }
       
        public string Design { get; set; }
       
        public string Measure { get; set; }
      
        public string RimSize { get; set; }
     
        public string Structure { get; set; }
      
        public string Remarks { get; set; }
        public int ? NoOfTyresPerPallet { get; set; }
        public int? NoOfTyresPerBox { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }
        public DateTime? CreationDate { get; set; }
      
        public DateTime? SubmittedDate { get; set; }
      
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
