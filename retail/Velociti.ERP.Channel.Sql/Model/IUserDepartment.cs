using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("I_User_Departments")]
    public partial class IUserDepartment
    {
        [StringLength(255)]
        public string UserName { get; set; }
        [StringLength(255)]
        public string Department { get; set; }
    }
}
