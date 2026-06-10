using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Production
{
    public enum JobStatus
    {        
        RUN = 1,
        PAUSE = 2,
        RESUME = 3,
        BREAKDOWN = 4,
        MAINTENANCE = 5,
        SCRAP = 6                
    }
}
