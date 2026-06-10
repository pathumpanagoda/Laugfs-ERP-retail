using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
  public class Palatalizing : AbstractDTO
    {
        public int WarehouseProductId { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }  
        public int ProductId { get; set; }
        [StringLength(50)]
        public string LotNumber { get; set; }
        [StringLength(50)]
        public string BatchNumber { get; set; }
        [StringLength(50)]
        public string SerialNumber { get; set; }
        public decimal? UnitCost { get; set; }
        public int UnitOfMeasureId { get; set; }
        public string UnitOfMeasure1 { get; set; }  
        public int? AllocatedQuantity { get; set; }
        public int? OnHandQuantity { get; set; }
        public int? PhysicalQuantity { get; set; }
        public DateTime? ProductExpiryDate { get; set; }
        public DateTime? WarrantyDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string Grade { get; set; }
        public string PalletCode { get; set; }
        public string UnitOfMeasureName { get; set; }
        public int FromOnHandQuantity { get; set; }
        public int ToOnHandQuantity { get; set; }
        public int TransferQuantity  { get; set; }
        public decimal? TransferCost  { get; set; }
        public byte? NatureEnum { get; set; }
        public Product Products { get; set; }
        public string Remarks { get; set; }
        public IEnumerable<WarehouseProduct> WarehouseProducts { get; set; }

    }
}
