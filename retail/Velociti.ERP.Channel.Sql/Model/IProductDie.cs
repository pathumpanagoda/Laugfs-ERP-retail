using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("I_Product_Die")]
    public partial class IProductDie
    {
        [StringLength(255)]
        public string ProductCode { get; set; }
        [StringLength(255)]
        public string DieCode { get; set; }
    }
}
