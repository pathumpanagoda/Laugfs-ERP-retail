using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class PurchaseReturn : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Converted = 3,
            Reversed = 4,
            Cancelled = 5
        }

        public int PurchaseReturnId { get; set; }
        public int? CompanyId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public int? SupplierId { get; set; }
        [StringLength(255)]
        public string BillingAddress { get; set; }
        [StringLength(255)]
        public string ShippingAddress { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int? GoodsReceiveNoteId { get; set; }
        public decimal? SupplierDiscount { get; set; }
        public decimal? GrossValue { get; set; }
        public decimal? AdditionalCharges { get; set; }
        public decimal? LineDiscTotal { get; set; }
        public decimal? NetValue { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        //public Company Company { get; set; }
        //public Currency Currency { get; set; }
        //public GoodsReceiveNote GoodsReceiveNote { get; set; }
        //public Supplier Supplier { get; set; }
        //public IEnumerable<GoodsDispatchNote> GoodsDispatchNotes { get; set; }
        public IEnumerable<PurchaseReturnLine> PurchaseReturnLines { get; set; }

        public string CurrencyName { get; set; }
        public string SupplierName { get; set; }
        public string GrnName { get; set; }
    }
}
