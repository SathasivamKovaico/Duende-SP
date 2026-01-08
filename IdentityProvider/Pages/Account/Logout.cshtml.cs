using Duende.IdentityServer.Events;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityProvider.Pages.Account;

public class LogoutModel : PageModel
{
    private readonly IIdentityServerInteractionService _interaction;
    private readonly IEventService _events;
    private readonly ILogger<LogoutModel> _logger;

    [BindProperty(SupportsGet = true)]
    public string? LogoutId { get; set; }

    public LogoutModel(
        IIdentityServerInteractionService interaction,
        IEventService events,
        ILogger<LogoutModel> logger)
    {
        _interaction = interaction;
        _events = events;
        _logger = logger;
    }

    public async Task<IActionResult> OnGet()
    {
        return await OnPost();
    }

    public async Task<IActionResult> OnPost()
    {
        if (User?.Identity?.IsAuthenticated == true)
        {
            // Get the logout context
            var context = await _interaction.GetLogoutContextAsync(LogoutId);

            // Delete local authentication cookie
            await HttpContext.SignOutAsync();

            // Raise the logout event
            await _events.RaiseAsync(new UserLogoutSuccessEvent(User.GetSubjectId(), User.GetDisplayName()));

            _logger.LogInformation("User logged out");

            // Check if we need to redirect to a post-logout redirect URI
            if (!string.IsNullOrEmpty(context?.PostLogoutRedirectUri))
            {
                return Redirect(context.PostLogoutRedirectUri);
            }
        }

        return Redirect("~/");
    }
}

public static class IdentityServerUserExtensions
{
    public static string GetSubjectId(this System.Security.Claims.ClaimsPrincipal principal)
    {
        return principal?.FindFirst("sub")?.Value ?? string.Empty;
    }

    public static string GetDisplayName(this System.Security.Claims.ClaimsPrincipal principal)
    {
        var name = principal?.Identity?.Name;
        if (!string.IsNullOrEmpty(name)) return name;

        return principal?.FindFirst("name")?.Value ?? string.Empty;
    }
}
