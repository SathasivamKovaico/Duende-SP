# Identity Provider Configuration

## Client Configuration for Duende IdentityServer

Add this client to your IdentityServer configuration:

```csharp
using Duende.IdentityServer.Models;

public static class Config
{
    public static IEnumerable<Client> Clients =>
        new List<Client>
        {
            new Client
            {
                ClientId = "serviceprovider",
                ClientName = "Service Provider Application",
                ClientSecrets = { new Secret("secret".Sha256()) },
                
                AllowedGrantTypes = GrantTypes.Code,
                
                // Where to redirect after login
                RedirectUris = 
                { 
                    "https://localhost:5002/signin-oidc" 
                },
                
                // Where to redirect after logout
                PostLogoutRedirectUris = 
                { 
                    "https://localhost:5002/signout-callback-oidc" 
                },
                
                FrontChannelLogoutUri = "https://localhost:5002/signout-oidc",
                
                AllowedScopes = 
                { 
                    "openid", 
                    "profile", 
                    "email" 
                },
                
                RequirePkce = true,
                RequireConsent = false,
                AllowOfflineAccess = false
            }
        };

    public static IEnumerable<IdentityResource> IdentityResources =>
        new List<IdentityResource>
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email()
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new List<ApiScope>
        {
            new ApiScope("api1", "My API")
        };
}
```

## Test Users

Add test users to your IdentityServer:

```csharp
using Duende.IdentityServer.Test;
using System.Security.Claims;

public static class TestUsers
{
    public static List<TestUser> Users =>
        new List<TestUser>
        {
            new TestUser
            {
                SubjectId = "1",
                Username = "alice",
                Password = "alice",
                Claims = new List<Claim>
                {
                    new Claim("name", "Alice Smith"),
                    new Claim("given_name", "Alice"),
                    new Claim("family_name", "Smith"),
                    new Claim("email", "alice@example.com"),
                    new Claim("email_verified", "true"),
                    new Claim("website", "https://alice.example.com")
                }
            },
            new TestUser
            {
                SubjectId = "2",
                Username = "bob",
                Password = "bob",
                Claims = new List<Claim>
                {
                    new Claim("name", "Bob Johnson"),
                    new Claim("given_name", "Bob"),
                    new Claim("family_name", "Johnson"),
                    new Claim("email", "bob@example.com"),
                    new Claim("email_verified", "true"),
                    new Claim("website", "https://bob.example.com")
                }
            }
        };
}
```

## IdentityServer Program.cs Setup

```csharp
using Duende.IdentityServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddIdentityServer()
    .AddInMemoryClients(Config.Clients)
    .AddInMemoryIdentityResources(Config.IdentityResources)
    .AddInMemoryApiScopes(Config.ApiScopes)
    .AddTestUsers(TestUsers.Users);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseIdentityServer();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
```

## Quick Start for Testing

1. Create a new Duende IdentityServer project or use an existing one
2. Add the client configuration above
3. Add test users
4. Run IdentityServer on `https://localhost:5001`
5. Run the Service Provider on `https://localhost:5002`
6. Navigate to the Service Provider and click Login
7. Use credentials: `alice/alice` or `bob/bob`

## Notes

- Make sure both applications trust the development HTTPS certificate
- The client secret "secret" is for development only
- In production, use secure client secrets and proper certificate management
