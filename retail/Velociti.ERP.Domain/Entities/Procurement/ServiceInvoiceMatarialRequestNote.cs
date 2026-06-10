using System;
using System.Collections.Generic;
namespace Retail.ERP.Domain.Entities.Procurement
{
    public  class ServiceInvoiceMatarialRequestNote
    {
        public int InternalServiceInvoiceId { get; set; }
        public int MaterialRequisitionNoteId { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
