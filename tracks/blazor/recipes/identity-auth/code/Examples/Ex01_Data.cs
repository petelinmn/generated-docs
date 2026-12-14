// Example: the user type and the database context of Identity.
// Module: blazor/recipes/identity-auth (basics)
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public sealed class AppUser : IdentityUser;

public sealed class AppDb(DbContextOptions<AppDb> options) : IdentityDbContext<AppUser>(options);
