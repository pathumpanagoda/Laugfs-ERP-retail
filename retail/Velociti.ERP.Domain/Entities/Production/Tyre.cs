using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Production
{
    public class Tyre : Profile
    {
        public double Weight { get; set; }
        public int CuringTime { get; set; }
        public int Tolerance { get; set; }
        public int EndTime { get; set; }

    }
}
