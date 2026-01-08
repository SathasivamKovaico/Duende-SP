using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ServiceProvider.Pages;

[Authorize]
public class SecureModel : PageModel
{
    private readonly ILogger<SecureModel> _logger;

    public SecureModel(ILogger<SecureModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        _logger.LogInformation("Secure page accessed by {User}", User.Identity?.Name);
    }
}
