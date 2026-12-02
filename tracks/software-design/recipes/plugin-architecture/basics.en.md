---
title: "Plugin architecture: the minimal solution"
lang: en
track: software-design
kind: recipe
doc: basics
slug: plugin-architecture
part: 3
tags: [plugin,extensibility,registry,reflection,discovery,versioning,dependency-inversion]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Plugin architecture: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs.

## The task

An application processes text. Operations (upper case, reverse) must be added without editing the core.

## A contract, a host and plugins

The core describes the contract and keeps plugins in a registry. Plugins implement the contract and live "outside":
```csharp
// The core knows only this contract, never the concrete plugins
public interface IPlugin
{
    string Name { get; }
    string Execute(string input);
}

public class PluginHost
{
    private readonly Dictionary<string, IPlugin> _plugins = new();

    public void Register(IPlugin plugin)
    {
        if (!_plugins.TryAdd(plugin.Name, plugin))
            throw new InvalidOperationException($"duplicate plugin '{plugin.Name}'");
    }

    public string Run(string name, string input) =>
        _plugins.TryGetValue(name, out var p) ? p.Execute(input) : throw new KeyNotFoundException($"no plugin '{name}'");

    public IEnumerable<string> Names => _plugins.Keys.Order();
}

// Plugins live "outside" the core and can be added without editing it
public class Upper : IPlugin { public string Name => "upper"; public string Execute(string s) => s.ToUpperInvariant(); }
public class Reverse : IPlugin { public string Name => "reverse"; public string Execute(string s) => new(s.Reverse().ToArray()); }

public static class Demo
{
    public static void Run()
    {
        var host = new PluginHost();
        host.Register(new Upper());
        host.Register(new Reverse());
        Console.WriteLine($"plugins: {string.Join(", ", host.Names)}");
        Console.WriteLine($"upper:   {host.Run("upper", "hello")}");
        Console.WriteLine($"reverse: {host.Run("reverse", "hello")}");
        try { host.Register(new Upper()); }
        catch (InvalidOperationException e) { Console.WriteLine($"error: {e.Message}"); }
    }
}
```

```python
from typing import Protocol

class Plugin(Protocol):                                     # the core knows only this contract
    name: str
    def execute(self, text: str) -> str: ...

class PluginHost:
    def __init__(self): self._plugins: dict[str, Plugin] = {}

    def register(self, plugin: Plugin) -> None:
        if plugin.name in self._plugins:
            raise ValueError(f"duplicate plugin '{plugin.name}'")
        self._plugins[plugin.name] = plugin

    def run(self, name: str, text: str) -> str:
        if name not in self._plugins: raise KeyError(f"no plugin '{name}'")
        return self._plugins[name].execute(text)

    @property
    def names(self): return sorted(self._plugins)

# Plugins live "outside" the core and can be added without editing it
class Upper:
    name = "upper"
    def execute(self, text): return text.upper()

class Reverse:
    name = "reverse"
    def execute(self, text): return text[::-1]

host = PluginHost()
host.register(Upper())
host.register(Reverse())
print(f"plugins: {', '.join(host.names)}")
print(f"upper:   {host.run('upper', 'hello')}")
print(f"reverse: {host.run('reverse', 'hello')}")
try:
    host.register(Upper())
except ValueError as e:
    print(f"error: {e}")
```

```text
plugins: reverse, upper
upper:   HELLO
reverse: olleh
error: duplicate plugin 'upper'
```

- The core depends only on `IPlugin` (in Python a `Protocol`), not on `Upper` and `Reverse`.
- The registry rejects duplicates: a second registration of `upper` gave an error.
- A new plugin is a new class and one registration; the host does not change. This is [dependency inversion](../../modules/01-solid/basics.en.md) at the scale of an application.

## Common beginner mistakes

- ❌ The host imports concrete plugins → ✅ the host knows only the contract.
- ❌ Silently overwriting a plugin with the same name → ✅ reject the duplicate.
- ❌ A contract of a dozen methods → ✅ a minimal contract.
- ❌ A plugin reaches into the host's internals → ✅ a plugin gets only what the contract passes.

## Related materials

- Next: [production-ready](advanced.en.md)
- Principle: [01 · SOLID](../../modules/01-solid/basics.en.md)

## Sources

- [Plug-in (Wikipedia)](https://en.wikipedia.org/wiki/Plug-in_(computing))
- [Interfaces — C# language reference](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
- [typing.Protocol — Python documentation](https://docs.python.org/3/library/typing.html#typing.Protocol)
