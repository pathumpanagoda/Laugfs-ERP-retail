using Microsoft.Owin.Security;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using Web.Auth;
using Web.Models;

namespace Web.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);

                string serviceUrl = ConfigurationManager.AppSettings["ServiceUrl"] + "administration/identity/authenticate";

                using (var httpClient = new HttpClient())
                {
                    var jsonObject = new
                    {
                        username = model.Email,
                        password = model.Password,
                    };

                    var content = new StringContent(JsonConvert.SerializeObject(jsonObject), System.Text.Encoding.UTF8, "application/json");
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                HttpResponseMessage result = httpClient.PostAsync(serviceUrl, content).Result;
                    
                    string resultContent = result.Content.ReadAsStringAsync().Result;

                if (!result.IsSuccessStatusCode)
                {
                    if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        ModelState.AddModelError("", "Invalid username or password.");
                        return View(model);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Login failed: " + resultContent);
                        return View(model);
                    }
                }


                var authResponse = JsonConvert.DeserializeObject<AuthResponse>(resultContent);

                    AuthenticationProperties options = new AuthenticationProperties
                    {
                        AllowRefresh = true,
                        IsPersistent = model.RememberMe,
                        ExpiresUtc = DateTime.UtcNow.AddSeconds(authResponse.ExpiresIn)
                    };

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.PrimarySid, authResponse.User.UserId.ToString()),
                        new Claim(ClaimTypes.Sid, authResponse.User.EmployeeId.ToString()),
                        new Claim(ClaimTypes.GivenName, authResponse.User.Fullname),
                        new Claim(ClaimTypes.Name, authResponse.User.DisplayName),
                        new Claim(UserSession.DefaultCompanyIdClaim, authResponse.User.DefaultCompanyId.ToString()),
                        new Claim(UserSession.DefaultDepartmentIdClaim, authResponse.User.DefaultDepartmentId.ToString()),
                        new Claim(UserSession.DesignationTypeEnumClaim, authResponse.User.DesignationTypeEnum.ToString()),
                        new Claim(UserSession.DesignationNameClaim, authResponse.User.DesignationName),
                        new Claim(UserSession.NotificationMessage, authResponse.User.NotificationMessage ?? string.Empty),
                        new Claim("AccessToken", string.Format("Bearer {0}", authResponse.Token))
                    };

                    foreach (var permission in authResponse.Permissions)
                    {
                        var claimCalue = $"{permission.ModuleName}|{permission.ResourceName}|{permission.CrudPermission}";
                        claims.Add(new Claim(UserSession.UserPermission, claimCalue));
                    }

                    var identity = new ClaimsIdentity(claims, "ApplicationCookie");

                    Request.GetOwinContext().Authentication.SignIn(options, identity);
                }

                return RedirectToLocal(returnUrl);
          

        }

        public ActionResult LogOut()
        {
            Request.GetOwinContext().Authentication.SignOut("ApplicationCookie");

            return RedirectToAction("Login");
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }

}