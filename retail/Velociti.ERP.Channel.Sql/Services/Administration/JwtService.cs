using AutoMapper;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Auth;
using Retail.ERP.Domain.Services.Administration;
using Retail.ERP.Domain.Utils;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class JwtService : IJwtService
    {
        private readonly AppSettings _appSettings;
        private readonly ITokenRepository _tokenRepository;
        private readonly IMapper _mapper;
        private readonly JWT _jwt;

        public JwtService(IOptions<AppSettings> appSettings, ITokenRepository tokenRepository, IMapper mapper, JWT jwt)
        {
            _appSettings = appSettings.Value;
            _tokenRepository = tokenRepository;
            _mapper = mapper;
            _jwt = jwt;
        }

        public AuthResponse CreateToken(User user, IEnumerable<Permission> permissions)
        {
            var securityToken = _jwt.CreateToken(user);

            var dbToken = new Model.Token()
            {
                JwtId = securityToken.Id,
                UserId = user.UserId,
                CreatedOn = DateTime.UtcNow,
                ExpiryOn = DateTime.UtcNow.Add(_appSettings.RefreshTokenExpiresIn)
            };

            _tokenRepository.Create(dbToken);

            return new AuthResponse()
            {
                Id = user.UserId,
                Token = _jwt.WriteToken(securityToken),
                RefreshToken = dbToken.TokenId.ToString(),
                ExpiresIn = (long)_appSettings.TokenExpiresIn.TotalSeconds,
                User = user,
                Permissions = permissions
            };
        }

        public Token FindToken(string token)
        {
            Model.Token dbToken = _tokenRepository.Find(token);
            return _mapper.Map<Token>(dbToken);
        }

        public AuthResponse UpdateToken(Token token)
        {
            var dbToken = _tokenRepository.Find(token.TokenId.ToString());
            dbToken.Used = true;
            _tokenRepository.Update(dbToken);

            dbToken = new Model.Token()
            {
                JwtId = token.JwtId,
                UserId = token.UserId,
                CreatedOn = DateTime.UtcNow,
                ExpiryOn = DateTime.UtcNow.Add(_appSettings.RefreshTokenExpiresIn),
            };

            _tokenRepository.Create(dbToken);

            var user = _mapper.Map<User>(dbToken.User);
            var securityToken = _jwt.CreateToken(user);

            return new AuthResponse()
            {
                Id = user.UserId,
                Token = _jwt.WriteToken(securityToken),
                RefreshToken = dbToken.TokenId.ToString(),
                ExpiresIn = (long)_appSettings.TokenExpiresIn.TotalSeconds,
                User = user
            };
        }
    }
}
