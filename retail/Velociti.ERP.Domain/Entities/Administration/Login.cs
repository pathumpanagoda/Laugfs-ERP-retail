using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Login
    {
        public int LoginId { get; set; }
        //public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public int? ModifiedUserId { get; set; }
        //public User User { get; set; }
    }
}
