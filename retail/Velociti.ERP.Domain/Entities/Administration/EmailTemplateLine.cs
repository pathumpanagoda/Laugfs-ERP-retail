using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class EmailTemplateLine
    {
        public int EmailTemplateLineId { get; set; }
        public int EmailTemplateId { get; set; }
        public byte? TypeEnum { get; set; }
        public string TypeName { get; set; }  
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
