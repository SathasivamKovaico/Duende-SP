using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ServiceProvider.Pages;

[Authorize]
public class ClaimsModel : PageModel
{
    private readonly ILogger<ClaimsModel> _logger;

    public ClaimsModel(ILogger<ClaimsModel> logger)
    {
        _logger = logger;
    }

    public string? AccessToken { get; set; }
    public string? IdToken { get; set; }

    public async Task OnGetAsync()
    {
        AccessToken = await HttpContext.GetTokenAsync("access_token");
        IdToken = await HttpContext.GetTokenAsync("id_token");
        
        _logger.LogInformation("Claims page accessed by {User}", User.Identity?.Name);
    }
}
