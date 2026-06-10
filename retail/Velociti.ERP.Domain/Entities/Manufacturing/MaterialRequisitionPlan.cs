using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class MaterialRequisitionPlan
    { 
        public int MaterialRequisitionPlanId { get; set; }
        public int? CompanyId { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public string TypeName { get; set; }
        public int? ProductId { get; set; }
        public long? RequiredQuantity { get; set; }
        public long? ProductionQuantity { get; set; }
        public DateTime? StartDateTime { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string UnitOfMeasureName { get; set; }
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }
        public int? ReorderLevel { get; set; }
        public int? ReorderQuantity { get; set; }
        public int? MaximumLevel { get; set; }
        public int? SafetyLevel { get; set; }
        public int? BufferStock { get; set; }
        public int? LeadDays { get; set; }
        public long? Deficit { get; set; }
        public int? ProudctionBatchCount { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
