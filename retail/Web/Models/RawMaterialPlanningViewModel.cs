using System;
using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class RawMaterialPlanningViewModel  
    {
        public int RawMaterialPlanningId { get; set; }
        public int CompanyId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public bool? IsMonth { get; set; }
        public DateTime? Date { get; set; }
        public decimal? Consumption { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}