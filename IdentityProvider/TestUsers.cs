using System.Security.Claims;
using Duende.IdentityServer.Test;
using IdentityModel;

namespace IdentityProvider;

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
                    new Claim(JwtClaimTypes.Name, "Alice Smith"),
                    new Claim(JwtClaimTypes.GivenName, "Alice"),
                    new Claim(JwtClaimTypes.FamilyName, "Smith"),
                    new Claim(JwtClaimTypes.Email, "alice@example.com"),
                    new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                    new Claim(JwtClaimTypes.WebSite, "https://alice.example.com"),
                    new Claim(JwtClaimTypes.Address, @"{ ""street_address"": ""123 Main St"", ""locality"": ""New York"", ""postal_code"": ""10001"", ""country"": ""USA"" }", 
                        Duende.IdentityServer.IdentityServerConstants.ClaimValueTypes.Json)
                }
            },
            new TestUser
            {
                SubjectId = "2",
                Username = "bob",
                Password = "bob",
                Claims = new List<Claim>
                {
                    new Claim(JwtClaimTypes.Name, "Bob Johnson"),
                    new Claim(JwtClaimTypes.GivenName, "Bob"),
                    new Claim(JwtClaimTypes.FamilyName, "Johnson"),
                    new Claim(JwtClaimTypes.Email, "bob@example.com"),
                    new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                    new Claim(JwtClaimTypes.WebSite, "https://bob.example.com"),
                    new Claim(JwtClaimTypes.Address, @"{ ""street_address"": ""456 Oak Ave"", ""locality"": ""Los Angeles"", ""postal_code"": ""90001"", ""country"": ""USA"" }", 
                        Duende.IdentityServer.IdentityServerConstants.ClaimValueTypes.Json)
                }
            }
        };
}
