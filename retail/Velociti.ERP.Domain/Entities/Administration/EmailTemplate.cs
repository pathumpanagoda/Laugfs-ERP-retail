using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class EmailTemplate  
    {
        public int EmailTemplateId { get; set; }
        public int? CompanyId { get; set; }
        public byte? TypeEnum { get; set; }
        public string TemplateCode { get; set; }
        public string TemplateName { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public virtual IEnumerable<EmailTemplateLine> EmailTemplateLines { get; set; }  

    }
}
