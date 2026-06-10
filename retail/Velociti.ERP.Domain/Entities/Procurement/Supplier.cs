using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class Supplier
    {
        public enum CategoryType
        {
            Qualified = 1,
            General = 2,
            SubContractors = 3
        }

        public enum ShippingMode
        {
            None = 0,
            Air = 1,
            Cargo = 2,
            Both = 3
        }

        public enum ShippingTerm
        {
            None = 0,
            FOB = 1,
            CIF = 2,
            CNF = 3,
            EXW = 4,
            FCA = 5,
            FAS = 6,
            CFR = 7,
            CIP = 8,
            CPT = 9,
            DAF = 10,
            DES = 11,
            DEQ = 12,
            DDU = 13,
            DDP = 14,
            DAT = 15,
            DAP = 16
        }
   

        public int SupplierId { get; set; }
        public int? CompanyId { get; set; }
        public string Company { get; set; }
        [Required]
        [StringLength(50)]
        public string SupplierCode { get; set; }
        
        [Required]
        [StringLength(255)]
        public string SupplierName { get; set; }
        public byte CategoryEnum { get; set; }
        public string Category { get; set; }

        [StringLength(255)]
        public string BillingAddress { get; set; }

        [StringLength(255)]
        public string ShippingAddress { get; set; }
        public int? CountryId { get; set; }
        public int? PriceListId { get; set; }
        public string PriceList { get; set; }
        public string Country { get; set; }
        public string LocalAgent { get; set; }
        public int? BillingCurrencyId { get; set; }
        public string BillingCurrency { get; set; }
        public string TaxRegistrationNo { get; set; }
        public byte? DeliveryModeEnum { get; set; }
        public string DeliveryMode2 { get; set; }
        public byte? DeliveryTermEnum { get; set; }
        public string DeliveryTerm2 { get; set; }
        public int? CreditPeriodId { get; set; }
        public string CreditPeriod { get; set; }
        public decimal? CreditLimit { get; set; }
        public string PayeeName { get; set; }
        public int? SupplierGroupId { get; set; }
        public string SupplierGroup { get; set; }
        public int? SupplierTypeId { get; set; }
        public string SupplierType { get; set; }  
        public int DefaultCompanyId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public bool IsQualified { get; set; }
        public string VATNo { get; set; }
        public int? TempId { get; set; }
        public int? GpMargin { get; set; }
    }
}
