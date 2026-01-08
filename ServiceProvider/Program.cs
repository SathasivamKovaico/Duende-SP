using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();

// Configure Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.Cookie.Name = "ServiceProvider.Cookie";
    options.Cookie.SameSite = SameSiteMode.Lax;
})
.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
    var oidcConfig = builder.Configuration.GetSection("OpenIdConnect");
    
    options.Authority = oidcConfig["Authority"] ?? "https://localhost:5001";
    options.ClientId = oidcConfig["ClientId"] ?? "serviceprovider";
    options.ClientSecret = oidcConfig["ClientSecret"] ?? "secret";
    options.ResponseType = oidcConfig["ResponseType"] ?? "code";
    
    options.SaveTokens = true;
    options.GetClaimsFromUserInfoEndpoint = true;
    options.MapInboundClaims = false;
    options.DisableTelemetry = true;
    
    // Configure scopes
    options.Scope.Clear();
    var scopes = oidcConfig["Scope"]?.Split(' ') ?? new[] { "openid", "profile", "email" };
    foreach (var scope in scopes)
    {
        options.Scope.Add(scope);
    }
    
    options.CallbackPath = oidcConfig["CallbackPath"] ?? "/signin-oidc";
    options.SignedOutCallbackPath = oidcConfig["SignedOutCallbackPath"] ?? "/signout-callback-oidc";
    
    options.RequireHttpsMetadata = builder.Environment.IsDevelopment() ? false : true;
    
    // Note: We'll implement client_secret_basic in OnAuthorizationCodeReceived event
    // because OpenIdConnectOptions doesn't have TokenEndpointAuthenticationMethod property
    
    options.Events = new OpenIdConnectEvents
    {
        OnRedirectToIdentityProvider = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("=== Step 1: Redirecting to IDP for authentication ===");
            logger.LogInformation("Authorization URL: {AuthorizationEndpoint}", context.ProtocolMessage.IssuerAddress);
            logger.LogInformation("Client ID: {ClientId}", context.ProtocolMessage.ClientId);
            logger.LogInformation("Response Type: {ResponseType}", context.ProtocolMessage.ResponseType);
            logger.LogInformation("Scope: {Scope}", context.ProtocolMessage.Scope);
            return Task.CompletedTask;
        },
        
        OnAuthorizationCodeReceived = async context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            
            logger.LogInformation("=== Step 2: Authorization Code Received from IDP ===");
            logger.LogInformation("Code: {Code}", context.ProtocolMessage.Code?.Substring(0, 20) + "...");
            logger.LogInformation("Now exchanging code for tokens at token endpoint...");
            logger.LogInformation("=== Token Endpoint Authentication Method: client_secret_basic ===");
            logger.LogInformation("✓ Credentials will be sent in Authorization header (HTTP Basic Auth)");
            
            // Create Basic Authentication header
            var clientId = context.Options.ClientId;
            var clientSecret = context.Options.ClientSecret;
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
            logger.LogInformation("  Authorization: Basic {Credentials}", credentials.Substring(0, 20) + "...");
            
            // Get token endpoint from configuration (discovered from .well-known/openid-configuration)
            var configuration = context.Options.Configuration;
            if (configuration == null && context.Options.ConfigurationManager != null)
            {
                configuration = await context.Options.ConfigurationManager.GetConfigurationAsync(context.HttpContext.RequestAborted);
            }
            
            var tokenEndpoint = configuration?.TokenEndpoint 
                ?? throw new Exception("Token endpoint not found in OIDC configuration");
            
            logger.LogInformation("Token endpoint from discovery: {TokenEndpoint}", tokenEndpoint);
            
            var httpClient = context.HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient();
            
            var tokenRequest = new Dictionary<string, string>
            {
                { "grant_type", "authorization_code" },
                { "code", context.ProtocolMessage.Code! },
                { "redirect_uri", context.Properties.Items[OpenIdConnectDefaults.RedirectUriForCodePropertiesKey]! },
                { "code_verifier", "" }
            };
            
            var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
            {
                Content = new FormUrlEncodedContent(tokenRequest)
            };
            
            // Add Basic Authentication header (client_secret_basic)
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
            
            logger.LogInformation("Sending token request to: {TokenEndpoint}", tokenEndpoint);
            
            // Exchange code for tokens
            var response = await httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            
            if (!response.IsSuccessStatusCode)
            {
                logger.LogError("Token exchange failed: {StatusCode} - {Content}", response.StatusCode, content);
                throw new Exception($"Token exchange failed: {response.StatusCode}");
            }
            
            logger.LogInformation("✓ Token exchange successful");
            
            // Parse token response
            var tokenResponse = JsonSerializer.Deserialize<JsonElement>(content);
            
            var accessToken = tokenResponse.GetProperty("access_token").GetString();
            var idToken = tokenResponse.GetProperty("id_token").GetString();
            var tokenType = tokenResponse.GetProperty("token_type").GetString();
            var expiresIn = tokenResponse.GetProperty("expires_in").GetInt32();
            
            // Store tokens in authentication properties
            context.Properties.StoreTokens(new[]
            {
                new AuthenticationToken { Name = "access_token", Value = accessToken! },
                new AuthenticationToken { Name = "id_token", Value = idToken! },
                new AuthenticationToken { Name = "token_type", Value = tokenType! },
                new AuthenticationToken { Name = "expires_at", Value = DateTimeOffset.UtcNow.AddSeconds(expiresIn).ToString("o") }
            });
            
            // Set the token response for the middleware
            context.HandleCodeRedemption(accessToken, idToken);
        },
        
        OnTokenValidated = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("=== Step 3: Token Exchange Successful ===");
            logger.LogInformation("Access Token received: {HasAccessToken}", context.TokenEndpointResponse?.AccessToken != null);
            logger.LogInformation("ID Token received: {HasIdToken}", context.TokenEndpointResponse?.IdToken != null);
            logger.LogInformation("Token Type: {TokenType}", context.TokenEndpointResponse?.TokenType);
            logger.LogInformation("Expires In: {ExpiresIn} seconds", context.TokenEndpointResponse?.ExpiresIn);
            logger.LogInformation("User authenticated as: {Name}", context.Principal?.Identity?.Name);
            return Task.CompletedTask;
        },
        
        OnUserInformationReceived = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("=== Step 4: User Information Retrieved ===");
            logger.LogInformation("Claims count: {ClaimsCount}", context.User.RootElement.EnumerateObject().Count());
            return Task.CompletedTask;
        },
        
        OnAuthenticationFailed = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError("=== Authentication Failed ===");
            logger.LogError("Error: {Error}", context.Exception?.Message);
            context.Response.Redirect("/Error");
            context.HandleResponse();
            return Task.CompletedTask;
        },
        
        OnRemoteFailure = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError("=== Remote Failure ===");
            logger.LogError("Error: {Error}", context.Failure?.Message);
            context.Response.Redirect("/Error");
            context.HandleResponse();
            return Task.CompletedTask;
        }
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
