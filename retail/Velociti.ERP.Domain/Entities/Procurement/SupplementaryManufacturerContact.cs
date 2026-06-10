using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Entities.Procurement
{
    public class SupplementaryManufacturerContact
    {
        public int SupplementaryManufacturerId { get; set; }
        public int ContactId { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public Contact Contact { get; set; }
    }
}
