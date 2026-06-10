using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class SupplierContact  
    {
        public int SupplierId { get; set; }  
        public int ContactId { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public Contact Contact { get; set; }
    }
}
