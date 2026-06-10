using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class MachineVisualPlanLine : AbstractDTO
    {
        public string Text { get; set; }
        public int MachineVisualPlanLineId { get; set; }
        public int? CompanyId { get; set; }
        public byte? RefDocTypeEnum { get; set; }
        public int? RefDocLineId { get; set; }
        public int? ProductionPlanLineId { get; set; }
        public int? ProductId { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? StartDate { get; set; }
        public string StartDateString { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? EndDateTime { get; set; }
        public int? BillOfOperationId { get; set; }
        public int? MachineId { get; set; }
        public string MachineName { get; set; }
        public int? SecondaryMachineId { get; set; }
        public string Remarks { get; set; }
        public int Quantity { get; set; }
        public int WorkStationCardreAvailable { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
