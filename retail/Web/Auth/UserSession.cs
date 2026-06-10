using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace Web.Auth
{
    public class UserSession : IUserSession
    {
        public static readonly string DefaultCompanyIdClaim = "DefaultCompanyId";
        public static readonly string DefaultDepartmentIdClaim = "DefaultDepartmentId";
        public static readonly string DesignationTypeEnumClaim = "DesignationTypeEnum";
        public static readonly string DesignationNameClaim = "DesignationName";
        public static readonly string NotificationMessage = "NotificationMessage";
        public static readonly string UserPermission = "UserPermission";

        public string UserId
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(ClaimTypes.PrimarySid).Value; }
        }

        public string EmployeeId
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(ClaimTypes.Sid).Value; }
        }

        public string UserFullName
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(ClaimTypes.GivenName).Value; }
        }

        public string Username
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(ClaimTypes.Name).Value; }
        }

        public string BearerToken
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst("AccessToken").Value; }
        }

        public string DefaultCompanyId
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(DefaultCompanyIdClaim).Value; }
        }

        public string DefaultDepartmentId
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(DefaultDepartmentIdClaim).Value; }
        }

        public string DesignationTypeEnum
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(DesignationTypeEnumClaim).Value; }
        }

        public string DesignationName
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(DesignationNameClaim).Value; }
        }

        public string Notification
        {
            get { return ((ClaimsPrincipal)HttpContext.Current.User).FindFirst(NotificationMessage).Value; }
        }

        public IEnumerable<Claim> FindAllClaims(string claimType)
        {
            var claimPrincipal = (ClaimsPrincipal)HttpContext.Current.User;
            return claimPrincipal.FindAll(claimType);
        }
    }
}