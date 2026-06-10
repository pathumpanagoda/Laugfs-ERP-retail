using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Group
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public string Description { get; set; }
    }
}
