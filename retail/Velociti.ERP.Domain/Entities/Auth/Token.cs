using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Auth
{
    public class Token
    {
        public Guid TokenId { get; set; }
        public string JwtId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ExpiryOn { get; set; }
        public bool Used { get; set; }
        public bool Invalidated { get; set; }
        public int UserId { get; set; }
    }
}
