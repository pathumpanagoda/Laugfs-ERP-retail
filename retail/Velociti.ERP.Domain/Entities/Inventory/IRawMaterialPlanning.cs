using System;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class IRawMaterialPlanning
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public bool? IsMonth { get; set; }
        public DateTime? Date { get; set; }
        public decimal? Consumption { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public string Error { get; set; }
    }
}
