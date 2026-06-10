using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{    
    public class MachineProductComponent
    {
        public string GeneratedId { get; set; }
        public int MachineProductComponentId { get; set; }
        public int ProductId { get; set; }
        public int? DefaultUnitOfMeasureId { get; set; }
        public string DefaultUnitOfMeasureName { get; set; }  
        public string ProductName { get; set; }
        public int MachineId { get; set; }
        public int ComponentId { get; set; }
        public string ComponentName { get; set; }
        public long? Quantity { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
