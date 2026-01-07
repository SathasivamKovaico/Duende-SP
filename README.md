# Complete OpenID Connect Demo: Identity Provider + Service Provider

A complete, working demonstration of OpenID Connect authentication flow using Duende IdentityServer (IDP) and an ASP.NET Core Razor Pages Service Provider (SP).

## 🎯 What's Included

This project includes **both** the Identity Provider and Service Provider:

### Identity Provider (Port 5001)
- ✅ Duende IdentityServer v7
- ✅ 2 test users (alice/alice, bob/bob)
- ✅ Pre-configured client for Service Provider
- ✅ In-memory configuration (no database)
- ✅ OpenID Connect discovery endpoint
- ✅ Clean admin UI

### Service Provider (Port 5002)
- ✅ ASP.NET Core Razor Pages
- ✅ OpenID Connect authentication
- ✅ Cookie-based session management
- ✅ Protected pages with `[Authorize]`
- ✅ Claims visualization
- ✅ Token display
- ✅ Well-known config viewer
- ✅ Modern, responsive UI

## 📁 Project Structure

```
Duede-SP/
├── IdentityProvider/              # Duende IdentityServer
│   ├── Config.cs                  # Clients, resources, scopes
│   ├── TestUsers.cs               # Hardcoded users
│   ├── Program.cs                 # IDP configuration
│   └── Pages/                     # IDP UI
│
├── ServiceProvider/               # ASP.NET Core Razor Pages SP
│   ├── Pages/                     # All SP pages
│   ├── Program.cs                 # SP configuration
│   └── appsettings.json          # OIDC settings
│
├── start-all.bat                  # Start both IDP & SP (Windows)
├── start-idp.bat                  # Start IDP only (Windows)
├── start.bat                      # Start SP only (Windows)
└── README.md                      # This file
```

## 🔧 Configuration Details

All settings in [appsettings.json](ServiceProvider/appsettings.json):d with:
- **URL:** `https://localhost:5001`
- **Client ID:** `serviceprovider`
- **Client Secret:** `secret`
- **Grant Type:** Authorization Code with PKCE
- **Scopes:** `openid`, `profile`, `email`, `api1`

See [Config.cs](IdentityProvider/Config.cs) for full configuration.

### Service Provider Configuration

The application is configured to connect to Duende IdentityServer running on `https://localhost:5001`.

### appsettings.json

```json
{
  "OpenIdConnect": {
    "Authority": "https://localhost:5001",
    "ClientId": "serviceprovider",
    "ClientSecret": "secret",
    "ResponseType": "code",
    "Scope": "openid profile email",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
  }
}
```

## 🚀 Quick Start (Easiest Way)

### Windows - Start Everything at Once

```bash
start-all.bat
```

This will open two terminal windows:
1. Identity Provider on `https://localhost:5001`
2. Service Provider on `https://localhost:5002`

### Manual Start (Any OS)

**Terminal 1 - Start Identity Provider:**
```bash
cd IdentityProvider
dotnet restore
dotnet run
```

**Terminal 2 - Start Service Provider:**
```bash
cd ServiceProvider
dotnet restore
dotnet run
```

### Test the Complete Flow

1. Navigate to `https://localhost:5002`
2. Click **Login** in the navigation bar
3. You'll be redirected to the Identity Provider
4. After successful authentication, you'll be redirected back
5. Access the **Secure Page** to see protected content
6. View **Claims** to see all user claims
7. Check **Configuration** to view the OIDC discovery document

## 👥 Test Users

Both test users are configured in the Identity Provider:

| Username | Password | Name | Email |
|----------|----------|------|-------|
| alice | alice | Alice Smith | alice@example.com |
| bob | bob | Bob Johnson | bob@example.com |
Open browser to `https://localhost:5002` (Service Provider)
2. Click **Login** in the navigation bar
3. You'll be redirected to `https://localhost:5001` (Identity Provider)
4. Enter credentials:
   - **Username:** `alice` **Password:** `alice`
   - OR **Username:** `bob` **Password:** `bob`
5. After authentication, you'll be redirected back to Service Provider
6. Click **Secure** to access protected content
7. Click **Claims** to see all user claims and tokens
8. Click **Configuration** to view OIDC discovery document
9. Click **Logout** to sign out from both systems
- Protected with `[Authorize]` attribute
- Displays user information
- Automatically redirects to login if not authenticated

### Claims Page (`/Claims`)
- Shows all user claims received from the IDP
- Displays Access Token and ID Token
- Requires authentication

### Well-Known Configuration (`/WellKnown`)
- Displays configured OIDC settings
- Fetches and shows the discovery document
- Useful for debugging connectivity with the IDP

## 🔄 Authentication Flow Explained

```
┌─────────────┐                    ┌──────────────────┐
│   Browser   │                    │  Service Provider│
│             │                    │  (localhost:5002)│
└──────┬──────┘                    └────────┬─────────┘
       │                                    │
       │  1. Click Login                    │
       ├───────────────────────────────────>│
       │                                    │
       │  2. Redirect to IDP                │
       │<───────────────────────────────────┤
       │                                    │
┌──────▼──────┐                             │
│   Identity  │                             │
│   Provider  │                             │
│(localhost:  │                             │
│    5001)    │                             │
└──────┬──────┘                             │
       │                                    │
       │  3. Enter credentials              │
       │     (alice/alice)                  │
       │                                    │
       │  4. Redirect with auth code        │
       ├───────────────────────────────────>│
       │                                    │
       │                     5. Exchange    │
       │                     code for tokens│
       │<───────────────────────────────────┤
       │                                    │
       │  6. Return tokens                  │
       ├───────────────────────────────────>│
       │                                    │
       │  7. Set cookie & redirect to home  │
       │<───────────────────────────────────┤
       │                                    │
       │  8. Access protected resources     │
       │                                    │
```

## Key Features

### Clean Authentication Setup

```csharp
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie()
.AddOpenIdConnect(options =>
{
    options.Authority = "https://localhost:5001";
    options.ClientId = "serviceprovider";
    options.ClientSecret = "secret";
    options.ResponseType = "code";
    options.SaveTokens = true;
    options.MapInboundClaims = false;
    // ... more configuration
});
```

### Protected Routes

```csharp
[Authorize]
public class SecureModel : PageModel
{
    // Only authenticated users can access
}
```

### Token Access

```csharp
var accessToken = await HttpContext.GetTokenAsync("access_token");
var idToken = await HttpContext.GetTokenAsync("id_token");
```

## Troubleshooting

### Connection Issues

If you see errors connecting to the IDP:
1. Ensure Duende IdentityServer is running on `https://localhost:5001`
2. Check the client configuration in the IDP
3. Verify the client secret matches
4. Check the redirect URIs are correctly configured

### Certificate Issues

For development, you may need to trust the development certificate:

```bash
dotnet dev-certs https --trust
```

## Technologies Used

- **ASP.NET Core 8.0** - Web framework
- **Razor Pages** - UI framework
- **Microsoft.AspNetCore.Authentication.OpenIdConnect** - OIDC authentication
- **Cookie Authentication** - Session management

## License

This is a demonstration project for learning purposes.
