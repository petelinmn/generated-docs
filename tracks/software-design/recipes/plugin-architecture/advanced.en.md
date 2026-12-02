---
title: "Plugin architecture: production-ready"
lang: en
track: software-design
kind: recipe
doc: advanced
slug: plugin-architecture
part: 3
tags: [plugin,extensibility,registry,reflection,discovery,versioning,dependency-inversion]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Plugin architecture: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md).

## Plugin discovery

Manual registration means editing the host. Discovery finds plugins on its own. In C# it is reflection by attribute: implementations of the contract marked `[Plugin]`. In Python — modules in a folder by a naming convention (`plugin_*.py`):
```csharp
using System.Reflection;

public interface IPlugin { string Execute(string input); }

[AttributeUsage(AttributeTargets.Class)]
public class PluginAttribute(string name) : Attribute { public string Name { get; } = name; }

[Plugin("upper")] public class Upper : IPlugin { public string Execute(string s) => s.ToUpperInvariant(); }
[Plugin("trim")] public class Trim : IPlugin { public string Execute(string s) => s.Trim(); }
public class NotAPlugin { }                                          // ignored: no attribute, no interface

public static class Demo
{
    // The core scans an assembly; in a real host the assembly is loaded from a plugins folder
    static Dictionary<string, IPlugin> Discover(Assembly assembly) =>
        assembly.GetTypes()
            .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsAbstract && t.GetCustomAttribute<PluginAttribute>() is not null)
            .ToDictionary(t => t.GetCustomAttribute<PluginAttribute>()!.Name, t => (IPlugin)Activator.CreateInstance(t)!);

    public static void Run()
    {
        var found = Discover(typeof(Demo).Assembly);
        Console.WriteLine($"discovered: {string.Join(", ", found.Keys.Order())}");
        Console.WriteLine($"upper: {found["upper"].Execute("abc")}, trim: '{found["trim"].Execute("  x  ")}'");
    }
}
```

```python
import importlib, pkgutil, sys, tempfile, textwrap
from pathlib import Path

# A plugins folder with two modules (created here only to make the example self-contained)
folder = Path(tempfile.mkdtemp())
(folder / "plugin_upper.py").write_text(textwrap.dedent('''
    NAME = "upper"
    def execute(text): return text.upper()
'''))
(folder / "plugin_trim.py").write_text(textwrap.dedent('''
    NAME = "trim"
    def execute(text): return text.strip()
'''))
(folder / "helper.py").write_text("X = 1\n")                     # ignored: the name does not match the convention

def discover(path):
    sys.path.insert(0, str(path))
    try:
        plugins = {}
        for info in pkgutil.iter_modules([str(path)]):
            if info.name.startswith("plugin_"):                  # the naming convention is the contract
                module = importlib.import_module(info.name)
                plugins[module.NAME] = module
        return plugins
    finally:
        sys.path.remove(str(path))

found = discover(folder)
print(f"discovered: {', '.join(sorted(found))}")
print(f"upper: {found['upper'].execute('abc')}, trim: '{found['trim'].execute('  x  ')}'")
```

```text
discovered: trim, upper
upper: ABC, trim: 'x'
```

`NotAPlugin` and `helper.py` were ignored: they have no sign of a plugin. The convention (an attribute, a file name) is part of the contract. Instead of reflection .NET can also use [code generation](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md), which does not slow down startup.

## Failure isolation and the contract version

