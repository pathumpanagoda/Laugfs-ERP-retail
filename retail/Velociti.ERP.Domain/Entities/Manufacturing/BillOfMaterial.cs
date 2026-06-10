using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{    
    public class BillOfMaterial  
    {
        public enum Category  
        {
            FinishedGoods = 1,
            SemiFinishedGoods = 2,
            SemiFinishedGoodsRework = 3
        }
        public int BillOfMaterialId { get; set; }
        public int? CompanyId { get; set; }
        [Column("BOMCode")]
        [StringLength(50)]
        public string Bomcode { get; set; }
        [Column("BOMDescription")]
        [StringLength(255)]
        public string Bomdescription { get; set; }
        public byte? CategoryEnum { get; set; }
        public string CategoryName { get; set; }  
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }  
        public int? Quantity { get; set; }
        public decimal? Scrap { get; set; }
        public int? Duration { get; set; }
        public int? BrandId { get; set; }
        public decimal? PackagePrice { get; set; }
        public decimal? Commission { get; set; }
        public decimal? TotalMaterialCost { get; set; }
        public DateTime? CreationDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? SubmittedDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public virtual IEnumerable<BillOfMaterialLine> BillOfMaterialLines { get; set; }    

    }
}
