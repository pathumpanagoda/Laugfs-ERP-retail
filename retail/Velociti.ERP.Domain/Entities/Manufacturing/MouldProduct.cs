using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class MouldProduct  
    {
        public enum Status  
        {
            Assigned = 1,  
            Unassigned = 2
        }

        public int MouldId { get; set; }
        public string MouldName { get; set; }
        public string MouldMeasure { get; set; }  
        public int ProductId { get; set; }
        public string ProductCode { get; set; }  
        public string ProductName { get; set; }
        public string StatusName { get; set; }  
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
