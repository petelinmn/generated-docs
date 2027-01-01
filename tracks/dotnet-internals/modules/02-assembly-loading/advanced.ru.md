---
title: "02 · Загрузка сборок: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 02 · Загрузка сборок: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~60 мин

## Плагин: три проекта

Магазин хочет добавлять скидки, не пересобирая сервис. Нужны три сборки: общий **контракт**, программа и плагин. Программа и плагин знают только контракт.

`Contract/IDiscount.cs`:

```csharp
namespace Shop;

public interface IDiscount
{
    string Name { get; }
    decimal Apply(decimal price);
}
```

`Contract/Contract.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
</Project>
```

Плагин:

`Winter/WinterDiscount.cs`:

```csharp
namespace Winter;

public class WinterDiscount : Shop.IDiscount
{
    public string Name => "winter";
    public decimal Apply(decimal price) => price * 0.8m;
}
```

`Winter/Winter.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <EnableDynamicLoading>true</EnableDynamicLoading>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Contract/Contract.csproj" Private="false" ExcludeAssets="runtime" />
  </ItemGroup>
</Project>
```

- `EnableDynamicLoading` кладёт рядом с плагином его зависимости и `deps.json`.
- `Private="false"` и `ExcludeAssets="runtime"` запрещают копировать контракт в папку плагина. Почему это важно — ниже.

Программа:

`Host/Program.cs`:

```csharp
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Shop;

WeakReference context = Use(Path.GetFullPath(args[0]));
for (var i = 0; context.IsAlive && i < 10; i++)
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
}
Console.WriteLine($"unloaded: {!context.IsAlive}");

// A separate method: no variable of Main keeps the plugin alive.
[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Use(string path)
{
    var context = new PluginContext(path);
    Assembly assembly = context.LoadFromAssemblyPath(path);
    foreach (Type type in assembly.GetExportedTypes().Where(typeof(IDiscount).IsAssignableFrom))
    {
        var discount = (IDiscount)Activator.CreateInstance(type)!;
        Console.WriteLine($"{discount.Name}: {discount.Apply(900m)}");
    }
    Console.WriteLine($"{assembly.GetName().Name} lives in {AssemblyLoadContext.GetLoadContext(assembly)!.Name}");
    Console.WriteLine($"Contract lives in {AssemblyLoadContext.GetLoadContext(typeof(IDiscount).Assembly)!.Name}");
    context.Unload();
    return new WeakReference(context);
}

sealed class PluginContext(string path) : AssemblyLoadContext("plugin", isCollectible: true)
{
    private readonly AssemblyDependencyResolver _resolver = new(path);

    protected override Assembly? Load(AssemblyName name) =>
        _resolver.ResolveAssemblyToPath(name) is { } file ? LoadFromAssemblyPath(file) : null;   // null: ask the default context
}
```

`Host/Host.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup><ProjectReference Include="../Contract/Contract.csproj" /></ItemGroup>
</Project>
```

```bash
dotnet build Winter > log.txt
dotnet build Host > log.txt
ls Winter/bin/Debug/net11.0 | grep dll
dotnet Host/bin/Debug/net11.0/Host.dll Winter/bin/Debug/net11.0/Winter.dll
```

```text
Winter.dll
winter: 720.0
Winter lives in plugin
Contract lives in Default
unloaded: True
```

- `AssemblyDependencyResolver` читает `Winter.deps.json` и знает, где зависимости плагина.
- `Load` сначала ищет у плагина. Для контракта ответ — `null`: «спросите основной контекст».
- Плагин живёт в своём контексте, контракт — в основном. Поэтому интерфейс у обоих один.
- После `Unload` и сборки мусора контекст исчез.

## Самая частая ошибка: контракт скопирован в плагин

Уберём два атрибута из ссылки на контракт и соберём плагин снова.

