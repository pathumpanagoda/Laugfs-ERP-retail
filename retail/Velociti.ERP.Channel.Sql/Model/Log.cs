using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("Log", Schema = "cmn")]
    public partial class Log
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Application { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime Logged { get; set; }
        [Required]
        [StringLength(50)]
        public string Level { get; set; }
        [Required]
        public string Message { get; set; }
        [StringLength(250)]
        public string Logger { get; set; }
        public string Callsite { get; set; }
        public string StackTrace { get; set; }
        public string InnerException { get; set; }
        public int? TempId { get; set; }
    }
}
