using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace Elevate_IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            new ApiScope("scope1"),
            new ApiScope("scope2"),
        };

    public static IEnumerable<Client> Clients =>
        new Client[]
        {   
            // m2m client credentials flow client
            new Client
            {
                ClientId = "m2m.client",
                ClientName = "Client Credentials Client",

                AllowedGrantTypes = GrantTypes.ClientCredentials,
                ClientSecrets = { new Secret("511536EF-F270-4058-80CA-1C89C192F69A".Sha256()) },

                AllowedScopes = { "scope1" }
            },

            // interactive client using code flow + pkce
            new Client
            {
                ClientId = "interactive",
                ClientSecrets = { new Secret("49C1A7E1-0C79-4A89-A3D6-A37998FB86B0".Sha256()) },

                AllowedGrantTypes = GrantTypes.Code,

                RedirectUris = { "https://localhost:44300/signin-oidc" },
                FrontChannelLogoutUri = "https://localhost:44300/signout-oidc",
                PostLogoutRedirectUris = { "https://localhost:44300/signout-callback-oidc" },

                AllowOfflineAccess = true,
                AllowedScopes = { "openid", "profile", "scope2" }
            },
            new Client {
                ClientId = "webapp-client",
                ClientSecrets = {new Secret("webapp-secret".Sha256())},
                AllowedGrantTypes = GrantTypes.Code,
                AllowedScopes = {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                },
                RedirectUris = { "http://localhost:5173/", "https://classy-griffin-6ad5ef.netlify.app" },
                PostLogoutRedirectUris = { "http://localhost:5173/", "https://classy-griffin-6ad5ef.netlify.app" },
                AllowedCorsOrigins = ["http://localhost:5173", "https://classy-griffin-6ad5ef.netlify.app"],
            },

            new Client {
                ClientId = "frontend-prod",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                AllowedScopes = {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                },
                RedirectUris = {
                    "https://classy-griffin-6ad5ef.netlify.app/",
                    "https://classy-griffin-6ad5ef.netlify.app",
                    "https://luminous-cat-92c597.netlify.app/",
                    "https://luminous-cat-92c597.netlify.app",
                    "http://localhost:5173/"
                },
                PostLogoutRedirectUris = {
                    "https://classy-griffin-6ad5ef.netlify.app/",
                    "https://classy-griffin-6ad5ef.netlify.app",
                    "https://luminous-cat-92c597.netlify.app/",
                    "https://luminous-cat-92c597.netlify.app",
                    "http://localhost:5173/"
                },
                AllowedCorsOrigins = {
                    "https://classy-griffin-6ad5ef.netlify.app/",
                    "https://classy-griffin-6ad5ef.netlify.app",
                    "https://luminous-cat-92c597.netlify.app",
                    "http://localhost:5173"
                },
                Enabled = true,
                AllowOfflineAccess = true,
            }
        };
}