The host must not fall because of someone else's code and must reject plugins built for another version of the contract:
```csharp
public interface IPlugin
{
    string Name { get; }
    int ApiVersion { get; }                                          // the host contract version the plugin was built for
    string Execute(string input);
}

public class Good : IPlugin { public string Name => "good"; public int ApiVersion => 2; public string Execute(string s) => s + "!"; }
public class Broken : IPlugin { public string Name => "broken"; public int ApiVersion => 2; public string Execute(string s) => throw new InvalidOperationException("boom"); }
public class Old : IPlugin { public string Name => "old"; public int ApiVersion => 1; public string Execute(string s) => s; }

public class Host(int apiVersion)
{
    private readonly List<IPlugin> _active = new();
    public List<string> Log { get; } = new();

    public void Load(IPlugin p)
    {
        if (p.ApiVersion != apiVersion) { Log.Add($"skip {p.Name}: api {p.ApiVersion}, host {apiVersion}"); return; }
        _active.Add(p);
    }

    public string RunAll(string input)
    {
        foreach (var p in _active)
        {
            try { input = p.Execute(input); }
            catch (Exception e) { Log.Add($"plugin {p.Name} failed: {e.Message}"); }   // one bad plugin must not stop the host
        }
        return input;
    }
}

public static class Demo
{
    public static void Run()
    {
        var host = new Host(apiVersion: 2);
        foreach (var p in new IPlugin[] { new Old(), new Good(), new Broken(), new Good() }) host.Load(p);
        Console.WriteLine($"result: {host.RunAll("hi")}");
        foreach (var line in host.Log) Console.WriteLine(line);
    }
}
```

```python
class Good:
    name, api_version = "good", 2
    def execute(self, text): return text + "!"

class Broken:
    name, api_version = "broken", 2
    def execute(self, text): raise RuntimeError("boom")

class Old:
    name, api_version = "old", 1
    def execute(self, text): return text

class Host:
    def __init__(self, api_version):
        self.api_version, self.active, self.log = api_version, [], []

    def load(self, plugin):
        if plugin.api_version != self.api_version:                 # the host contract version the plugin was built for
            self.log.append(f"skip {plugin.name}: api {plugin.api_version}, host {self.api_version}")
            return
        self.active.append(plugin)

    def run_all(self, text):
        for p in self.active:
            try:
                text = p.execute(text)
            except Exception as e:                                 # one bad plugin must not stop the host
                self.log.append(f"plugin {p.name} failed: {e}")
        return text

host = Host(api_version=2)
for p in (Old(), Good(), Broken(), Good()): host.load(p)
print(f"result: {host.run_all('hi')}")
for line in host.log: print(line)
```

```text
result: hi!!
skip old: api 1, host 2
plugin broken failed: boom
```

- The plugin `old` was rejected at load time: version 1 with host 2.
- The plugin `broken` threw an exception but the host went on: the result `hi!!` was built from two working `good` plugins.
- The failure was written to the log: it must not be skipped silently.

## How to choose

| Task | Solution |
|---|---|
| A few built-in variants | Strategy |
| Your own team, plugins in one repository | registration through the dependency container |
| Third-party plugins in a folder | discovery, versions, isolation |
| Untrusted code | a separate process or container |

## Best practices

- Keep the contract small and version it explicitly.
- Reject incompatible plugins at load time, not at call time.
- Catch plugin failures at the boundary and write them to a log.
- Discovery must be deterministic: the order of plugins must not depend on chance.
- Document the conventions: name, attribute, location.

## Common mistakes

- ❌ A plugin changes the host's global state → ✅ the contract passes everything needed as parameters.
- ❌ A plugin exception brings the host down → ✅ catching at the boundary.
- ❌ No contract version → ✅ a version at load time.
- ❌ The order of plugins depends on the file order in the OS → ✅ explicit sorting or priority.

## Related materials

- Before: [the minimal solution](basics.en.md)
- Next: [scale and edge cases](expert.en.md)
- In C#: [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [Reflection in .NET](https://learn.microsoft.com/en-us/dotnet/framework/reflection-and-codedom/reflection)
- [Custom attributes — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/reflection-and-attributes/)
- [pkgutil.iter_modules — Python documentation](https://docs.python.org/3/library/pkgutil.html#pkgutil.iter_modules)
- [importlib — Python documentation](https://docs.python.org/3/library/importlib.html)
