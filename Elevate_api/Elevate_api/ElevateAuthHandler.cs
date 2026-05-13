using Microsoft.AspNetCore.Authorization;

public class ElevateAuthHandler : AuthorizationHandler<ClaimOrRoleRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ElevateAuthHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ClaimOrRoleRequirement requirement)
    {
        var claims = context.User.Claims.ToList();

        // Check: heeft user de juiste SCOPE claim?
        var hasClaim = claims.Exists(c => 
            c.Type == "scope" && c.Value == requirement.Claim);
        
        // Check: heeft user de juiste ROLE?
        var hasRole = claims.Exists(c =>
            c.Type == "role" && c.Value == requirement.Role);

        // Als hij OFWEL de scope OFWEL de role heeft → succeed
        if (hasClaim || hasRole)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }

        return Task.CompletedTask;
    }
}