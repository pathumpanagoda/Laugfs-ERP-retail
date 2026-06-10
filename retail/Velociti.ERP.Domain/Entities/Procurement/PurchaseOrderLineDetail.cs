using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseOrderLineDetail  
    {
        public string GeneratedId { get; set; }
        public string PurchaseOrderLineGeneratedId { get; set; }  
        public int PurchaseOrderLineDetailId { get; set; }  
        public int? PurchaseOrderLineId { get; set; }  
        public int? FixedAssetId { get; set; }
        public string FixedAssetCode { get; set; }  
        public string FixedAssetName { get; set; }  
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }


    }
}
