// Example: resource-based authorization - the decision depends on the object itself.
// Module: blazor/12-authentication (expert)
using Microsoft.AspNetCore.Authorization;

namespace Examples;

public sealed record Document(string Title, string Owner);

public sealed class OwnerRequirement : IAuthorizationRequirement;

public sealed class OwnerHandler : AuthorizationHandler<OwnerRequirement, Document>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OwnerRequirement requirement, Document resource)
    {
        if (context.User.Identity?.Name == resource.Owner)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
