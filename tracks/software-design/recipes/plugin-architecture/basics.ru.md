---
title: "Архитектура плагинов: минимальное решение"
lang: ru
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

# Архитектура плагинов: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Задача

Приложение обрабатывает текст. Операции (верхний регистр, разворот) должны добавляться без правки ядра.

## Контракт, хост и плагины

Ядро описывает контракт и хранит плагины в реестре. Плагины реализуют контракт и лежат «снаружи»:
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

- Ядро зависит только от `IPlugin` (в Python — `Protocol`), а не от `Upper` и `Reverse`.
- Реестр отвергает дубликаты: вторая регистрация `upper` дала ошибку.
- Новый плагин — это новый класс и одна регистрация; хост не меняется. Это [инверсия зависимостей](../../modules/01-solid/basics.ru.md) в масштабе приложения.

## Типичные ошибки новичков

- ❌ Хост импортирует конкретные плагины → ✅ хост знает только контракт.
- ❌ Молча перезаписывать плагин с тем же именем → ✅ отвергать дубликат.
- ❌ Контракт из десятка методов → ✅ минимальный контракт.
- ❌ Плагин лезет во внутренности хоста → ✅ плагин получает только то, что передаёт контракт.

## Связанные материалы

- Дальше: [для продакшена](advanced.ru.md)
- Принцип: [01 · SOLID](../../modules/01-solid/basics.ru.md)

## Источники

- [Plug-in (Wikipedia)](https://en.wikipedia.org/wiki/Plug-in_(computing))
- [Interfaces — C# language reference](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
- [typing.Protocol — Python documentation](https://docs.python.org/3/library/typing.html#typing.Protocol)
