using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("UserSupervisors", Schema = "adm")]
    public partial class UserSupervisor
    {
        [Key]
        public int UserSupervisorId { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public int SupervisorId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }
        public int? TempId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        [InverseProperty("UserSupervisors")]
        public virtual Company Company { get; set; }
        [ForeignKey(nameof(UserId))]
        [InverseProperty("UserSupervisors")]
        public virtual User User { get; set; }

        [ForeignKey(nameof(SupervisorId))]
        public virtual User Supervisor { get; set; }

        [NotMapped]
        public string UserName { get; set; }

        [NotMapped]
        public string SupervisorName { get; set; }

        [NotMapped]
        public string CompanyName { get; set; }
    }
}
