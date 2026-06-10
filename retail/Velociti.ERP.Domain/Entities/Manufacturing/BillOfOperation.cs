using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{    
    public class BillOfOperation
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
        }
        public enum Category  
        {
            FinishedGoods = 1,
            SemiFinishedGoods = 2
        }
        public int BillOfOperationId { get; set; }
        public int? CompanyId { get; set; }
        [Column("BOOCode")]
        [StringLength(50)]
        public string Boocode { get; set; }
        [Column("BOODescription")]
        [StringLength(255)]
        public string Boodescription { get; set; }
        public byte? CategoryEnum { get; set; }
        public string CategoryName { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }  
        public string ProductName { get; set; }
        public int? BillOfMaterialId { get; set; }
        public int? Quantity { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public string BillOfMaterialName { get; set; }  
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? SubmittedDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public IEnumerable<BillOfOperationLine> BillOfOperationLines { get; set; }
        public IEnumerable<BillOfOperationLineDetail> BillOfOperationLineDetails { get; set; }  
    }
}
