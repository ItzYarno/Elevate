using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using IdentityModel;

namespace Elevate_IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResource(
                name: "roles",
                displayName: "roles",
                userClaims: new[] { JwtClaimTypes.Role }
            )
        };

    public static IEnumerable<ApiScope> ApiScopes =>
    new ApiScope[]
    {
        new ApiScope(
            name: "elevate.api.read",
            userClaims: new[] { JwtClaimTypes.Role }
        ),
        new ApiScope(
            name: "elevate.api.write",
            userClaims: new[] { JwtClaimTypes.Role }
        )
    };

    public static IEnumerable<Client> Clients =>
        new Client[]
        {
            new Client
            {
                ClientId = "m2m.client",
                AllowedGrantTypes = GrantTypes.ClientCredentials,
                ClientSecrets =
                {
                    new Secret("511536EF-F270-4058-80CA-1C89C192F69A".Sha256())
                },
                AllowedScopes =
                {
                    "elevate.api.read",
                    "elevate.api.write"
                }
            },
            new Client
            {
                ClientId = "interactive",
                ClientSecrets =
                {
                    new Secret("49C1A7E1-0C79-4A89-A3D6-A37998FB86B0".Sha256())
                },
                AllowedGrantTypes = GrantTypes.Code,
                RedirectUris =
                {
                    "https://localhost:44300/signin-oidc"
                },
                PostLogoutRedirectUris =
                {
                    "https://localhost:44300/signout-callback-oidc"
                },
                FrontChannelLogoutUri = "https://localhost:44300/signout-oidc",
                AllowOfflineAccess = true,
                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.OfflineAccess,
                    "roles",
                    "elevate.api.read"
                }
            },
            new Client
            {
                ClientId = "webapp-client",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                RedirectUris =
                {
                    "http://localhost:5173",
                    "https://classy-griffin-6ad5ef.netlify.app",
                    "https://luminous-cat-92c597.netlify.app"
                },
                PostLogoutRedirectUris =
                {
                    "http://localhost:5173",
                    "https://classy-griffin-6ad5ef.netlify.app",
                    "https://luminous-cat-92c597.netlify.app"
                },
                AllowedCorsOrigins =
                {
                    "http://localhost:5173",
                    "https://classy-griffin-6ad5ef.netlify.app",
                    "https://luminous-cat-92c597.netlify.app"
                },
                AllowOfflineAccess = true,
                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.OfflineAccess,
                    "roles",
                    "elevate.api.read"
                }
            }
        };
}
