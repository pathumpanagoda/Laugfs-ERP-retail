using System.Collections.Generic;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Entities.Auth
{
    public class AuthResponse
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public long ExpiresIn { get; set; }
        public string Error { get; set; }
        public User User { get; set; }
        public IEnumerable<Permission> Permissions { get; set; }
    }
}
