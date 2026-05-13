using System.Security.Claims;
using IdentityModel;
using Microsoft.AspNetCore.Identity;
using Duende.IdentityServer.Services;
using Elevate_IdentityServer.Models;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Extensions;

public class ProfileService : IProfileService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserClaimsPrincipalFactory<ApplicationUser> _claimsFactory;

    public ProfileService(UserManager<ApplicationUser> userManager,
                          IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory)
    {
        _userManager = userManager;
        _claimsFactory = claimsFactory;
    }

    public async Task GetProfileDataAsync(ProfileDataRequestContext context)
    {
        var userId = context.Subject.GetSubjectId();
        var user = await _userManager.FindByIdAsync(userId);

        var principal = await _claimsFactory.CreateAsync(user);
        var claims = principal.Claims.ToList();


        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(r => new Claim(JwtClaimTypes.Role, r)));


        // Always include 'role' claims, even if not requested explicitly
        var requestedClaims = claims.Where(c => context.RequestedClaimTypes.Contains(c.Type)).ToList();
        var roleClaims = claims.Where(c => c.Type == JwtClaimTypes.Role).ToList();
        foreach (var rc in roleClaims)
        {
            if (!requestedClaims.Any(c => c.Type == JwtClaimTypes.Role && c.Value == rc.Value))
                requestedClaims.Add(rc);
        }
        context.IssuedClaims = requestedClaims;
    }

    public async Task IsActiveAsync(IsActiveContext context)
    {
        var userId = context.Subject.GetSubjectId();
        context.IsActive = await _userManager.FindByIdAsync(userId) is not null;
    }

}