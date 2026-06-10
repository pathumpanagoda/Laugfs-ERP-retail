using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class ServiceInvoice : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
            Reversed = 4
        }

        public int ServiceInvoiceId { get; set; }
        public int CompanyId { get; set; }
        public int? ServiceOrderId { get; set; }
        public int? GoodsReceiveNoteId { get; set; }
        public string GRNDocNumber { get; set; }  
        public int? EmployeeId { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public string RefDocNumber { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierInvoiceNumber { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int? PaymentTermId { get; set; }
        public decimal? GrossValueTotal { get; set; }
        public decimal? LineDiscTotal { get; set; }
        public decimal? DocDiscPct { get; set; }
        public decimal? DocDiscValue { get; set; }
        public decimal? TaxValueTotal { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? FinalValue { get; set; }
        public decimal? UnpaidAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public string CurrencyName { get; set; }
        public string SupplierName { get; set; }
        //public Currency Currency { get; set; }
        //public Employee Employee { get; set; }
        //public Supplier Supplier { get; set; }
        public IEnumerable<ServiceInvoiceLine> ServiceInvoiceLines { get; set; }
        public IEnumerable<ServiceInvoiceSalesInvoice> ServiceInvoiceSalesInvoices { get; set; }  

    }
}
