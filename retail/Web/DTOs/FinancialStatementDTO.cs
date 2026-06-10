using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Velociti.ERP.Web.DTOs
{
    class FinancialStatementDTO  
    {
        public int FinancialStatementLineId { get; set; }
        public int? ParentId { get; set; }
        public String GLAccountCode { get; set; }
        public String Description { get; set; }
        public decimal Amount { get; set; }        
    }
}
