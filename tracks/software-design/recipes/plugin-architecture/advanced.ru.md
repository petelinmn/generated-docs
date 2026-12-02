---
title: "Архитектура плагинов: для продакшена"
lang: ru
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

# Архитектура плагинов: для продакшена

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [минимальное решение](basics.ru.md).

## Обнаружение плагинов

Ручная регистрация означает правку хоста. Обнаружение ищет плагины само. В C# это рефлексия по атрибуту: нужны реализации контракта, помеченные `[Plugin]`. В Python — модули в папке по соглашению об именах (`plugin_*.py`):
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

`NotAPlugin` и `helper.py` проигнорированы: у них нет признака плагина. Соглашение (атрибут, имя файла) — часть контракта. Вместо рефлексии в .NET бывает и [генерация кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md), которая не тормозит запуск.

## Изоляция сбоев и версия контракта

Хост не должен падать из-за чужого кода и обязан отвергать плагины, собранные под другой версией контракта:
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

- Плагин `old` отклонён при загрузке: версия 1 при хосте 2.
- Плагин `broken` бросил исключение, но хост продолжил: результат `hi!!` собран из двух рабочих `good`.
- Отказ записан в журнал: молча пропускать нельзя.

## Как выбрать

| Задача | Решение |
|---|---|
| Несколько встроенных вариантов | Strategy |
| Своя команда, плагины в одном репозитории | регистрация через контейнер зависимостей |
| Сторонние плагины в папке | обнаружение, версии, изоляция |
| Недоверенный код | отдельный процесс или контейнер |

## Лучшие практики

- Держите контракт маленьким и версионируйте его явно.
- Отвергайте несовместимые плагины при загрузке, а не при вызове.
- Перехватывайте сбои плагина на границе и пишите их в журнал.
- Обнаружение должно быть детерминированным: порядок плагинов не должен зависеть от случайности.
- Документируйте соглашения: имя, атрибут, расположение.

## Частые ошибки

- ❌ Плагин меняет глобальное состояние хоста → ✅ контракт передаёт всё нужное параметрами.
- ❌ Исключение плагина роняет хост → ✅ перехват на границе.
- ❌ Без версии контракта → ✅ версия при загрузке.
- ❌ Порядок плагинов зависит от порядка файлов в ОС → ✅ явная сортировка или приоритет.

## Связанные материалы

- Раньше: [минимальное решение](basics.ru.md)
- Дальше: [масштаб и крайние случаи](expert.ru.md)
- В C#: [Рефлексия и генераторы исходного кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [Reflection in .NET](https://learn.microsoft.com/en-us/dotnet/framework/reflection-and-codedom/reflection)
- [Custom attributes — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/reflection-and-attributes/)
- [pkgutil.iter_modules — Python documentation](https://docs.python.org/3/library/pkgutil.html#pkgutil.iter_modules)
- [importlib — Python documentation](https://docs.python.org/3/library/importlib.html)
