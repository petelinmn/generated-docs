---
title: "Внедрение зависимостей: продвинутый уровень"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 07-dependency-injection
part: 2
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Внедрение зависимостей: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Способы внедрения

| Способ | Когда | Минусы |
|---|---|---|
| через конструктор | обязательные зависимости (по умолчанию) | много параметров — признак перегруженного класса |
| через свойство | необязательные зависимости с разумным значением по умолчанию | объект может быть в неполном состоянии |
| через параметр метода | зависимость нужна только одному вызову | загрязняет сигнатуру |
| через фабрику (`Func<T>`, фабричный интерфейс) | зависимость создаётся позже или несколько раз | ещё один уровень косвенности |

Правило: обязательное — в конструктор; зависимость на время одного вызова — параметр метода; остальное — фабрика.

## Захваченные зависимости

Singleton, который получает в конструкторе scoped-службу, **захватывает** её: scoped-объект (например, контекст базы данных) живёт столько же, сколько singleton, хотя рассчитан на один запрос. Без проверки контейнер молчит; включённая проверка (`ValidateScopes` и `ValidateOnBuild`) обнаруживает ошибку:
```csharp
using Microsoft.Extensions.DependencyInjection;

public class DbContextLike { }
public class CacheSingleton(DbContextLike db) { public DbContextLike Db => db; }   // a singleton holding a scoped object

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddScoped<DbContextLike>();
        services.AddSingleton<CacheSingleton>();

        // without validation the scoped object is silently captured by the singleton
        using (var provider = services.BuildServiceProvider(validateScopes: false))
        {
            var cache = provider.GetRequiredService<CacheSingleton>();
            Console.WriteLine($"no validation: captured {cache.Db.GetType().Name}");
        }

        try
        {
            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        }
        catch (Exception e)
        {
            Console.WriteLine($"validation: {((AggregateException)e).InnerExceptions[0].Message}");
        }
    }
}
```

```text
no validation: captured DbContextLike
validation: Error while validating the service descriptor 'ServiceType: CacheSingleton Lifetime: Singleton ImplementationType: CacheSingleton': Cannot consume scoped service 'DbContextLike' from singleton 'CacheSingleton'.
```

Во встроенном контейнере .NET проверка включена по умолчанию только в среде разработки (в веб-приложениях); в остальных случаях её включают явно. В Python такой проблемы у ручного контейнера нет, пока вы сами не кэшируете объект «на запрос» в singleton.

## Циклические зависимости

Если `A` требует `B`, а `B` требует `A`, граф построить нельзя:
```csharp
using Microsoft.Extensions.DependencyInjection;

public class A(B b) { }
public class B(A a) { }

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddTransient<A>();
        services.AddTransient<B>();
        using var provider = services.BuildServiceProvider();
        try { provider.GetRequiredService<A>(); }
        catch (InvalidOperationException e) { Console.WriteLine(e.Message.Split('\n')[0]); }
    }
}
```

```text
A circular dependency was detected for the service of type 'A'.
```

Цикл — признак дизайна: две службы слишком связаны. Лечение: вынести общую часть в третий класс, заменить одну связь событием ([Observer](../05-behavioral-patterns-1/overview.ru.md)) или передать зависимость методу. Обход через внедрение свойств или `Lazy<T>` лишь прячет проблему.

## Несколько реализаций одной службы

Когда зарегистрировано несколько реализаций интерфейса, у контейнера есть правила:
```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

public interface INotifier { string Name { get; } }
public class Email : INotifier { public string Name => "email"; }
public class Sms : INotifier { public string Name => "sms"; }
public class Push : INotifier { public string Name => "push"; }

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddSingleton<INotifier, Email>();
        services.AddSingleton<INotifier, Sms>();                       // a second registration of the same service type
        services.TryAddSingleton<INotifier, Push>();                   // ignored: the type is already registered
        services.AddKeyedSingleton<INotifier, Push>("urgent");         // keyed registration (.NET 8+)

        using var provider = services.BuildServiceProvider();
        Console.WriteLine($"single:  {provider.GetRequiredService<INotifier>().Name}");                       // the last one wins
        Console.WriteLine($"all:     {string.Join(",", provider.GetServices<INotifier>().Select(n => n.Name))}");
        Console.WriteLine($"keyed:   {provider.GetRequiredKeyedService<INotifier>("urgent").Name}");
    }
}
```

```text
single:  sms
all:     email,sms
keyed:   push
```

Запрос одной службы возвращает **последнюю** регистрацию, `GetServices` — все (в порядке регистрации), `TryAdd...` не добавляет, если тип уже зарегистрирован, а ключевые службы (`AddKeyed...`, .NET 8+) выбираются по ключу. Нужно «одну из нескольких по условию» — используйте [Strategy](../05-behavioral-patterns-1/overview.ru.md) и фабрику.

## DI в Python

Python динамичен, поэтому DI часто реализуется без контейнера:

- параметры функций и конструкторов (как в примере из основ);
- `functools.partial` — предварительная подстановка зависимости;
- значения по умолчанию, которые тест переопределяет (осторожно: значение по умолчанию вычисляется один раз);
- `Protocol` — описание того, что нужно классу ([ISP](../01-solid/overview.ru.md)).

Сторонние контейнеры существуют, но в маленьких проектах обычно избыточны.

## Как выбрать

| Ситуация | Подход |
|---|---|
| Приложение до нескольких десятков служб | ручная сборка (pure DI) |
| Веб-приложение на ASP.NET Core | встроенный контейнер |
| Нужны перехватчики, сложное разрешение по условию | сторонний контейнер |
| Скрипт или библиотека на Python | параметры и функции |

## Лучшие практики

- Один корень композиции; бизнес-классы не знают о контейнере.
- Внедряйте интерфейсы или узкие протоколы, а не конкретные классы.
- Не более 3–4 параметров конструктора: больше — повод разделить класс.
- Для служб с состоянием подумайте о потокобезопасности перед регистрацией singleton.
- Включайте проверку областей и графа при сборке.
- Не внедряйте контейнер (`IServiceProvider`) в бизнес-классы.

## Частые ошибки

- ❌ Singleton зависит от scoped → ✅ проверка областей, фабрика или другая область.
- ❌ Цикл, «решённый» ленивым внедрением → ✅ пересмотреть границы.
- ❌ Регистрация по конкретным классам везде → ✅ интерфейсы на границах.
- ❌ Один интерфейс с десятком методов ради удобства внедрения → ✅ узкие интерфейсы.

## Связанные материалы

- Раньше: [базовая теория](basics.ru.md), [01 · SOLID](../01-solid/advanced.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Следующий модуль: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/overview.ru.md)
- В C#: [Внедрение зависимостей, конфигурация, логирование](../../../csharp/modules/13-di-config-logging/advanced.ru.md)

## Источники

- [Dependency injection guidelines — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)
- [Service lifetimes — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [functools.partial — Python documentation](https://docs.python.org/3/library/functools.html#functools.partial)
