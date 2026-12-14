// Solution: exercise 2 - a policy that compares a claim with a number.
// Module: blazor/12-authentication (exercises)
using Microsoft.AspNetCore.Authorization;

namespace Solutions;

public sealed class AgeRequirement(int minimum) : AuthorizationHandler<AgeRequirement>, IAuthorizationRequirement
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, AgeRequirement requirement)
    {
        if (int.TryParse(context.User.FindFirst("age")?.Value, out var age) && age >= minimum)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
