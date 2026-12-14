// Solution: a password rule of your own.
// Module: blazor/recipes/identity-auth (exercise 3)
using Examples;
using Microsoft.AspNetCore.Identity;

namespace Solutions;

public sealed class S03_PasswordValidator : IPasswordValidator<AppUser>
{
    public Task<IdentityResult> ValidateAsync(UserManager<AppUser> manager, AppUser user, string? password)
    {
        var name = user.Email?.Split('@')[0];
        return Task.FromResult(
            !string.IsNullOrEmpty(name) && password?.Contains(name, StringComparison.OrdinalIgnoreCase) == true
                ? IdentityResult.Failed(new IdentityError
                {
                    Code = "PasswordContainsEmail",
                    Description = "The password must not contain your email name.",
                })
                : IdentityResult.Success);
    }
}
