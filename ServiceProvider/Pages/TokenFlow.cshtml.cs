using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ServiceProvider.Pages;

public class TokenFlowModel : PageModel
{
    private readonly ILogger<TokenFlowModel> _logger;
    private readonly IConfiguration _configuration;

    public TokenFlowModel(ILogger<TokenFlowModel> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public string? AuthorityUrl { get; set; }
    public string? ClientId { get; set; }
    public string? RedirectUri { get; set; }
    public string? Scopes { get; set; }
    public string? AccessToken { get; set; }
    public string? IdToken { get; set; }
    public string? RefreshToken { get; set; }
    public string? TokenType { get; set; }
    public string? ExpiresAt { get; set; }
    public string AuthenticationMethod { get; set; } = "client_secret_basic";

    public async Task OnGetAsync()
    {
        var oidcConfig = _configuration.GetSection("OpenIdConnect");
        
        AuthorityUrl = oidcConfig["Authority"] ?? "https://localhost:5001";
        ClientId = oidcConfig["ClientId"] ?? "serviceprovider";
        RedirectUri = oidcConfig["CallbackPath"] ?? "https://localhost:5002/signin-oidc";
        Scopes = oidcConfig["Scope"] ?? "openid profile email";
        
        // Custom implementation uses client_secret_basic
        AuthenticationMethod = "client_secret_basic";

        if (User.Identity?.IsAuthenticated == true)
        {
            AccessToken = await HttpContext.GetTokenAsync("access_token");
            IdToken = await HttpContext.GetTokenAsync("id_token");
            RefreshToken = await HttpContext.GetTokenAsync("refresh_token");
            TokenType = await HttpContext.GetTokenAsync("token_type");
            ExpiresAt = await HttpContext.GetTokenAsync("expires_at");
            
            _logger.LogInformation("Token Flow page accessed by {User}", User.Identity.Name);
        }
    }
}
