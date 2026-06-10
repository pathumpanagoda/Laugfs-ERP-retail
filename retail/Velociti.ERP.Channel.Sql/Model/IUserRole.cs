using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("I_User_Roles")]
    public partial class IUserRole
    {
        [StringLength(255)]
        public string UserName { get; set; }
        [StringLength(255)]
        public string Role { get; set; }
    }
}
