using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class ProfileBuilding : AbstractDTO
    {
        public int ProfileBuildingId { get; set; }
        public int? CompanyId { get; set; }
        public int? MachineId { get; set; }
        public string MachineName { get; set; }
        public int? DieId { get; set; }
        public string DieName { get; set; }
        public DateTime? PlannedStartDate { get; set; }
        public int? RequiredQty { get; set; }
        public int? ProducedQty { get; set; }
        public int? ProductionQty { get; set; }
        public List<int> ProfileBuildingLineIds { get; set; }
    }
}
