using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Common
{
    public class SupportData
    {
        public enum TypeEnum
        {
            UserTitle = 1,
            SupplierGroup = 2,
            SupplierType = 3,
            SupplierPaymentTerm = 4,
            CustomerPaymentTerm = 5,
            SupplementaryManufacturersCatagory = 6,
            SupplierCreditDays = 7,
            CustomerCreditDays = 8,
            Country = 9,
            ShipmentQCRejectReason = 10,
            ProductCategory = 11,
            ProductBrand = 12,
            ProductPackingMethod = 13,
            EmployeeCategory = 14,
            EmployeeGroup = 15,
            FixedAssetGroup = 16,
            CustomerType = 17,
            CustomerGroup = 18,
            PackingMethod = 19,
            //ApplicableTransactionsReason = 20,
            PurchaseReturnReason = 21,
            PurchaseRequisitionNoteReason = 22,
            InboundLoanRequestReason = 23,
            InvoiceReturnReason = 24,
            ExchangeOrderReason = 25,
            MaterialRequisitionNoteReason = 26,
            InternalDispatchReason = 27,
            InternalReturnReason = 28,
            GoodsDispatchNoteReason = 29,
            AdviceOfDespatchReason = 30,
            InternalOrderReason = 31,
            StockAdjustmentReason = 32,
            TaxApplicability = 33,
            ChargeGroup = 34,
            ChargeInformation = 35,
            SalesRerurnReason = 36,
            OverheadInformation = 37,
            MouldCategory = 38,
            PriceList = 39,
            OtherActivity = 40,
            TyreQCParameters = 41,
            FixedAssetLocation = 42,
            SourceType = 43,
            ProductDie = 44,
            FixedAssetType = 45,
            ProductType = 46,
            ShipToLocation = 47,
            SkinType = 48,
            SkinCondition = 49,
            FrequencyofUseProducts = 50,
            FrequencyofUseServices = 51,
            MethodOfUse = 52
        }

        public enum RateTypeEnum  
        {
            Hourly = 1,
            PerUnit = 2
        }

        public int SupportDataId { get; set; }
        public int CompanyId { get; set; }
        
        public int ? SupporDataType { get; set; }
        public string TypeName { get; set; }
        [Required]
        [StringLength(50)]
        public string SupportDataCode { get; set; }

        [StringLength(255)]
        public string SupportDataDescription { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }
        public int? IntegerData { get; set; }
        public string StringData { get; set; }

    }
}
