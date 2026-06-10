using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ConsignmentStockTransferLine
    {
        public int ConsignmentStockTransferLineId { get; set; }
        public int GeneratedId { get; set; }
        public int? ConsignmentStockTransferId { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? BaseUnitOfMeasureId { get; set; }
        public int? DocUnitOfMeasureId { get; set; }
        [StringLength(50)]
        public string LotNumber { get; set; }
        [StringLength(50)]
        public string BatchNumber { get; set; }
        [StringLength(50)]
        public string SerialNumber { get; set; }

        public decimal? UnitCost { get; set; }
        public decimal? TransferCost { get; set; }
        public int? Quantity { get; set; }
        public string UnitOfMeasureName { get; set; }
        public decimal? FromOnHandQuantity { get; set; }
        public decimal? ToOnHandQuantity { get; set; }

        public long? FromAllocatedQuantity { get; set; }
        public long? ToAllocatedQuantity { get; set; }

        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public long? FromOnHandQuantityBaseUOM { get; set; }
        public long? ToOnHandQuantityBaseUOM { get; set; }
    }
}
