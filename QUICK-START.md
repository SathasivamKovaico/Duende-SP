# Quick Reference Guide

## Running the Application

### Windows
```bash
start.bat
```

### Linux/Mac
```bash
chmod +x start.sh
./start.sh
```

### Manual Start
```bash
cd ServiceProvider
dotnet restore
dotnet run
```

## Application URLs

- **Service Provider (SP)**: https://localhost:5002
- **Identity Provider (IDP)**: https://localhost:5001 (must be running separately)

## Test Credentials

Use these credentials when logging in (configured in your IDP):
- Username: `alice` / Password: `alice`
- Username: `bob` / Password: `bob`

## Available Pages

| Page | URL | Authentication Required |
|------|-----|------------------------|
| Home | `/` | No |
| Secure | `/Secure` | Yes |
| Claims | `/Claims` | Yes |
| Well-Known Config | `/WellKnown` | No |
| Login | `/Login` | No |
| Logout | `/Logout` | Yes |

## Authentication Flow Test

1. **Start IDP**: Make sure Duende IdentityServer is running on `https://localhost:5001`
2. **Start SP**: Run `start.bat` or `dotnet run` in ServiceProvider folder
3. **Navigate**: Open browser to `https://localhost:5002`
4. **Login**: Click "Login" button in navigation
5. **Authenticate**: Enter credentials at IDP (alice/alice)
6. **Redirect**: You'll be redirected back to the SP
7. **View Claims**: Navigate to `/Claims` to see received claims
8. **Access Secure**: Navigate to `/Secure` to access protected content

## Configuration Files

### appsettings.json
Location: `ServiceProvider/appsettings.json`

Key settings:
- `Authority`: IDP URL
- `ClientId`: Client identifier
- `ClientSecret`: Client secret (must match IDP)
- `Scope`: Requested scopes

### Program.cs
Location: `ServiceProvider/Program.cs`

Contains:
- Authentication configuration
- Cookie setup
- OpenID Connect setup
- Middleware pipeline

## Common Issues & Solutions

### Issue: "Unable to connect to IDP"
**Solution**: Ensure IDP is running on https://localhost:5001

### Issue: "Invalid client credentials"
**Solution**: Check ClientId and ClientSecret match IDP configuration

### Issue: "Redirect URI mismatch"
**Solution**: Verify redirect URIs in IDP config:
- `https://localhost:5002/signin-oidc`
- `https://localhost:5002/signout-callback-oidc`

### Issue: "HTTPS certificate errors"
**Solution**: Trust development certificates:
```bash
dotnet dev-certs https --trust
```

## Key Code Snippets

### Authentication Middleware
```csharp
app.UseAuthentication();
app.UseAuthorization();
```

### Protect a Page
```csharp
[Authorize]
public class SecureModel : PageModel
{
}
```

### Get User Claims
```csharp
var claims = User.Claims;
var name = User.Identity?.Name;
```

### Get Tokens
```csharp
var accessToken = await HttpContext.GetTokenAsync("access_token");
var idToken = await HttpContext.GetTokenAsync("id_token");
```

## Project Structure

```
ServiceProvider/
├── Pages/
│   ├── Index.cshtml              # Home page
│   ├── Secure.cshtml             # Protected page
│   ├── Claims.cshtml             # Claims viewer
│   ├── WellKnown.cshtml          # OIDC config viewer
│   ├── Login.cshtml.cs           # Login handler
│   ├── Logout.cshtml.cs          # Logout handler
│   ├── Error.cshtml              # Error page
│   ├── Shared/
│   │   └── _Layout.cshtml        # Layout template
│   ├── _ViewImports.cshtml       # View imports
│   └── _ViewStart.cshtml         # View start
├── wwwroot/
│   └── css/
│       └── site.css              # Stylesheet
├── Properties/
│   └── launchSettings.json       # Launch configuration
├── Program.cs                     # Application entry point
├── appsettings.json              # Configuration
└── ServiceProvider.csproj        # Project file
```

## Debugging Tips

1. **Check Logs**: Application logs show authentication flow
2. **Browser DevTools**: Network tab shows redirects and token exchange
3. **Claims Page**: Shows exactly what claims were received
4. **Well-Known Page**: Verifies IDP connectivity and configuration

## Next Steps

- [ ] Add custom claims to IDP
- [ ] Implement API resource access
- [ ] Add more scopes (e.g., address, phone)
- [ ] Customize UI further
- [ ] Add user profile page
- [ ] Implement refresh token flow

## Resources

- [Duende IdentityServer Documentation](https://docs.duendesoftware.com/)
- [OpenID Connect Specification](https://openid.net/connect/)
- [ASP.NET Core Authentication](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/)
