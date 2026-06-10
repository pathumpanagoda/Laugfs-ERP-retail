using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class PressLine
    {
        public int PressLineId { get; set; }
        public int? CompanyId { get; set; }
        public string Description { get; set; }
    }
}
