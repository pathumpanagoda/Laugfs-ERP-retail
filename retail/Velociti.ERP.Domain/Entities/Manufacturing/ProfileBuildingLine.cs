using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class ProfileBuildingLine
    {
        public int ProfileBuildingLineId { get; set; }
        public int? ProfileBuildingId { get; set; }
        public int? ProductionOrderLineId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string Barcode { get; set; }
        public string MachineName { get; set; }
        public bool IsBarcodePrinted { get; set; }
        public DateTime? PlannedStartDate { get; set; }
    }
}
