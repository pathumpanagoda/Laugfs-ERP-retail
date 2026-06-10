using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseReturnLine : ProductQuantity
    {
        public int PurchaseReturnLineId { get; set; }
        public int PurchaseReturnId { get; set; }
        public int? ProductId { get; set; }
        public decimal Quantity { get; set; }
        public long? QuantityInBase { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        public int? ReturnReasonId { get; set; }
        public int? WarehouseId { get; set; }
        public int? TaxGroupId { get; set; }
        public decimal Price { get; set; }
        public decimal SupplierDiscount { get; set; }
        public decimal GrossValue { get; set; }
        public decimal? DiscountValue { get; set; }  
        public decimal AdditionalCharges { get; set; }
        public decimal NetValue { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        //public UnitOfMeasure DocUnitOfMeasure { get; set; }
        //public Product Product { get; set; }
        //public PurchaseReturn PurchaseReturn { get; set; }
        //public SupportData ReturnReason { get; set; }
        //public TaxGroup TaxGroup { get; set; }
        //public virtual Warehous Warehouse { get; set; }

        public string TaxGroupName { get; set; }
        public string ReasonName { get; set; }
        public string DocUOMName { get; set; }
        public string ProductName { get; set; }
        public string WarehouseName { get; set; }
    }
}
