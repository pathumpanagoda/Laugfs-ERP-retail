using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class Warehouse
    {
        public enum WarehouseType
        {
            Physical = 1,
            Virtual = 2, 
            WIP = 3,
            Quarantine = 4
        }

        public enum WarehouseNature
        {
            NA = 0,
            SemiFinishedGoods = 1,
            SemiFinishedGoodManufacturing = 2,
            FinishedGoodManufacturing = 3,
            FinishedGoods = 4
        }

        public int WarehouseId { get; set; }
        [Required]
        [StringLength(50)]
        public string WarehouseCode { get; set; }
        [Required]
        [StringLength(255)]
        public string WarehouseName { get; set; }
        public int? CompanyId { get; set; }
        [StringLength(255)]
        public string ShippingAddress { get; set; }
        public bool? IsAutoGenerateLotNumbers { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? NatureEnum { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool AllowToDeactivate { get; set; }

        public string TypeName { get; set; }
        public string NatureName { get; set; }
    }
}
