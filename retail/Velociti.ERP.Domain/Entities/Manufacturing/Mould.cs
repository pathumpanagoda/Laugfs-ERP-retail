using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class Mould
    {
        public int MouldId { get; set; }
        [StringLength(50)]
        public string MouldCode { get; set; }
        public int? CompanyId { get; set; }
        public int? CategoryId { get; set; }
        [StringLength(50)]
        public string MouldMeasure { get; set; }
        [StringLength(50)]
        public string Measurement { get; set; }
        [StringLength(50)]
        public string RimSize { get; set; }
        [StringLength(255)]
        public string Brand { get; set; }
        [StringLength(255)]
        public string Fix { get; set; }
        [StringLength(255)]
        public string CavityCount { get; set; }
        public int? YearOfConstruction { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string CategoryName { get; set; }
    }
}
