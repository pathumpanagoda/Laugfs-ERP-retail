using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class MaterialRequisitionNote : AbstractDTO
    {
        public enum Type
        {
            SampleRequest = 1,
            ServiceRequest = 2,
            General = 3,
            Production = 4,
            FixedAssetAddition = 5,
            FixedAssetRegister = 6,
            Repair = 7,
            Maintenance = 8,
            Consumable = 9,
            SampleRequest_QualityCheck = 10,
        }

        public enum Status
        {
            New = 1,
            Submitted = 2,
            Converted = 3,
            Completed = 4,
            Cancelled = 5,
            ConvertedToID = 6,
            Reversed = 7
        }

        public int MaterialRequisitionNoteId { get; set; }
        public int? CompanyId { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public string TypeName { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public int? DeliveryWarehouseId { get; set; }
        public string DeliveryWarehouseName { get; set; }
        public int? RequestReasonId { get; set; }
        public string RequestReasonName { get; set; }
        public int? FixedAssetId { get; set; }
        public int? FixedAssetGroupId { get; set; }
        public string Remarks { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public virtual IEnumerable<MaterialRequisitionNoteLine> MaterialRequisitionNoteLines { get; set; }
    }
}