```bash
sed -i 's/ Private="false" ExcludeAssets="runtime"//' Winter/Winter.csproj
dotnet build Winter > log.txt
ls Winter/bin/Debug/net11.0 | grep dll
dotnet Host/bin/Debug/net11.0/Host.dll Winter/bin/Debug/net11.0/Winter.dll
```

```text
Contract.dll
Winter.dll
Winter lives in plugin
Contract lives in Default
unloaded: True
```

Ни ошибки, ни скидки. В папке плагина появился свой `Contract.dll`, и контекст загрузил его. Теперь `IDiscount` плагина и `IDiscount` программы — разные типы, и `IsAssignableFrom` отвечает «нет». Приведение типа показало бы это явно:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Runtime.Loader;

string path = typeof(Order).Assembly.Location;
var second = new AssemblyLoadContext("second");
object order = Activator.CreateInstance(second.LoadFromAssemblyPath(path).GetType("Order")!)!;
Console.WriteLine($"{order.GetType().FullName} is Order: {order is Order}");
try { _ = (Order)order; }
catch (InvalidCastException error) { Console.WriteLine(error.Message.Replace(path, "app.dll")); }

public class Order;
```

```text
Order is Order: False
[A]Order cannot be cast to [B]Order. Type A originates from 'app, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null' in the context '"second" System.Runtime.Loader.AssemblyLoadContext #0' at location 'app.dll'. Type B originates from 'app, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null' in the context 'Default' at location 'app.dll'.
```

Сообщение называет один и тот же тип дважды: `[A]Order cannot be cast to [B]Order`. Это верный признак двух контекстов.

Защита в коде: в `Load` сразу возвращать `null` для имён, которые делит программа, и сообщать, если в плагине не нашлось ни одного подходящего типа.

## Выгрузка

`Unload` — просьба, а не команда. Контекст исчезнет, когда на его объекты, типы и потоки никто не ссылается. Одна подписка на событие программы держит плагин целиком:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

string path = Assembly.GetExecutingAssembly().Location;
Console.WriteLine($"clean: {Unloaded(Load(path, keep: false))}");
Console.WriteLine($"with an event subscription: {Unloaded(Load(path, keep: true))}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Load(string path, bool keep)
{
    var context = new AssemblyLoadContext("plugin", isCollectible: true);
    Type type = context.LoadFromAssemblyPath(path).GetType("Plugin")!;
    if (keep)
        AppDomain.CurrentDomain.ProcessExit += type.GetMethod("OnExit")!.CreateDelegate<EventHandler>();
    context.Unload();
    return new WeakReference(context);
}

static bool Unloaded(WeakReference context)
{
    for (var i = 0; context.IsAlive && i < 10; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
    return !context.IsAlive;
}

public static class Plugin
{
    public static void OnExit(object? sender, EventArgs e) { }
}
```

```text
clean: True
with an event subscription: False
```

Что обычно держит контекст:

- подписка на событие, таймер, незавершённая задача;
- статический словарь программы с типом плагина в ключе (так делают кэши сериализаторов);
- переменная в ещё работающем методе — поэтому загрузка вынесена в отдельный метод с `NoInlining`;
- поток, который плагин запустил и не остановил.

Если выгрузка нужна часто и надёжно, берут отдельный процесс.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `Assembly.LoadFile` для каждого запроса | типы копятся до перезапуска | один контекст на плагин |
| контракт в папке плагина | типы не совпадают | `Private="false"`, `ExcludeAssets="runtime"` |
| контракт часто меняется | все плагины пересобирать | маленький стабильный контракт |
| плагин считается безопасным | он может всё, что и программа | процесс, контейнер |
| файл плагина занят, его не обновить | | копировать в новую папку с версией |

## Связанные материалы

- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [Create a .NET application with plugins](https://learn.microsoft.com/dotnet/core/tutorials/creating-app-with-plugin-support)
- [Understanding AssemblyLoadContext](https://learn.microsoft.com/dotnet/core/dependency-loading/understanding-assemblyloadcontext)
- [Assembly unloadability](https://learn.microsoft.com/dotnet/standard/assembly/unloadability)
