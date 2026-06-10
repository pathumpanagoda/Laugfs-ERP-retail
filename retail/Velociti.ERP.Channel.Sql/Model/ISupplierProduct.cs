using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("I_Supplier_Products")]
    public partial class ISupplierProduct
    {
        [StringLength(255)]
        public string ProductCode { get; set; }
        [StringLength(255)]
        public string SupplierName { get; set; }
    }
}
