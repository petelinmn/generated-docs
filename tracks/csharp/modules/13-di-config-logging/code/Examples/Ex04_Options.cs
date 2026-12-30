// Example: the options pattern
// Module: csharp/13-di-config-logging (basics)
// Tests: dotnet test --filter "FullyQualifiedName~OptionsTests"
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Examples;

public class MailOptions
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 25;
}

public class Mailer(IOptions<MailOptions> options)
{
    public string Target => $"{options.Value.Host}:{options.Value.Port}";
}

public static class OptionsDemo
{
    public static string Target(Dictionary<string, string?> settings)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        var services = new ServiceCollection();
        services.Configure<MailOptions>(configuration.GetSection("Mail"));
        services.AddSingleton<Mailer>();
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<Mailer>().Target;
    }
}
