using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Web.Auth
{
    public interface IUserSession
    {
        string UserId { get; }
        string EmployeeId { get; }
        string UserFullName { get; }
        string Username { get; }
        string BearerToken { get; }
        string DefaultCompanyId { get; }
        string DefaultDepartmentId { get; }
        string DesignationTypeEnum { get; }
        string DesignationName { get; }
        string Notification { get; }

        IEnumerable<Claim> FindAllClaims(string claimType);
    }
}
