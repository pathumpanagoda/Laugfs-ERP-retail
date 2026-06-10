using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Auth
{
    public class TokenRequest
    {
        private string refreshToken;
        public string Token { get; set; }
        public string RefreshToken
        {
            get
            {
                if (!String.IsNullOrEmpty(this.refreshToken))
                {
                    return this.refreshToken.ToUpper();
                }
                else
                {
                    return null;
                }
            }
            set
            {
                this.refreshToken = value;
            }
        }
    }
}
