// Example: Identity services, cookie paths, password rules and role seeding.
// Module: blazor/recipes/identity-auth (basics, advanced)
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Ex02_IdentitySetup
{
    public const string AdminRole = "Admin";

    public static IServiceCollection AddAppIdentity(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDb>(options => options.UseSqlite(connectionString));

        services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
        services.AddAuthorization();
        services.AddCascadingAuthenticationState();
        services.AddScoped<AuthenticationStateProvider, Ex08_RevalidatingProvider>();

        services.AddIdentityCore<AppUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 10;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDb>()
            .AddSignInManager();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/login";
            options.AccessDeniedPath = "/denied";
        });

        return services;
    }

    // Creates the database, the role and, when a password is configured, the first administrator.
    public static async Task SeedAsync(IServiceProvider root, string? adminPassword)
    {
        await using var scope = root.CreateAsyncScope();
        var services = scope.ServiceProvider;
        await services.GetRequiredService<AppDb>().Database.EnsureCreatedAsync();

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync(AdminRole))
        {
            await roles.CreateAsync(new IdentityRole(AdminRole));
        }

        var users = services.GetRequiredService<UserManager<AppUser>>();
        const string email = "admin@example.com";
        if (string.IsNullOrEmpty(adminPassword) || await users.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var admin = new AppUser { UserName = email, Email = email };
        var result = await users.CreateAsync(admin, adminPassword);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        await users.AddToRoleAsync(admin, AdminRole);
    }
}
