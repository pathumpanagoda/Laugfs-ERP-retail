using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class HierarchyTemplate
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ParentId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public int? ModifiedUserId { get; set; }
    }
}
