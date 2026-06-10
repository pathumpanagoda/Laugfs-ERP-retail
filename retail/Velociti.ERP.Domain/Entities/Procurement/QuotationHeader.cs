using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class QuotationHeader
    {
        public int QuotationId { get; set; }
        public int? CompanyId { get; set; }
        public int? PurchaseRequisitionNoteId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public string TypeName { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public int? VersionNo { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        [StringLength(255)]
        public string Remarks { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        [StringLength(255)]
        public string SupplierAddress { get; set; }
        public int? PaymentTermId { get; set; }
        [StringLength(50)]
        public string PortOfShipment { get; set; }
        public int? ShippingTermId { get; set; }
        public int? AccountId { get; set; }
        public int? ParentId { get; set; }
        public decimal? GrossValueTotal { get; set; }
        public decimal? LineDiscTotal { get; set; }
        public decimal? DocDiscPct { get; set; }
        public decimal? DocDiscValue { get; set; }
        public decimal? TaxValueTotal { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? FinalValue { get; set; }  
        public DateTime? SubmittedDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public int? CreatedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
