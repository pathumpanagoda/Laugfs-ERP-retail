using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Production
{
    public class QualityControl
    {
        public int ProductionPlanLineId { get; set; }
        public byte GradeEnum { get; set; }
        public List<int> ReasonList { get; set; }
        public string PalletCode { get; set; }
    }
}
