using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UniversityHealthInsurance.Data;
using UniversityHealthInsurance.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace healthfinal.Controllers
{
    public class AccountController : Controller
    {
        private readonly HealthDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(HealthDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Auth()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            
            if (user == null)
            {
                ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة");
                return View("Auth");
            }

            if (user.Password != password)
            {
                ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة");
                return View("Auth");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Register(string fullName, string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ModelState.AddModelError("", "كلمات المرور غير متطابقة");
                return View("Auth");
            }

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError("", "البريد الإلكتروني مسجل مسبقاً");
                return View("Auth");
            }

            var newUser = new UserModel
            {
                Name = fullName,
                Email = email,
                Password = password
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, newUser.UserID.ToString()),
                new Claim(ClaimTypes.Name, newUser.Name),
                new Claim(ClaimTypes.Email, newUser.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties();

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult ExternalLogin(string provider)
        {
            try
            {
                return Challenge(new AuthenticationProperties { RedirectUri = "/" }, provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during external login with provider: {provider}");
                ModelState.AddModelError(string.Empty, "An error occurred during external login. Please try again.");
                return View("Auth");
            }
        }

        public async Task<IActionResult> ExternalLoginCallback()
        {
            var authenticateResult = await HttpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);

            if (!authenticateResult.Succeeded)
                return RedirectToAction("LoginFailed");

            var externalUser = authenticateResult.Principal;

            var email = externalUser.FindFirst(ClaimTypes.Email)?.Value;
            var name = externalUser.FindFirst(ClaimTypes.Name)?.Value;
            var provider = authenticateResult.Properties.Items["LoginProvider"];
            var providerKey = externalUser.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (email == null || provider == null || providerKey == null)
                return RedirectToAction("LoginFailed");

            var existingSocialLogin = await _context.SocialLogins
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.ProviderName == provider && s.ProviderID == providerKey);

            if (existingSocialLogin != null)
            {
                HttpContext.Session.SetInt32("UserID", existingSocialLogin.UserID);
            }
            else
            {
                var newUser = new UserModel
                {
                    Name = name,
                    Email = email
                };
                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                var newSocialLogin = new SocialLogin
                {
                    UserID = newUser.UserID,
                    ProviderName = provider,
                    ProviderID = providerKey
                };
                _context.SocialLogins.Add(newSocialLogin);
                await _context.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserID", newUser.UserID);
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult LoginFailed()
        {
            return Content("Login failed. Please try again.");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Auth");
        }
    }
}
