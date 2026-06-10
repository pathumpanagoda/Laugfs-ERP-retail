using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class InternalDispatchSummary 
    {
        public int Id { get; set; }
        public string DocNumber { get; set; }
        public int? DepartmentId { get; set; }
        public  int ? EmployeeId { get; set; }

    }
}
