using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class MachineMould  
    {
        public enum Status  
        {
            Assigned = 1,  
            Unassigned = 2
        }

        public int MachineMouldId { get; set; }
        public int? MouldId { get; set; }
        public int MachineId { get; set; }
        public string MachineCode { get; set; }
        public string MachineName { get; set; }
        public string MouldCategoryName { get; set; }
        public string MouldCode { get; set; }
        public string MouldName { get; set; }
        public string MouldMeasure { get; set; }        
        public string StatusName { get; set; }
        public byte? DayLightNumber { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
