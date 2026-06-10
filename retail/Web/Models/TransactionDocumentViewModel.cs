using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Models
{
    public class TransactionDocumentViewModel
    {
        public enum DocumentType
        {
            PurchaseOrderDocument = 1,
            QuotationDocument = 2,
            SupplierDocument = 3,
            ServiceInquiryDocument = 4
        }

        public int TransactionDocumentId { get; set; }
        public int DocTypeEnum { get; set; }
        public int TransactionId { get; set; }
        public List<HttpPostedFileBase> Files { get; set; }
        public List<string> FileNames { get; set; }
        public string FileName { get; set; }
        public int CompanyId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
    }
}