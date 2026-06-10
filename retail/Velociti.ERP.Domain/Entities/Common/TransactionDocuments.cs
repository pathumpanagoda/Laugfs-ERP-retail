using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace Retail.ERP.Domain.Entities.Common
{
    public class TransactionDocuments
    {
        public enum DocumentType
        {
            PurchaseOrderDocument = 1,
            QuotationDocument = 2,
            SupplierDocument = 3
        }

        public int TransactionDocumentId { get; set; }
        public int DocTypeEnum { get; set; }
        public int TransactionId { get; set; }
        ///public List<IFormFile> Files { get; set; }
        public List<string> FileNames { get; set; }
        public string FileName { get; set; }
        public int CompanyId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
    }
    public class TransactionDocumentVM
    {
        public enum DocumentType
        {
            PurchaseOrderDocument = 1,
            QuotationDocument = 2,
            SupplierDocument = 3
        }

        public int TransactionDocumentId { get; set; }
        public int DocTypeEnum { get; set; }
        public int TransactionId { get; set; }        
        public List<string> FileNames { get; set; }
        public string FileName { get; set; }
        public List<string> FilePath { get; set; }

        public List<string> Base64Urls { get; set; }
        public int CompanyId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
    }
}
