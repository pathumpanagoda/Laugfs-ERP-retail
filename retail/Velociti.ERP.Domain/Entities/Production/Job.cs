using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Production
{
    public class Job
    {
        public long JobNo { get; set; }
        public string SerialNo{ get; set; }
        public DateTime StartTime { get; set; }
        public string PressNo { get; set; }
        public int Tray { get; set; }
        public int Cavity { get; set; }
        public JobStatus Status { get; set; }
        public DateTime ActualStartTime { get; set; }
        public DateTime ActualStopTime { get; set; }
        public bool CurrenJob { get; set; }
        public Tyre Item { get; set; }

        public string start_time { get; set; }
        public string complete_time { get; set; }

    }
}
