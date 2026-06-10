using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class MachineStockTransfer
    {
        public int? ProductionOrderId { get; set; }
        public int? SrcWarehouseId { get; set; }
        public int? SrcMachineId { get; set; }
        public int? DstMachineId { get; set; }
        public int? ProductId { get; set; }
        public int? Quantity { get; set; }
        public string Barcode { get; set; }
    }
}
