using CompanyEmployees.Entities.DataTransferObjects;
using CompanyEmployees.Entities.Models;
using CompanyEmployees.JwtFeatures;
using EmailService;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text.Encodings.Web;

namespace CompanyEmployees.Controllers;

[Route("api/accounts")]
[ApiController]
public class AccountsController : ControllerBase
{
    private const string LoginTokenPurpose = "TwoStepLogin";
    private const string GoogleProvider = "GOOGLE";

    private readonly UserManager<User> _userManager;
    private readonly JwtHandler _jwtHandler;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;

    public AccountsController(UserManager<User> userManager, JwtHandler jwtHandler,
        IEmailSender emailSender, IConfiguration configuration)
    {
        _userManager = userManager;
        _jwtHandler = jwtHandler;
        _emailSender = emailSender;
        _configuration = configuration;
    }

    [HttpPost("Registration")]
    public async Task<IActionResult> RegisterUser([FromBody] UserForRegistrationDto userForRegistration)
    {
        var user = new User
        {
            FirstName = userForRegistration.FirstName,
            LastName = userForRegistration.LastName,
            Email = userForRegistration.Email,
            UserName = userForRegistration.Email
        };

        var result = await _userManager.CreateAsync(user, userForRegistration.Password!);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description);

            return BadRequest(new RegistrationResponseDto { Errors = errors });
        }

        await _userManager.AddToRoleAsync(user, "Viewer");

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var param = new Dictionary<string, string?>
        {
            {"token", token },
            {"email", user.Email }
        };

        var callback = QueryHelpers.AddQueryString($"{_configuration["ClientUrl"]}/authentication/emailconfirmation", param);
        var message = new Message(new string[] { user.Email! }, "Email Confirmation token", CreateLink(callback), null);

        await _emailSender.SendEmailAsync(message);

        return StatusCode(201);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] UserForAuthenticationDto userForAuthentication)
    {
        var user = await _userManager.FindByNameAsync(userForAuthentication.Email!);
        if (user == null)
            return Unauthorized(new AuthResponseDto { ErrorMessage = "Invalid Authentication" });

        if (await _userManager.IsLockedOutAsync(user))
            return Unauthorized(new AuthResponseDto { ErrorMessage = "The account is locked out" });

        if (!await _userManager.CheckPasswordAsync(user, userForAuthentication.Password!))
        {
            await _userManager.AccessFailedAsync(user);

            if (await _userManager.IsLockedOutAsync(user))
            {
                await SendLockoutEmail(user);

                return Unauthorized(new AuthResponseDto { ErrorMessage = "The account is locked out" });
            }

            return Unauthorized(new AuthResponseDto { ErrorMessage = "Invalid Authentication" });
        }

        if (!await _userManager.IsEmailConfirmedAsync(user))
            return Unauthorized(new AuthResponseDto { ErrorMessage = "Email is not confirmed" });

        if (await _userManager.GetTwoFactorEnabledAsync(user))
            return await GenerateOTPFor2StepVerification(user);

        var token = await _jwtHandler.GenerateToken(user);

        await _userManager.ResetAccessFailedCountAsync(user);

        return Ok(new AuthResponseDto { IsAuthSuccessful = true, Token = token });
    }

    [HttpPost("TwoStepVerification")]
    public async Task<IActionResult> TwoStepVerification([FromBody] TwoFactorDto twoFactorDto)
    {
        var user = await _userManager.FindByEmailAsync(twoFactorDto.Email!);
        if (user is null || !await _userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultProvider,
            LoginTokenPurpose, twoFactorDto.LoginToken!))
            return BadRequest("Invalid Request");

        if (await _userManager.IsLockedOutAsync(user))
            return Unauthorized(new AuthResponseDto { ErrorMessage = "The account is locked out" });

        var providers = await _userManager.GetValidTwoFactorProvidersAsync(user);
        if (!providers.Contains(twoFactorDto.Provider!))
            return Unauthorized(new AuthResponseDto { ErrorMessage = "Invalid 2-Step Verification Provider." });

        var validVerification = await _userManager.VerifyTwoFactorTokenAsync(user, twoFactorDto.Provider!, twoFactorDto.Token!);
        if (!validVerification)
        {
            await _userManager.AccessFailedAsync(user);

            if (await _userManager.IsLockedOutAsync(user))
            {
                await SendLockoutEmail(user);

                return Unauthorized(new AuthResponseDto { ErrorMessage = "The account is locked out" });
            }

            return BadRequest("Invalid Token Verification");
        }

        var token = await _jwtHandler.GenerateToken(user);

        await _userManager.ResetAccessFailedCountAsync(user);

        return Ok(new AuthResponseDto { IsAuthSuccessful = true, Token = token });
    }

    [HttpPost("ExternalLogin")]
    public async Task<IActionResult> ExternalLogin([FromBody] ExternalAuthDto externalAuth)
    {
        if (externalAuth.Provider != GoogleProvider)
            return BadRequest("Invalid External Authentication.");

        var payload = await _jwtHandler.VerifyGoogleToken(externalAuth);
        if (payload == null || !payload.EmailVerified)
            return BadRequest("Invalid External Authentication.");

        var info = new UserLoginInfo(GoogleProvider, payload.Subject, GoogleProvider);

        var user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
        if (user == null)
        {
            user = await _userManager.FindByEmailAsync(payload.Email);
            if (user == null)
            {
                user = new User { Email = payload.Email, UserName = payload.Email, EmailConfirmed = true };

                var result = await _userManager.CreateAsync(user);
                if (!result.Succeeded)
                    return BadRequest("Invalid External Authentication.");

                await _userManager.AddToRoleAsync(user, "Viewer");
            }
            else if (!user.EmailConfirmed || !IsGoogleAuthoritative(payload))
            {
                return BadRequest("An account with this email already exists. Log in with your password.");
            }

            await _userManager.AddLoginAsync(user, info);
        }

        if (await _userManager.IsLockedOutAsync(user))
            return Unauthorized(new AuthResponseDto { ErrorMessage = "The account is locked out" });

        if (await _userManager.GetTwoFactorEnabledAsync(user))
            return await GenerateOTPFor2StepVerification(user);

        var token = await _jwtHandler.GenerateToken(user);

        return Ok(new AuthResponseDto { IsAuthSuccessful = true, Token = token });
    }

    // Google's rule: a Gmail address, or a verified address in a Google Workspace domain.
    private static bool IsGoogleAuthoritative(GoogleJsonWebSignature.Payload payload) =>
        payload.Email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase)
            || !string.IsNullOrEmpty(payload.HostedDomain);

    [HttpPost("ForgotPassword")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
    {
        var user = await _userManager.FindByEmailAsync(forgotPasswordDto.Email!);
        if (user == null)
            return Ok();

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var param = new Dictionary<string, string?>
        {
            {"token", token },
            {"email", user.Email }
        };

        var callback = QueryHelpers.AddQueryString($"{_configuration["ClientUrl"]}/authentication/resetpassword", param);
        var message = new Message(new string[] { user.Email! }, "Reset password token", CreateLink(callback), null);

        await _emailSender.SendEmailAsync(message);

        return Ok();
    }

    [HttpPost("ResetPassword")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
    {
        var user = await _userManager.FindByEmailAsync(resetPasswordDto.Email!);
        if (user == null)
            return BadRequest(new { Errors = new[] { "Invalid token." } });

        var resetPassResult = await _userManager.ResetPasswordAsync(user, resetPasswordDto.Token!, resetPasswordDto.Password!);
        if (!resetPassResult.Succeeded)
        {
            var errors = resetPassResult.Errors.Select(e => e.Description);

            return BadRequest(new { Errors = errors });
        }

        await _userManager.SetLockoutEndDateAsync(user, null);

        return Ok();
    }

    [HttpGet("EmailConfirmation")]
    public async Task<IActionResult> EmailConfirmation([FromQuery] string email, [FromQuery] string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return BadRequest("Invalid Email Confirmation Request");

        var confirmResult = await _userManager.ConfirmEmailAsync(user, token);
        if (!confirmResult.Succeeded)
            return BadRequest("Invalid Email Confirmation Request");

        return Ok();
    }

    private async Task<IActionResult> GenerateOTPFor2StepVerification(User user)
    {
        var providers = await _userManager.GetValidTwoFactorProvidersAsync(user);
        if (!providers.Contains("Email"))
            return Unauthorized(new AuthResponseDto { ErrorMessage = "Invalid 2-Step Verification Provider." });

        var token = await _userManager.GenerateTwoFactorTokenAsync(user, "Email");
        var message = new Message(new string[] { user.Email! }, "Authentication token", token, null);

        await _emailSender.SendEmailAsync(message);

        var loginToken = await _userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultProvider, LoginTokenPurpose);

        return Ok(new AuthResponseDto { Is2StepVerificationRequired = true, Provider = "Email", LoginToken = loginToken });
    }

    private async Task SendLockoutEmail(User user)
    {
        var link = CreateLink($"{_configuration["ClientUrl"]}/authentication/forgotpassword");
        var content = $"Your account is locked out. To reset the password click this link: {link}";
        var message = new Message(new string[] { user.Email! }, "Locked out account information", content, null);

        await _emailSender.SendEmailAsync(message);
    }

    private static string CreateLink(string uri)
    {
        var encodedUri = HtmlEncoder.Default.Encode(uri);

        return $"<a href=\"{encodedUri}\">{encodedUri}</a>";
    }
}
