using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class BillOfMaterialLine
    {
        public string GeneratedId { get; set; }
        public int BillOfMaterialLineId { get; set; }
        public int BillOfMaterialId { get; set; }
        public int? ProductId { get; set; }
        public int? ProductCategoryId { get; set; }
        public string ProductCategoryName { get; set; }
        public int? UnitOfMeasureId { get; set; }  
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string UnitOfMeasure { get; set; }
        public int? Quantity { get; set; }
        public int? SecondaryUnitOfMeasureId { get; set; }
        public string SecondaryUnitOfMeasureName { get; set; }
        public decimal? MaterialCost { get; set; }
        public bool? IsMandatoryProduct { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
