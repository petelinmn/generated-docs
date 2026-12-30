using Examples;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

public class ReplacedDependenciesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public void The_application_uses_sqlite_and_the_fixed_clock()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDb>();

        Assert.Contains("Sqlite", db.Database.ProviderName);
        Assert.Equal("DataSource=:memory:", db.Database.GetDbConnection().ConnectionString);
        Assert.Equal(ApiFactory.Now, scope.ServiceProvider.GetRequiredService<IClock>().UtcNow);
    }
}
