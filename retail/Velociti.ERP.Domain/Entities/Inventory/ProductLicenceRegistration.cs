using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ProductLicenceRegistration
    {
        public int LicenceRegistrationId { get; set; }
        public int? ProductId { get; set; }
        [StringLength(50)]
        public string ProductName { get; set; }
        [StringLength(50)]
        public string LicenseRegistrationNumber { get; set; }
        public DateTime? DateOfIssue { get; set; }
        public DateTime? CreationDate { get; set; }
        [StringLength(15)]
        public string LicenseRegistrationStatus { get; set; }
        public DateTime? DateOfExpiry { get; set; }
        public int? NotificationDateCount { get; set; }
        public byte? LicenseTypeEnum { get; set; }
        public int? CompanyId { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
