using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class OrganizationUnit
    {
        public enum TypeEnum
        {
            Null = 0,
            Holding = 1,
            SubGroup = 2,
            Company = 3,
            Department = 4,
            Division = 5
        }

        public byte Type { get; set; }
        public int Id { get; set; }
        public int? ParentId { get; set; }
        [Required]
        [StringLength(50)]
        public string Code { get; set; }
        [Required]
        [StringLength(255)]
        public string Name { get; set; }
        [StringLength(255)]
        public string StreetAddress { get; set; }
        [StringLength(255)]
        public string ShippingAddress { get; set; }
        [StringLength(255)]
        public string BillingAddress { get; set; }
        public byte[] CompanyLogo { get; set; }
        [StringLength(50)]
        public string TaxRegistrationNo { get; set; }
        [StringLength(20)]
        public string Telephone { get; set; }
        [StringLength(255)]
        public string Email { get; set; }
        [StringLength(255)]
        public string Website { get; set; }
        public int? CurrencyId { get; set; }
        public int? DateFormatId { get; set; }
        public bool? IsPdchequeBlocked { get; set; }
        public DateTime? FiscalYear { get; set; }
        public DateTime? FinancialPeriod { get; set; }
        public byte? OperationTypeEnum { get; set; }
        public string FilePath1 { get; set; }
        public string FilePath2 { get; set; }
        public string FilePath3 { get; set; }
        public int? WarehouseId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
