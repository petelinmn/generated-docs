// Example: every way to validate options.
// Module: csharp/13a-di-options-configuration-catalog (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Validation"
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Examples;

public static partial class Validation
{
    #region types
    public sealed class Endpoint
    {
        [Required] public string? Url { get; set; }
    }

    public sealed class ClientOptions
    {
        [Required] public string? Name { get; set; }
        [Range(1, 10)] public int Retries { get; set; }
        [ValidateObjectMembers] public Endpoint Primary { get; set; } = new();
        [ValidateEnumeratedItems] public List<Endpoint> Fallbacks { get; } = [];
    }
    #endregion

    public static IReadOnlyList<string> Failures(Action<IServiceCollection> setup)
    {
        var services = new ServiceCollection();
        setup(services);
        using var sp = services.BuildServiceProvider();
        try { _ = sp.GetRequiredService<IOptions<ClientOptions>>().Value; return []; }
        catch (OptionsValidationException e) { return [.. e.Failures]; }
    }

    #region data-annotations
    public static IReadOnlyList<string> DataAnnotations() => Failures(s => s.AddOptions<ClientOptions>()
        .Configure(o => o.Retries = 100)
        .ValidateDataAnnotations()
        .Validate(o => o.Fallbacks.Count > 0, "At least one fallback is required."));
    #endregion

    #region generator
    [OptionsValidator]                                  // the body is generated at compile time
    public sealed partial class ClientOptionsValidator : IValidateOptions<ClientOptions>;

    public static IReadOnlyList<string> Generated() => Failures(s =>
    {
        s.AddSingleton<IValidateOptions<ClientOptions>, ClientOptionsValidator>();
        s.Configure<ClientOptions>(o => o.Fallbacks.Add(new Endpoint()));
    });
    #endregion

    #region custom
    public sealed class RetryValidator : IValidateOptions<ClientOptions>
    {
        public ValidateOptionsResult Validate(string? name, ClientOptions o)
        {
            var result = new ValidateOptionsResultBuilder();
            if (o.Retries > 0 && o.Primary.Url is null) result.AddError("Retries require a primary URL.");
            return result.Build();
        }
    }

    public static IReadOnlyList<string> Custom() => Failures(s =>
    {
        s.AddSingleton<IValidateOptions<ClientOptions>, RetryValidator>();
        s.Configure<ClientOptions>(o => o.Retries = 2);
    });
    #endregion

    #region on-start
    public static void ValidateAtStartup(IServiceCollection services) =>
        services.AddOptions<ClientOptions>().ValidateDataAnnotations().ValidateOnStart();
    #endregion

    #region async
    public static void ValidateAsync(IServiceCollection services, Func<string, CancellationToken, Task<bool>> ping) =>
        services.AddOptions<ClientOptions>()
            .Configure(o => o.Primary.Url = "https://x.y")
            .Validate(async (o, ct) => await ping(o.Primary.Url!, ct), "Primary URL is unreachable.")
            .ValidateOnStart();                          // async validators run only at host startup
    #endregion
}
