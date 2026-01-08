# Client Authentication Methods

## Current Configuration: `client_secret_basic` (Default)

Your Service Provider uses **`client_secret_basic`** authentication when calling the token endpoint.

## What This Means

### client_secret_basic (Current - Default)
The client credentials are sent in the **Authorization header** using HTTP Basic authentication:

```http
POST /connect/token HTTP/1.1
Host: localhost:5001
Authorization: Basic c2VydmljZXByb3ZpZGVyOnNlY3JldA==
Content-Type: application/x-www-form-urlencoded

grant_type=authorization_code
&code=...
&redirect_uri=https://localhost:5002/signin-oidc
&code_verifier=...
```

**Base64 Encoding:**
- `serviceprovider:secret` → Base64 → `c2VydmljZXByb3ZpZGVyOnNlY3JldA==`
- Format: `client_id:client_secret`

**Advantages:**
- ✅ More secure (credentials not in request body)
- ✅ Standard HTTP Basic authentication
- ✅ Recommended by OAuth 2.0 specification
- ✅ Default in most OIDC libraries

---

### client_secret_post (Alternative)
The client credentials are sent in the **POST body**:

```http
POST /connect/token HTTP/1.1
Host: localhost:5001
Content-Type: application/x-www-form-urlencoded

grant_type=authorization_code
&code=...
&redirect_uri=https://localhost:5002/signin-oidc
&code_verifier=...
&client_id=serviceprovider
&client_secret=secret
```

**Advantages:**
- ✅ Simpler (no encoding required)
- ✅ All parameters in one place
- ✅ Works with proxies that strip headers

**Disadvantages:**
- ⚠️ Credentials visible in request body
- ⚠️ May be logged by middleware

---

## How to Change Authentication Method

### Option 1: Use client_secret_post

Edit `ServiceProvider/Program.cs`:

```csharp
.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
    // ... existing config ...
    
    // Change to client_secret_post
    options.TokenEndpointAuthenticationMethod = "client_secret_post";
    
    // ... rest of config ...
});
```

### Option 2: Keep client_secret_basic (Recommended)

No changes needed - this is the default and recommended method.

---

## Identity Provider Support

Your Duende IdentityServer supports **both** methods automatically:

```csharp
// In IdentityProvider/Config.cs
new Client
{
    ClientId = "serviceprovider",
    ClientSecrets = { new Secret("secret".Sha256()) },
    
    // Both methods are supported by default
    AllowedGrantTypes = GrantTypes.Code,
}
```

---

## Testing the Token Exchange

### View in Logs

When you log in, check the Service Provider terminal for:

```
=== Step 2: Authorization Code Received from IDP ===
Now exchanging code for tokens at token endpoint...
Authentication Method: client_secret_basic (Authorization header)
```

### See it in Action

1. Start both servers with `start-all.bat`
2. Navigate to `https://localhost:5002/TokenFlow`
3. Click Login
4. Check terminal logs for authentication method
5. After login, view the Token Flow page to see the complete exchange

---

## Security Comparison

| Aspect | client_secret_basic | client_secret_post |
|--------|---------------------|-------------------|
| **Location** | Authorization header | POST body |
| **Encoding** | Base64 | Plain text |
| **Visibility** | Header only | Body (more visible) |
| **Standard** | HTTP Basic Auth | Custom |
| **Logging Risk** | Lower | Higher |
| **Proxy Issues** | Possible | Rare |
| **Recommendation** | ✅ Recommended | ⚠️ Use if needed |

---

## OAuth 2.0 RFC Guidance

From [RFC 6749 Section 2.3.1](https://tools.ietf.org/html/rfc6749#section-2.3.1):

> Clients in possession of a client password MAY use the HTTP Basic authentication scheme.
> 
> Alternatively, the authorization server MAY support including the client credentials in the request-body using the following parameters: `client_id` and `client_secret`.

**Preference:** RFC recommends HTTP Basic (client_secret_basic) when possible.

---

## Your Current Setup

✅ **Current Method:** `client_secret_basic`  
✅ **Transport Security:** HTTPS  
✅ **PKCE Enabled:** Yes (additional security layer)  
✅ **Client Secret:** Hashed in IDP (SHA256)

This is a **secure, standards-compliant configuration**. No changes needed unless you have specific requirements.

---

## Quick Reference

**View current authentication method:**
- Check `ServiceProvider/Program.cs` line ~47
- Look for `TokenEndpointAuthenticationMethod` setting
- If not set → defaults to `client_secret_basic`

**Change to client_secret_post:**
```csharp
options.TokenEndpointAuthenticationMethod = "client_secret_post";
```

**Revert to client_secret_basic:**
```csharp
// Remove the line or set explicitly:
options.TokenEndpointAuthenticationMethod = "client_secret_basic";
```
