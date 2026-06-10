using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class DocTypeConfig
    {
        public int DocTypeConfigId { get; set; }
        public int CompanyId { get; set; }
        public byte ModuleEnum { get; set; }
        [StringLength(255)]
        public string ModuleName { get; set; }
        public byte? DocTypeEnum { get; set; }
        [StringLength(255)]
        public string DocTypeName { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
