using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{    
    public class SemiFinishedGoodsProductionPlan  
    {
        public int SemiFinishedGoodsProductionPlanId { get; set; }
        [StringLength(50)]
        public string SemiFinishedGoodsProductionPlanCode { get; set; }
        public int? CompanyId { get; set; }
        public byte? RefDocTypeEnum { get; set; }
        public int? RefDocLineId { get; set; }
        [StringLength(50)]
        public string ProductionPlanCode { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? StartDateTime { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? EndDateTime { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActualStartDateTime { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActualEndDateTime { get; set; }
        public byte? StatusEnum { get; set; }
        public byte? TypeEnum { get; set; }
        public string TypeName { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string UnitOfMeasureName { get; set; }  
        public int? RequiredQuantity { get; set; }
        public int? ProductionQuantity { get; set; }
        public int? ProducedQuantity { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }
        public int? ReorderLevel { get; set; }
        public int? ReorderQuantity { get; set; }
        public int? MaximumLevel { get; set; }
        public int? SafetyLevel { get; set; }
        public int? BufferStock { get; set; }
        public int? LeadDays { get; set; }
        public long? Deficit { get; set; }
        public byte? Bomlevel { get; set; }
        public int? ProudctionBatchCount { get; set; }
        public int? ProductionOrderIdLinkedToRework { get; set; }
        public decimal? BatchWeight { get; set; }
    }
}
