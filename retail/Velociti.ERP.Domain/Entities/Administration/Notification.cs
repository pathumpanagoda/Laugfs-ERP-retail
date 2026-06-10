using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Notification
    {
        public enum NotificationTypeEnum
        {
            LicenceExpiry = 1,
            ProductReoderLevel = 2,
        }
        public int NotificationId { get; set; }
        public int CompanyId { get; set; }
        public byte TypeEnum { get; set; }
        [StringLength(200)]
        public string Description { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ViewedDateTime { get; set; }
        public int AssignedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreationDate { get; set; }
        public int ModifiedUserId { get; set; }
    }
}
