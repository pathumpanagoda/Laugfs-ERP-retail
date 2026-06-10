using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Auth;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IAuthService
    {
        Task<AuthResponse> Authenticate(string username, string password);
        AuthResponse RefreshToken(string token, string refreshToken);
    }
}
