using Duende.IdentityServer.Models;

namespace IdentityProvider;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new List<IdentityResource>
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email(),
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new List<ApiScope>
        {
            new ApiScope("api1", "My API"),
        };

    public static IEnumerable<Client> Clients =>
        new List<Client>
        {
            // Service Provider Client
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
                    "email",
                    "api1"
                },
                
                RequirePkce = true,
                RequireConsent = false,
                AllowOfflineAccess = false,
                AllowPlainTextPkce = false
            }
        };
}
