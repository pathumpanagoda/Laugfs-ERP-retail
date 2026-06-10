using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Retail.ERP.Domain.Entities.Production
{
    public class ProductionPlanLine : AbstractDTO
    {
        public string serial_number { get; set; }
        public string press_machine { get; set; }
        public int tray { get; set; }
        public string tyre_code { get; set; }
        public string tyre_type { get; set; }
        public string task_serial_no { get; set; }
        public string task_type { get; set; }
        [JsonIgnore]
        public DateTime StartDateTime { get; set; }
        [JsonIgnore]
        public DateTime EndDateTime { get; set; }

        public string start_time
        {
            get 
            {
                return StartDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }
        public string complete_time
        {
            get
            {
                return EndDateTime.ToString("yyyy-MM-d HH:mm:ss");
            }
        }

        public string actual_start_time { get; set; }
        public string actual_completed_time { get; set; }
        public int number_of_cavities { get; set; }
        public int cavities_used { get; set; }
        public string rec_status { get; set; }
    }
}
