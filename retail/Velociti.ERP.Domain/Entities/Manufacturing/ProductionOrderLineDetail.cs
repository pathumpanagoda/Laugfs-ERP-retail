using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class ProductionOrderLineDetail
    {
        public int ProductionOrderLineDetailId { get; set; }
        public int? ProductionOrderLineId { get; set; }
        public int? BillOfOperationLineDetailId { get; set; }
        public int? OverheadInformationId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }
        public string UnitOfMeasure { get; set; }
        public string Barcode { get; set; }
        public long? Quantity { get; set; }
        public long? ActualQuantity { get; set; }
        public decimal? OverheadCost { get; set; }
        public string UsedBatchNumber { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }

    public class MachineOverhead
    {
        public int ProductionOrderLineId { get; set; }
        public string OverheadName { get; set; }
        public decimal EstimatedOverheadCost { get; set; }
        public decimal ActualOverheadCost { get; set; }
    }

    public class AllocatedEmployee
    {
        public int WorkstationCadreId { get; set; }
        public string EstimatedEmployee { get; set; }
        public string ActualEmployee { get; set; }
        public byte ShiftEnum { get; set; }
    }
}
