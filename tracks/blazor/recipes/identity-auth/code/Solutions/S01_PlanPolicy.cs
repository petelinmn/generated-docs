// Solution: a policy built from a requirement and a claim.
// Module: blazor/recipes/identity-auth (exercise 1)
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Solutions;

public sealed record PlanRequirement(int MinimumLevel) : IAuthorizationRequirement;

public sealed class PlanHandler : AuthorizationHandler<PlanRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PlanRequirement requirement)
    {
        // Not calling Succeed means "not satisfied"; another handler may still succeed.
        if (int.TryParse(context.User.FindFirst("plan")?.Value, out var level) && level >= requirement.MinimumLevel)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public static class S01_PlanPolicy
{
    public const string Name = "PaidPlan";

    public static IServiceCollection AddPlanPolicy(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationHandler, PlanHandler>();
        services.AddAuthorizationBuilder()
            .AddPolicy(Name, policy => policy.RequireAuthenticatedUser().AddRequirements(new PlanRequirement(2)));
        return services;
    }
}
