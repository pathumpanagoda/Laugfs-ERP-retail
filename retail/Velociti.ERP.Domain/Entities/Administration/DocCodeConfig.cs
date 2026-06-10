using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class DocCodeConfig
    {
        public int DocTypeConfigId { get; set; }
        public int CompanyId { get; set; }
        public byte? DocTypeEnum { get; set; }
        public int? CodeStartingNumber { get; set; }
        [StringLength(10)]
        public string CodePrefix { get; set; }
        [StringLength(10)]
        public string CodeSufix { get; set; }
        public int? CodeLength { get; set; }
        [StringLength(10)]
        public string CodePrefixSeperator { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        [Required]
        [StringLength(10)]
        public string BookNumber { get; set; }
        public bool IsDefault { get; set; }
        [StringLength(10)]
        public string CodeSufixSeperator { get; set; }
    }
}
