using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("HOReturnStockTransferDetails", Schema = "inv")]
    public partial class HoreturnStockTransferDetail
    {
        [Key]
        [Column("HOReturnStockTransferDetailId")]
        public int HoreturnStockTransferDetailId { get; set; }
        [Column("HOReturnStockTransferLineId")]
        public int? HoreturnStockTransferLineId { get; set; }
        [StringLength(50)]
        public string BatchNumber { get; set; }
        [StringLength(50)]
        public string SerialNumber { get; set; }
        public int? Quantity { get; set; }
        [Column(TypeName = "money")]
        public decimal? TransferCost { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }
        [Column(TypeName = "money")]
        public decimal? UnitCost { get; set; }

        [ForeignKey(nameof(HoreturnStockTransferLineId))]
        [InverseProperty("HoreturnStockTransferDetails")]
        public virtual HoreturnStockTransferLine HoreturnStockTransferLine { get; set; }
    }
}
