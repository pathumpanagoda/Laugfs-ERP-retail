using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class ProductionOrderLine : AbstractDTO
    {
        public int ProductionOrderLineId { get; set; }
        public int? ProductionOrderId { get; set; }
        public int? SequenceNo { get; set; }
        public string Barcode { get; set; }
        public int? MachineId { get; set; }
        public string MachineCode { get; set; }
        public string MachineName { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public DateTime? BarcodeScannedStartDateTime { get; set; }
        public DateTime? ActualStartDateTime { get; set; }
        public DateTime? ActualEndDateTime { get; set; }
        public decimal? MachineCost { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public decimal GeneralLabourCost { get; set; }
        public decimal? ActualMachineCost { get; set; }
        public decimal OverheadCost { get; set; }
        public decimal ActualOverheadCost { get; set; }
        public decimal LabourCost { get; set; }
        public decimal ActualLabourCost { get; set; }
        public decimal? Weight { get; set; }
        public string CavityCode { get; set; }
        public byte? DayLightNo { get; set; }
        public byte? MachineType { get; set; }

        public ICollection<ProductionOrderLineDetail> ProductionOrderLineDetails { get; set; }
    }
}
