using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class SupplementaryManufacturer
    {
        public int SupplementaryManufacturerId { get; set; }
        public int? CompanyId { get; set; }
        public string SupplementaryManufacturerCode { get; set; }
        [StringLength(255)]
        [Required]
        public string SupplementaryManufacturerDescription { get; set; }
        [Required]
        public int? CategoryId { get; set; }
        [StringLength(255)]
        public string Address { get; set; }
        [StringLength(50)]
        public string TaxRegistrationNo { get; set; }
        [StringLength(255)]
        public string Notes { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string CategoryName { get; set; }
    }
}
