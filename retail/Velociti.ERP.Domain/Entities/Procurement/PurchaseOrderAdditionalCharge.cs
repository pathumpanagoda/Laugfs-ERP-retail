using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseOrderAdditionalCharge
    {
        public PurchaseOrderAdditionalCharge()
        {
            PurchaseOrderAdditionalChargeLines = new List<PurchaseOrderAdditionalChargeLine>();
        }

        public int PurchaseOrderAdditionalChargeId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public byte? ApportionmentEnum { get; set; }
        public decimal? TotalCharges { get; set; }
        public decimal? TotalAllocatedCharges { get; set; }
        public decimal? TotalUnAllocatedCharges { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public IEnumerable<PurchaseOrderAdditionalChargeLine> PurchaseOrderAdditionalChargeLines { get; set; }
    }
}
