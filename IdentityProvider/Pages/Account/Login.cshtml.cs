using Duende.IdentityServer;
using Duende.IdentityServer.Events;
using Duende.IdentityServer.Services;
using Duende.IdentityServer.Test;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace IdentityProvider.Pages.Account;

public class LoginModel : PageModel
{
    private readonly TestUserStore _users;
    private readonly IIdentityServerInteractionService _interaction;
    private readonly IEventService _events;
    private readonly ILogger<LoginModel> _logger;

    [BindProperty]
    public InputModel Input { get; set; } = new InputModel();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public string? ErrorMessage { get; set; }

    public LoginModel(
        TestUserStore users,
        IIdentityServerInteractionService interaction,
        IEventService events,
        ILogger<LoginModel> logger)
    {
        _users = users;
        _interaction = interaction;
        _events = events;
        _logger = logger;
    }

    public void OnGet()
    {
        _logger.LogInformation("Login page accessed. ReturnUrl: {ReturnUrl}", ReturnUrl);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Validate credentials
        if (_users.ValidateCredentials(Input.Username, Input.Password))
        {
            var user = _users.FindByUsername(Input.Username);
            if (user != null)
            {
                await _events.RaiseAsync(new UserLoginSuccessEvent(
                    user.Username, 
                    user.SubjectId, 
                    user.Username));

                // Issue authentication cookie
                var props = new AuthenticationProperties
                {
                    IsPersistent = Input.RememberLogin,
                    ExpiresUtc = DateTimeOffset.UtcNow.Add(TimeSpan.FromHours(12))
                };

                var isuser = new IdentityServerUser(user.SubjectId)
                {
                    DisplayName = user.Username,
                    AdditionalClaims = user.Claims.ToArray()
                };

                await HttpContext.SignInAsync(isuser, props);

                _logger.LogInformation("User {Username} logged in successfully", Input.Username);

                if (!string.IsNullOrEmpty(ReturnUrl) && _interaction.IsValidReturnUrl(ReturnUrl))
                {
                    return Redirect(ReturnUrl);
                }

                return Redirect("~/");
            }
        }

        await _events.RaiseAsync(new UserLoginFailureEvent(Input.Username, "invalid credentials"));
        
        ErrorMessage = "Invalid username or password";
        _logger.LogWarning("Failed login attempt for username: {Username}", Input.Username);
        
        return Page();
    }

    public class InputModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberLogin { get; set; }
    }
}
