using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Utils
{
    public class AppSettings
    {
        public string Secret { get; set; }
        public TimeSpan TokenExpiresIn { get; set; }
        public string Client { get; set; }
        public TimeSpan RefreshTokenExpiresIn { get; set; }
    }
}
