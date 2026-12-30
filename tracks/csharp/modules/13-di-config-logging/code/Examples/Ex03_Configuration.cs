// Example: configuration sources and their precedence
// Module: csharp/13-di-config-logging (basics)
// Tests: dotnet test --filter "FullyQualifiedName~ConfigurationTests"
using Microsoft.Extensions.Configuration;

namespace Examples;

public static class Configurations
{
    // The source added last wins.
    public static IConfigurationRoot Layered() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Mail:Host"] = "base", ["Mail:Port"] = "25" })
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Mail:Host"] = "override" })
        .Build();

    public static IConfigurationRoot FromEnvironment(string prefix) =>
        new ConfigurationBuilder().AddEnvironmentVariables(prefix).Build();

    public static IConfigurationRoot FromCommandLine(params string[] args) =>
        new ConfigurationBuilder().AddCommandLine(args).Build();
}
