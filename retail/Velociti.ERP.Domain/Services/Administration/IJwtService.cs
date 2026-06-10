using System.Collections.Generic;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Auth;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IJwtService
    {
        AuthResponse CreateToken(User user, IEnumerable<Permission> permissions);

        Token FindToken(string token);

        AuthResponse UpdateToken(Token token);
    }
}
