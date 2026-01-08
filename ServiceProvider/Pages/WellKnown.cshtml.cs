using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace ServiceProvider.Pages;

public class WellKnownModel : PageModel
{
    private readonly ILogger<WellKnownModel> _logger;
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;

    public WellKnownModel(
        ILogger<WellKnownModel> logger,
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
    }

    public string? Authority { get; set; }
    public string? ClientId { get; set; }
    public string? ResponseType { get; set; }
    public string? Scopes { get; set; }
    public string? DiscoveryDocument { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        var oidcConfig = _configuration.GetSection("OpenIdConnect");
        
        Authority = oidcConfig["Authority"] ?? "https://localhost:5001";
        ClientId = oidcConfig["ClientId"] ?? "serviceprovider";
        ResponseType = oidcConfig["ResponseType"] ?? "code";
        Scopes = oidcConfig["Scope"] ?? "openid profile email";

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            var discoveryUrl = $"{Authority}/.well-known/openid-configuration";
            
            var response = await httpClient.GetAsync(discoveryUrl);
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(json);
                DiscoveryDocument = JsonSerializer.Serialize(jsonDoc, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
            }
            else
            {
                ErrorMessage = $"Failed to retrieve discovery document. Status: {response.StatusCode}";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error: {ex.Message}";
            _logger.LogError(ex, "Error retrieving discovery document");
        }
    }
}
