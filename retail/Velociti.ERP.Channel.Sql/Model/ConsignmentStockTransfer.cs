using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("ConsignmentStockTransfers", Schema = "inv")]
    public partial class ConsignmentStockTransfer
    {
        public ConsignmentStockTransfer()
        {
            ConsignmentPurchaseOrderLines = new HashSet<ConsignmentPurchaseOrderLine>();
            ConsignmentStockTransferLines = new HashSet<ConsignmentStockTransferLine>();
        }

        [Key]
        public int ConsignmentStockTransferId { get; set; }
        public int? CompanyId { get; set; }
        public int? DepartmentId { get; set; }
        public int? CustomerId { get; set; }
        [Required]
        [StringLength(50)]
        public string DocNumber { get; set; }
        [StringLength(50)]
        public string RefDocNumber { get; set; }
        [Column("AODNumber")]
        [StringLength(50)]
        public string Aodnumber { get; set; }
        [Column(TypeName = "date")]
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public int? FromWarehouseId { get; set; }
        public int? ToWarehouseId { get; set; }
        [StringLength(255)]
        public string VehicleDetails { get; set; }
        [StringLength(1000)]
        public string Remarks { get; set; }
        [Column("SFAStatusEnum")]
        public byte? SfastatusEnum { get; set; }
        [Column("SFAMessage")]
        [StringLength(1000)]
        public string Sfamessage { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? SubmittedDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        [InverseProperty("ConsignmentStockTransfers")]
        public virtual Company Company { get; set; }
        [ForeignKey(nameof(CustomerId))]
        [InverseProperty("ConsignmentStockTransfers")]
        public virtual Customer Customer { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        [InverseProperty("ConsignmentStockTransfers")]
        public virtual Department Department { get; set; }
        [ForeignKey(nameof(FromWarehouseId))]
        [InverseProperty(nameof(Warehous.ConsignmentStockTransferFromWarehouses))]
        public virtual Warehous FromWarehouse { get; set; }
        [ForeignKey(nameof(ToWarehouseId))]
        [InverseProperty(nameof(Warehous.ConsignmentStockTransferToWarehouses))]
        public virtual Warehous ToWarehouse { get; set; }
        [InverseProperty(nameof(ConsignmentPurchaseOrderLine.ConsignmentStockTransfer))]
        public virtual ICollection<ConsignmentPurchaseOrderLine> ConsignmentPurchaseOrderLines { get; set; }
        [InverseProperty(nameof(ConsignmentStockTransferLine.ConsignmentStockTransfer))]
        public virtual ICollection<ConsignmentStockTransferLine> ConsignmentStockTransferLines { get; set; }
    }
}
