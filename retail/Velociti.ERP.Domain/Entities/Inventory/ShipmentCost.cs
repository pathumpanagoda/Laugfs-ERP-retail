using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ShipmentCost : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
            Reversed = 4,
        }

        public enum Apportionment
        {
            NetValueBased = 1,
            QuantityBased = 2,
            ManualPercentageBased = 3,
            ManualValueBased = 4
        }

        public int ShipmentCostId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        [StringLength(50)]
        public string RefDocNumber { get; set; }
        public int? ShipmentQualityControlId { get; set; }
        public int? CompanyId { get; set; }
        public byte? StatusEnum { get; set; }
        public byte? ApportionmentEnum { get; set; }
        public decimal? TotalAllocatedCharges { get; set; }
        public decimal? TotalUnAllocatedCharges { get; set; }
        public int? DepartmentId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public decimal? FinalValue { get; set; }


        public string StatusName { get; set; }
        public string ApportionmentName { get; set; }
        public string ReferenceNumber { get; set; }
        public byte? AssetTypeEnum { get; set; }
        public string GRNDocNumber { get; set; }
        public int? GrnId { get; set; }
        public string OriginatorName { get; set; }
        public IEnumerable<CostingWarehouse> CostingWarehous { get; set; }
    }

    public class ShipmentCostLinesToConvert 
    {
        public ShipmentCostLinesToConvert()
        {
            ShipmentCostLineIds = new List<int>();
        }
        [Required]
        public int CompanyId { get; set; }
        public int? ModifiedUserId { get; set; }
        public IEnumerable<int> ShipmentCostLineIds { get; set; }
    }
}
