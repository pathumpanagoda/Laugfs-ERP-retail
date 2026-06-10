using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ProductHierarchy
    {
        public int ProductHierarchyId { get; set; }
        public byte? LevelEnum { get; set; }
        [Required]
        [StringLength(50)]
        public string Code { get; set; }
        [StringLength(255)]
        public string Description { get; set; }
        public int? ParentProductHierarchyId { get; set; }
        public int? CompanyId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
