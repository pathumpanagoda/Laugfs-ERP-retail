using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{    
    public class SemiFinishedGoodsProductionPlanSummary
    {
        public int SemiFinishedGoodsProductionPlanSummaryId { get; set; }
        public int? Id { get; set; }
        public int? CompanyId { get; set; }
        public byte? TypeEnum { get; set; }
        public string TypeName { get; set; }
        public DateTime? StartDateTime { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? EndDateTime { get; set; }
        [Column(TypeName = "datetime")]
        public byte? StatusEnum { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string UnitOfMeasureName { get; set; }
        public int? RequiredQuantity { get; set; }
        public int? ProductionQuantity { get; set; }
        public int? ProductionBatchCount { get; set; }
        public int? ProducedQuantity { get; set; }
        public int? ProducedBatchCount { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        
    }
}
