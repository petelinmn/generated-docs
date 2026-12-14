// Solution: changing a role must also end the old sessions.
// Module: blazor/recipes/identity-auth (exercise 2)
using Examples;
using Microsoft.AspNetCore.Identity;

namespace Solutions;

public sealed class S02_RoleService(UserManager<AppUser> users)
{
    public async Task<bool> RevokeAsync(string email, string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null || !(await users.RemoveFromRoleAsync(user, role)).Succeeded)
        {
            return false;
        }

        // Roles live in the cookie; a new stamp makes the old cookie invalid at the next check.
        return (await users.UpdateSecurityStampAsync(user)).Succeeded;
    }
}
