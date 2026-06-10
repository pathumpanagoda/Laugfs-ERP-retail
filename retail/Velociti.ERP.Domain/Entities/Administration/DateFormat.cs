using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class DateFormat
    {
        public int DateFormatId { get; set; }
        public string Description { get; set; }
        public string Format { get; set; }
    }
}
