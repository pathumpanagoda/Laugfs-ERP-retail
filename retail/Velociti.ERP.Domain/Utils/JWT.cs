using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Utils
{
    public class JWT
    {
        private readonly AppSettings appSettings;
        private readonly JwtSecurityTokenHandler tokenHandler;
        private readonly TokenValidationParameters tokenValidationParameters;

        public JWT(IOptions<AppSettings> appSettings, TokenValidationParameters tokenValidationParameters)
        {
            this.appSettings = appSettings.Value;
            this.tokenHandler = new JwtSecurityTokenHandler();
            this.tokenValidationParameters = tokenValidationParameters;
        }

        public SecurityToken CreateToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(this.appSettings.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Fullname),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("id", user.UserId.ToString()),
                }),
                Expires = DateTime.UtcNow.Add(this.appSettings.TokenExpiresIn),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            return this.tokenHandler.CreateToken(tokenDescriptor);
        }

        public string WriteToken(SecurityToken token)
        {
            return this.tokenHandler.WriteToken(token);
        }

        public ClaimsPrincipal GetPrincipalFromToken(string token)
        {
            try
            {
                var principal = this.tokenHandler.ValidateToken(token, this.tokenValidationParameters, out var validatedToken);
                if (IsJwtWithValidAlgorithm(validatedToken))
                {
                    return null;
                }
                return principal;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private bool IsJwtWithValidAlgorithm(SecurityToken validatedToken)
        {
            return (validatedToken is JwtSecurityToken jwtSecurityToken) && jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256Signature, StringComparison.InvariantCultureIgnoreCase);
        }
    }
}
