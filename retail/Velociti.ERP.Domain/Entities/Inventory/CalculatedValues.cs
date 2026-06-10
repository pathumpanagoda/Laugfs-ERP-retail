using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class CalculatedValues
    {
        public decimal GrossValueTotal { get; set; }
        public decimal NetValue { get; set; }
        public decimal TaxValueTotal { get; set; }
        public decimal LineDiscTotal { get; set; }
        public decimal FinalValue { get; set; }  
    }
}
