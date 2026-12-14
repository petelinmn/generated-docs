// Example: sign-out is a POST endpoint protected by an antiforgery token.
// Module: blazor/recipes/identity-auth (basics)
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Examples;

public static class Ex07_AccountEndpoints
{
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app) =>
        // Binding a form field makes the framework validate the antiforgery token.
        app.MapPost("/logout", async (SignInManager<AppUser> signIn, [FromForm] string returnUrl) =>
        {
            await signIn.SignOutAsync();
            return TypedResults.LocalRedirect(Ex04_ReturnUrl.Safe(returnUrl));
        }).RequireAuthorization();
}
