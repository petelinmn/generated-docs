// Example: configuration sources, priority and binding.
// Module: csharp/13a-di-options-configuration-catalog (basics)
// Tests: dotnet test --filter "FullyQualifiedName~ConfigurationSources"
using System.Text;
using Microsoft.Extensions.Configuration;

namespace Examples;

public static class ConfigurationSources
{
    #region layers
    public static (string Host, string Port, string From) Layers()
    {
        var json = """{ "Mail": { "Host": "from-json", "Port": 25 } }""";
        var config = new ConfigurationBuilder()
            .AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(json)))
            .AddInMemoryCollection(new Dictionary<string, string?> { ["MAIL:HOST"] = "from-memory" }) // later wins, keys ignore case
            .AddCommandLine(["--Mail:From", "noreply@x.y"])
            .Build();
        return (config["mail:host"]!, config["Mail:Port"]!, config["Mail:From"]!);
    }
    #endregion

    #region command-line
    public static IReadOnlyList<string> CommandLine()
    {
        var mappings = new Dictionary<string, string> { ["-v"] = "Verbose" };
        var config = new ConfigurationBuilder()
            .AddCommandLine(["--Mail:Host=a", "/Port", "25", "-v", "x", "Key=val"], mappings)
            .Build();
        return [.. config.AsEnumerable().Where(p => p.Value is not null).Select(p => $"{p.Key}={p.Value}").Order()];
    }
    #endregion

    #region environment
    public static (string? Host, string? Port) EnvironmentVariables()
    {
        Environment.SetEnvironmentVariable("EXCFG_Mail__Host", "env-host");
        Environment.SetEnvironmentVariable("EXCFG_Mail__Port", "587");
        var config = new ConfigurationBuilder().AddEnvironmentVariables("EXCFG_").Build();  // the prefix is removed
        return (config["Mail:Host"], config["Mail:Port"]);                                   // __ means ':'
    }
    #endregion

    #region files
    public static (string? Ini, string? Xml, string? PerFile) Files(string directory)
    {
        File.WriteAllText(Path.Combine(directory, "a.ini"), "[Mail]\nHost=ini\n");
        File.WriteAllText(Path.Combine(directory, "a.xml"), "<settings><Mail><Port>25</Port></Mail></settings>");
        var secrets = Directory.CreateDirectory(Path.Combine(directory, "secrets")).FullName;
        File.WriteAllText(Path.Combine(secrets, "Mail__Password"), "pw");                  // file name = key

        var config = new ConfigurationBuilder()
            .AddIniFile(Path.Combine(directory, "a.ini"))
            .AddXmlFile(Path.Combine(directory, "a.xml"))
            .AddKeyPerFile(secrets)
            .Build();
        return (config["Mail:Host"], config["Mail:Port"], config["Mail:Password"]);
    }
    #endregion

    #region binding
    public enum Mode { Fast, Safe }
    public sealed record Retry(int Count, TimeSpan Delay);

    public sealed class Server
    {
        [ConfigurationKeyName("host-name")] public string Host { get; set; } = "";
        public Mode Mode { get; set; }
        public Retry? Retry { get; set; }
        public List<string> Tags { get; set; } = ["default"];
        public Dictionary<string, int> Limits { get; } = [];
    }

    public static Server Bind()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["host-name"] = "api", ["Mode"] = "safe", ["Retry:Count"] = "3", ["Retry:Delay"] = "00:00:02",
            ["Tags:0"] = "a", ["Tags:1"] = "b", ["Limits:read"] = "100",
        }).Build();
        return config.Get<Server>()!;
    }
    #endregion

    #region get-value
    public static (int Port, int Fallback, string Error) GetValue()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Port"] = "8080", ["Bad"] = "abc" })
            .Build();
        var error = "";
        try { config.GetValue<int>("Bad"); }
        catch (InvalidOperationException e) { error = e.Message; }
        return (config.GetValue<int>("Port"), config.GetValue("Missing", 42), error);
    }

    public static string UnknownKey()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Count"] = "1", ["Delay"] = "00:00:01", ["Dealy"] = "2" })
            .Build();
        try { config.Get<Retry>(o => o.ErrorOnUnknownConfiguration = true); }
        catch (InvalidOperationException e) { return e.Message; }
        return "no error";
    }
    #endregion
}
