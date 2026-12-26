using System.Security.Claims;
using IdentityByExamples.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityByExamples.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public AccountController(UserManager<User> userManager, SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExternalLogin(string provider, string? returnUrl = null)
    {
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
        var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return Challenge(properties, provider);
    }

    [HttpGet]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null)
    {
        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
        if (signInResult.Succeeded)
        {
            return RedirectToLocal(returnUrl);
        }

        ViewData["ReturnUrl"] = returnUrl;
        ViewData["Provider"] = info.LoginProvider;

        if (signInResult.IsLockedOut || signInResult.IsNotAllowed)
        {
            ModelState.AddModelError("", signInResult.IsLockedOut ? "The account is locked out" : "Invalid Login Attempt");
            return View(nameof(Login));
        }

        var email = GetVerifiedEmail(info);
        if (email == null)
        {
            ModelState.AddModelError("", "The external provider didn't verify your email address");
            return View(nameof(Login));
        }

        var user = await _userManager.FindByEmailAsync(email);
        return View(nameof(ExternalLogin), new ExternalLoginModel { Email = email, AccountExists = user != null });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExternalLoginConfirmation(string? password, string? returnUrl = null)
    {
        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var email = GetVerifiedEmail(info);
        if (email == null)
        {
            return RedirectToAction(nameof(Login));
        }

        ViewData["ReturnUrl"] = returnUrl;
        ViewData["Provider"] = info.LoginProvider;

        var user = await _userManager.FindByEmailAsync(email);
        var model = new ExternalLoginModel { Email = email, AccountExists = user != null };

        if (user != null)
        {
            var passwordResult = await _signInManager.CheckPasswordSignInAsync(user, password ?? "", lockoutOnFailure: true);
            if (!passwordResult.Succeeded)
            {
                ModelState.AddModelError("", passwordResult.IsLockedOut ? "The account is locked out" : "Invalid Login Attempt");
                return View(nameof(ExternalLogin), model);
            }
        }
        else
        {
            user = new User { UserName = email, Email = email, EmailConfirmed = true };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                return ExternalLoginErrors(createResult, model);
            }
        }

        var result = await _userManager.AddLoginAsync(user, info);
        if (!result.Succeeded)
        {
            return ExternalLoginErrors(result, model);
        }

        return RedirectToAction(nameof(ExternalLoginCallback), new { returnUrl });
    }

    private ViewResult ExternalLoginErrors(IdentityResult result, ExternalLoginModel model)
    {
        foreach (var error in result.Errors)
        {
            ModelState.TryAddModelError(error.Code, error.Description);
        }

        return View(nameof(ExternalLogin), model);
    }

    private static string? GetVerifiedEmail(ExternalLoginInfo info)
    {
        var isVerified = bool.TryParse(info.Principal.FindFirstValue("email_verified"), out var value) && value;

        return isVerified ? info.Principal.FindFirstValue(ClaimTypes.Email) : null;
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        else
            return RedirectToAction(nameof(HomeController.Index), "Home");
    }
}
