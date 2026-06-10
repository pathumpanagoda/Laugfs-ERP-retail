using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Auth
{
    public class AuthRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
