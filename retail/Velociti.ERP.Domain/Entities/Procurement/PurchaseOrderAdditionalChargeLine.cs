using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseOrderAdditionalChargeLine
    {
        public int PurchaseOrderAdditionalChargeLineId { get; set; }
        public int? PurchaseOrderAdditionalChargeId { get; set; }
        public int? ChargeGroupId { get; set; }
        public int? TaxGroupId { get; set; }
        public decimal? TaxValue { get; set; }
        public decimal? ChargeValue { get; set; }
        public decimal? FinalChargeValue { get; set; }
        public bool? IsAllocated { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string ChargeGroupName { get; set; }
    }
}
