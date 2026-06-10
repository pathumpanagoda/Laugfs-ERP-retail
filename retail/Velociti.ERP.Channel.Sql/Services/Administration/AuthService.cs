using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Services.Administration;
using Retail.ERP.Domain.Utils;
using System.Linq;
using System.IdentityModel.Tokens.Jwt;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Auth;
using System.Threading.Tasks;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class AuthService : IAuthService
    {
        private readonly AppSettings _appSettings;
        private readonly JWT _jwt;
        private readonly ILoginRepository _lognRepository;
        private readonly IPasswordPolicyRepository _passwordPolicyRepository;
        private readonly IUsersRepository _usersRepository;
        private readonly IUserCompanyRepository _userCompanyRepository;
        private readonly IUserDepartmentsRepository _userDepartmentsRepository;
        private readonly IPermissionRepository _permissionRepository;
        private readonly IAppSettingsRepository _appSettingsRepository;
        private readonly IMapper _mapper;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(IOptions<AppSettings> appSettings
            , IUsersRepository usersRepository
            , IUserCompanyRepository userCompanyRepository
            , IUserDepartmentsRepository userDepartmentsRepository
            , ILoginRepository lognRepository
            , IPasswordPolicyRepository passwordPolicyRepository
            , IPermissionRepository permissionRepository
            , IAppSettingsRepository appSettingsRepository
            , IMapper mapper
            , IJwtService jwtService
            , IPasswordHasher<User> passwordHasher, JWT jwt)
        {
            _appSettings = appSettings.Value;
            _userCompanyRepository = userCompanyRepository;
            _userDepartmentsRepository = userDepartmentsRepository;
            _usersRepository = usersRepository;
            _lognRepository = lognRepository;
            _passwordPolicyRepository = passwordPolicyRepository;
            _permissionRepository = permissionRepository;
            _appSettingsRepository = appSettingsRepository;
            _mapper = mapper;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
            _jwt = jwt;
        }

        public async Task<AuthResponse> Authenticate(string username, string password)
        {
            Model.Login dbLogin = await _lognRepository.FindAsync(username);

            if (dbLogin != null)
            {
                Login login = _mapper.Map<Login>(dbLogin);
                User user = _mapper.Map<User>(await _usersRepository.FindByIdAsync(login.LoginId));

                Model.UserCompany defaultCompany = await _userCompanyRepository.GetDefaultCompanyAsync(user.UserId);
                Model.UserDepartment defaultDepartment = await _userDepartmentsRepository.GetDefaultDepartmentAsync(user.UserId);
                Model.PasswordPolicy passwordPolicy = await _passwordPolicyRepository.GetByCompanyIdAsync(defaultCompany.CompanyId);

                if (dbLogin.PasswordExpiryDate.HasValue && DateTime.Now.Date > dbLogin.PasswordExpiryDate.Value.Date)
                    throw new Exception("Password has been expired.");

                if (dbLogin.LockoutEnabled.HasValue && dbLogin.LockoutEnabled.Value && dbLogin.LockoutEndDate.HasValue && DateTime.Now < dbLogin.LockoutEndDate)
                    throw new Exception($"Your account has been blocked. Please try again after {passwordPolicy?.LockoutPeriod} minitues.");

                if (dbLogin.PasswordExpiryDate.HasValue && passwordPolicy.ExpiryPeriod > 0 && passwordPolicy.NotificationPeriod > 0)
                {
                    int daysToExpire = dbLogin.PasswordExpiryDate.Value.Date.Subtract(DateTime.Now.Date).Days;

                    if (daysToExpire <= passwordPolicy.NotificationPeriod.Value)
                        user.NotificationMessage = $"Your password will be expired within {daysToExpire} days.";
                }

                user.DefaultCompanyId = defaultCompany.CompanyId;
                user.DefaultDepartmentId = defaultDepartment != null ? defaultDepartment.DepartmentId : 0;
                user.DesignationTypeEnum = defaultCompany.Designation?.TypeEnum;
                user.DesignationName = defaultCompany.Designation?.DesignationName;
                user.EmployeeId = defaultCompany.EmployeeId ?? 0;

                var appSettings = await _appSettingsRepository.GetAllAsync(user.DefaultCompanyId);
                if (appSettings.EffectiveDate.HasValue && appSettings.EffectiveDate < DateTime.Now)
                    throw new Exception("Invalid login");

                var userPermissions = await _permissionRepository.GetPermissionsByUserAsync(user.UserId);

                if (_passwordHasher.VerifyHashedPassword(user, login.PasswordHash, password) == PasswordVerificationResult.Success)
                {
                    if (dbLogin.AccessFailedCount > 0)
                    {
                        dbLogin.AccessFailedCount = 0;
                        dbLogin.LockoutEnabled = false;
                        dbLogin.LockoutEndDate = null;

                        await _lognRepository.SaveAsync(dbLogin);
                    }

                    return _jwtService.CreateToken(user, userPermissions);
                }
                else
                {
                    if (passwordPolicy == null)
                        return null;

                    dbLogin.AccessFailedCount = dbLogin.AccessFailedCount.HasValue ? dbLogin.AccessFailedCount + 1 : 1;

                    if (dbLogin.AccessFailedCount >= passwordPolicy.MaxFailedAccessAttempts)
                    {
                        dbLogin.LockoutEnabled = true;
                        dbLogin.LockoutEndDate = DateTime.Now.AddMinutes(passwordPolicy.LockoutPeriod ?? default);
                    }

                    await _lognRepository.SaveAsync(dbLogin);
                }
            }

            return null;
        }

        public AuthResponse RefreshToken(string token, string refreshToken)
        {
            var validateToken = _jwt.GetPrincipalFromToken(token);

            if (validateToken == null)
            {
                return new AuthResponse() { Error = "Invalid token" };
            }

            var expiryDateUnix = Int64.Parse(validateToken.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value);
            var expiryDateTimeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(expiryDateUnix);

            if (expiryDateTimeUtc > DateTime.UtcNow)
            {
                return new AuthResponse() { Error = "Token is not expired" };
            }

            var jti = validateToken.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Jti).Value;
            var persistedtoken = _jwtService.FindToken(refreshToken);

            if (persistedtoken == null)
            {
                return new AuthResponse() { Error = "Refresh token does not exist" };
            }

            if (DateTime.UtcNow > persistedtoken.ExpiryOn)
            {
                return new AuthResponse() { Error = "Refresh token has expired" };
            }

            if (persistedtoken.Invalidated)
            {
                return new AuthResponse() { Error = "Refresh token is invalid" };
            }

            if (persistedtoken.Used)
            {
                return new AuthResponse() { Error = "Refresh token has been used" };
            }

            if (persistedtoken.JwtId != jti)
            {
                return new AuthResponse() { Error = "Refresh token does not match with JWT" };
            }

            return _jwtService.UpdateToken(persistedtoken);
        }
    }
}
