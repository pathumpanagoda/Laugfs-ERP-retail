using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
  public class WarehouseProduct : AbstractDTO
    {
        public enum GradeEnum
        {
            A = 1,
            IA = 2,
            REWORK = 3,
            SCRAP = 4
        }

        public int WarehouseProductId { get; set; }
        public int WarehouseId { get; set; }
        public int? CompanyId { get; set; }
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
        public long? AllocatedQuantity { get; set; }
        public long? OnHandQuantity { get; set; }
        public decimal? OnHandQuantityInDecimal { get; set; }
        public long? PhysicalQuantity { get; set; }
        public DateTime? ProductExpiryDate { get; set; }
        public DateTime? WarrantyDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string ProductBrand { get; set; }
        public int ProductBrandId { get; set; }
        public string Grade { get; set; }
        public string PalletCode { get; set; }
        public string UnitOfMeasureName { get; set; }
        public long FromOnHandQuantity { get; set; }
        public long ToOnHandQuantity { get; set; }
        public long TransferQuantity  { get; set; }
        public decimal? TransferCost  { get; set; }
        public byte? NatureEnum { get; set; }
        public Product Products { get; set; }
        public string Remarks { get; set; }
        public int? SequenceNumber { get; set; }
        //public IEnumerable<WarehouseProduct> WarehouseProducts { get; set; }

        //  public Product Product { get; set; }

        // public UnitOfMeasure UnitOfMeasure { get; set; }

        //  public Warehous Warehouse { get; set; }
    }
}
