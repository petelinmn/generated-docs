---
title: "Справочник DI, Options и Configuration: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, service-lifetime, keyed-services, disposal, options-pattern, options-validation, configuration, generic-host, background-service]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# Справочник DI, Options и Configuration: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [13 · DI, конфигурация, логирование: продвинутая](../13-di-config-logging/advanced.ru.md) · **Время:** ~3 ч

Здесь то, на чём ошибаются в боевом коде: выбор конструктора, захваченные зависимости и освобождение, keyed-сервисы, декораторы и фабрики, порядок настройки Options, все способы проверки, асинхронная проверка, перезагрузка, запуск хоста и фоновые сервисы. Примеры — в [code/Examples](code/Examples/Ex02_Resolution.cs).

## Как контейнер создаёт объекты

Контейнер выбирает конструктор с наибольшим числом параметров, которые может разрешить. Необязательный параметр, не зарегистрированный в контейнере, получает своё значение по умолчанию:

```csharp
public sealed class Dependency;
public sealed class TwoConstructors
{
    public string Used { get; }
    public TwoConstructors() => Used = "()";
    public TwoConstructors(Dependency d) => Used = "(Dependency)";
}

public sealed class Optional(Dependency? dependency = null, int retries = 3)
{
    public string Description { get; } = $"dependency={(dependency is null ? "null" : "resolved")}, retries={retries}";
}

public static (string Constructor, string Optional) Select()
{
    var services = new ServiceCollection();
    services.AddSingleton<Dependency>().AddTransient<TwoConstructors>();
    using var sp = services.BuildServiceProvider();
    var ctor = sp.GetRequiredService<TwoConstructors>().Used;         // the longest satisfiable

    using var empty = new ServiceCollection().AddTransient<Optional>().BuildServiceProvider();
    var optional = empty.GetRequiredService<Optional>().Description;  // default values are used
    return (ctor, optional);
}
```

Результат: `("(Dependency)", "dependency=null, retries=3")`. Если два конструктора подходят, но ни один не содержит все параметры другого, будет ошибка неоднозначности (проверено в [модуле 13](../13-di-config-logging/expert.ru.md#как-устроен-контейнер)). `Func<T>` и `Lazy<T>` контейнер сам не строит: запрос `Func<IClock>` — это обычная «не могу разрешить».

### `ActivatorUtilities`

Нужен, когда часть аргументов даёт контейнер, а часть — вызывающий код:

```csharp
public sealed class Job(Dependency dependency, string name)
{
    public string Name { get; } = name;
    public Dependency Dependency { get; } = dependency;
}

public static (string FromCreateInstance, string FromFactory) Activate()
{
    using var sp = new ServiceCollection().AddSingleton<Dependency>().BuildServiceProvider();

    // Constructor arguments are matched by type; the rest comes from the container.
    var once = ActivatorUtilities.CreateInstance<Job>(sp, "import");

    // Compile once, create many times.
    ObjectFactory<Job> factory = ActivatorUtilities.CreateFactory<Job>([typeof(string)]);
    var again = factory(sp, ["export"]);
    return (once.Name, again.Name);
}
```

`CreateInstance` каждый раз заново ищет конструктор. `CreateFactory` компилирует делегат один раз: в замере 245 нс против 896 нс ([экспертная теория](expert.ru.md#стоимость)). Оба метода не регистрируют объект в контейнере, поэтому освобождать его должны вы.

### Проверить, не создавая

```csharp
public static (bool Registered, bool Unregistered, bool Provider) IsService()
{
    using var sp = new ServiceCollection().AddSingleton<Dependency>().BuildServiceProvider();
    var check = sp.GetRequiredService<IServiceProviderIsService>();   // does not create anything
    return (check.IsService(typeof(Dependency)),
            check.IsService(typeof(Job)),
            check.IsService(typeof(IServiceProvider)));
}
```

## Время жизни на практике

### Scope вне веб-запроса

Singleton (фоновый сервис, кеш) не может держать scoped-сервис. Он создаёт область на каждую единицу работы:

```csharp
public sealed class UnitOfWork
{
    public Guid Id { get; } = Guid.NewGuid();
}

// A singleton must not depend on a scoped service; it creates a scope per unit of work.
public sealed class Worker(IServiceScopeFactory scopes)
{
    public async Task<Guid> RunOnceAsync()
    {
        await using var scope = scopes.CreateAsyncScope();
        return scope.ServiceProvider.GetRequiredService<UnitOfWork>().Id;
    }
}
```

### Захваченная зависимость

Если singleton получает scoped-сервис в конструктор, тот живёт столько же, сколько singleton: «захвачен». Проверки `ValidateScopes` и `ValidateOnBuild` ловят это при сборке провайдера:

```csharp
public sealed class Cache(UnitOfWork work)
{
    public UnitOfWork Work { get; } = work;
}

public static string CaptiveError()
{
    var services = new ServiceCollection();
    services.AddScoped<UnitOfWork>().AddSingleton<Cache>();
    try
    {
        using var sp = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        return "built";
    }
    catch (AggregateException e) { return e.InnerExceptions[0].InnerException!.Message; }
}
```

Сообщение: `Cannot consume scoped service 'Examples.Scopes+UnitOfWork' from singleton 'Examples.Scopes+Cache'.` Фабрика `sp => …` регистрации singleton получает **корневой** провайдер: при `ValidateScopes` запрос scoped-сервиса внутри неё бросает `Cannot resolve scoped service … from root provider`, а без проверок молча создаёт «вечный» экземпляр.

Хост включает обе проверки только в окружении `Development`:

```csharp
public interface IMissing;
public sealed class NeedsMissing(IMissing missing) { public IMissing Missing => missing; }

public static string Build(string environment)
{
    var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = environment });
    builder.Logging.ClearProviders();
    builder.Services.AddSingleton<NeedsMissing>();
    try { using var host = builder.Build(); return "built"; }
    catch (AggregateException) { return "failed"; }
}
```

`Build("Development")` падает на неразрешимом сервисе, `Build("Production")` собирается успешно и упадёт только на первом обращении.

### Освобождение

Контейнер освобождает то, что создал, в порядке, **обратном** созданию, поэтому зависимые освобождаются раньше зависимостей:

```csharp
public sealed class Log { public List<string> Entries { get; } = []; }
public sealed class Connection(Log log) : IDisposable { public void Dispose() => log.Entries.Add("Connection"); }
public sealed class Transaction(Log log, Connection connection) : IDisposable
{
    public Connection Connection { get; } = connection;
    public void Dispose() => log.Entries.Add("Transaction");
}

public static IReadOnlyList<string> DisposalOrder()
{
    var services = new ServiceCollection();
    var log = new Log();
    services.AddSingleton(log).AddScoped<Connection>().AddScoped<Transaction>();
    using var sp = services.BuildServiceProvider();
    using (var scope = sp.CreateScope()) scope.ServiceProvider.GetRequiredService<Transaction>();
    return log.Entries;                                   // dependents are disposed first
}
```

Результат: `[Transaction, Connection]`.

```csharp
public sealed class AsyncOnly : IAsyncDisposable { public ValueTask DisposeAsync() => default; }

public static async Task<string> AsyncDisposalAsync()
{
    var services = new ServiceCollection().AddScoped<AsyncOnly>();
    await using var sp = services.BuildServiceProvider();
    await using (var good = sp.CreateAsyncScope()) good.ServiceProvider.GetRequiredService<AsyncOnly>();

    try
    {
        using var bad = sp.CreateScope();                  // synchronous Dispose
        bad.ServiceProvider.GetRequiredService<AsyncOnly>();
    }
    catch (InvalidOperationException e) { return e.Message; }
    return "no error";
}
```

Сервис только с `IAsyncDisposable` в синхронной области — это `InvalidOperationException`: `'AsyncOnly' type only implements IAsyncDisposable. Use DisposeAsync to dispose the container.` Используйте `CreateAsyncScope` и `await using`. Если тип реализует оба интерфейса, `DisposeAsync` вызывает `DisposeAsync`, а синхронный `Dispose` — `Dispose`.

Транзиентные `IDisposable`-объекты контейнер помнит до конца своей области. Из корневого провайдера это утечка: они освободятся только вместе с приложением.

## Keyed-сервисы

Ключ отличает реализации одного интерфейса; без ключа keyed-регистрации не видны:

```csharp
public interface IStorage { string Name { get; } }
public sealed class MemoryStorage : IStorage { public string Name => "memory"; }
public sealed class DiskStorage : IStorage { public string Name => "disk"; }

public sealed class Uploader([FromKeyedServices("disk")] IStorage storage)
{
    public string Target => storage.Name;
}

public static (string Injected, string Resolved, bool PlainIsMissing) Basic()
{
    var services = new ServiceCollection();
    services.AddKeyedSingleton<IStorage, MemoryStorage>("memory");
    services.AddKeyedSingleton<IStorage, DiskStorage>("disk");
    services.AddTransient<Uploader>();
    using var sp = services.BuildServiceProvider();

    return (sp.GetRequiredService<Uploader>().Target,
            sp.GetRequiredKeyedService<IStorage>("memory").Name,
            sp.GetService<IStorage>() is null);       // keyed registrations are invisible without a key
}
```

Результат: `("disk", "memory", true)`. `KeyedService.AnyKey` — регистрация на любой ключ: каждый ключ получает свой singleton, а сам ключ можно принять в конструктор через `[ServiceKey]`:

```csharp
public sealed class Tenant([ServiceKey] string key) { public string Key => key; }

public static (string First, string Second, bool SameInstance) AnyKey()
{
    var services = new ServiceCollection().AddKeyedSingleton<Tenant>(KeyedService.AnyKey);
    using var sp = services.BuildServiceProvider();
    var eu = sp.GetRequiredKeyedService<Tenant>("eu");
    var us = sp.GetRequiredKeyedService<Tenant>("us");
    return (eu.Key, us.Key, ReferenceEquals(eu, sp.GetRequiredKeyedService<Tenant>("eu")));
}
```

`[FromKeyedServices]` без аргумента берёт ключ создаваемого сервиса:

```csharp
public sealed class Settings;
public sealed class Handler([FromKeyedServices] Settings settings) { public Settings Settings => settings; }

public static bool InheritKey()
{
    var services = new ServiceCollection();
    services.AddKeyedSingleton<Settings>("a").AddKeyedSingleton<Settings>("b");
    services.AddKeyedSingleton<Handler>("a").AddKeyedSingleton<Handler>("b");
    using var sp = services.BuildServiceProvider();
    // [FromKeyedServices] without an argument takes the key of the service being created.
    return ReferenceEquals(sp.GetRequiredKeyedService<Handler>("b").Settings,
                           sp.GetRequiredKeyedService<Settings>("b"));
}
```

`[FromKeyedServices(null)]` запрашивает обычный, неключевой сервис. Режимы атрибута — `ServiceKeyLookupMode`: `ExplicitKey`, `InheritKey`, `NullKey`.

## Декораторы, фабрики, отложенное создание

### Декоратор

Встроенный контейнер декораторы не поддерживает, но их легко собрать фабрикой:

```csharp
public interface IGreeter { string Greet(string name); }
public sealed class Greeter : IGreeter { public string Greet(string name) => $"Hello, {name}"; }
public sealed class Exclaim(IGreeter inner) : IGreeter { public string Greet(string name) => inner.Greet(name) + "!"; }

public static string Decorator()
{
    var services = new ServiceCollection();
    services.AddTransient<Greeter>();
    services.AddTransient<IGreeter>(p => ActivatorUtilities.CreateInstance<Exclaim>(p, p.GetRequiredService<Greeter>()));
    using var sp = services.BuildServiceProvider();
    return sp.GetRequiredService<IGreeter>().Greet("Ann");
}
```

Готовое расширение `Decorate<TService, TDecorator>` — упражнение 1. Библиотека Scrutor делает то же и сканирует сборки.

### Фабрика вместо `Func<T>`

```csharp
public sealed class Report(string format, TimeProvider time)
{
    public string Title => $"{format} report, {time.GetUtcNow().Year}";
}

public sealed class ReportFactory(IServiceProvider services)
{
    public Report Create(string format) => ActivatorUtilities.CreateInstance<Report>(services, format);
}

public static string Factory()
{
    var services = new ServiceCollection();
    services.AddSingleton(TimeProvider.System).AddTransient<ReportFactory>();
    using var sp = services.BuildServiceProvider();
    return sp.GetRequiredService<ReportFactory>().Create("pdf").Title;
}
```

### Отложенное создание

```csharp
public sealed class Heavy
{
    public static int Created;
    public Heavy() => Interlocked.Increment(ref Created);
}

public static (int Before, int After) LazyDependency()
{
    Heavy.Created = 0;
    var services = new ServiceCollection();
    services.AddSingleton<Heavy>();
    services.AddSingleton(p => new Lazy<Heavy>(p.GetRequiredService<Heavy>));   // Lazy<T> is not built in
    using var sp = services.BuildServiceProvider();
    var lazy = sp.GetRequiredService<Lazy<Heavy>>();
    var before = Heavy.Created;
    _ = lazy.Value;
    return (before, Heavy.Created);
}
```

Результат: `(0, 1)`: тяжёлый объект создаётся только при первом `lazy.Value`. Частая необходимость `Lazy<T>` — признак, что класс делает слишком много.

## Options: порядок настройки

Фабрика Options применяет все `Configure`, `ConfigureAll` и `Bind` **в порядке регистрации**, затем все `PostConfigure`, затем проверки:

```csharp
public static (string Default, string Named) ApplyOrder()
{
    var calls = new List<string>();
    var services = new ServiceCollection();
    services.PostConfigure<MailOptions>(_ => calls.Add("post"));     // runs last although registered first
    services.Configure<MailOptions>(_ => calls.Add("first"));
    services.ConfigureAll<MailOptions>(_ => calls.Add("all"));
    services.Configure<MailOptions>("backup", _ => calls.Add("backup"));
    services.Configure<MailOptions>(_ => calls.Add("second"));
    using var sp = services.BuildServiceProvider();

    _ = sp.GetRequiredService<IOptions<MailOptions>>().Value;
    var def = string.Join(",", calls);
    calls.Clear();
    _ = sp.GetRequiredService<IOptionsMonitor<MailOptions>>().Get("backup");
    return (def, string.Join(",", calls));
}
```

Результат: `("first,all,second,post", "all,backup")`. `PostConfigure`, зарегистрированный первым, всё равно выполнится последним; `ConfigureAll` действует на каждое имя. Библиотеки используют `PostConfigure`, чтобы заполнить значения, которые приложение не задало.

## Проверка настроек

Есть четыре способа, и их можно сочетать:

| Способ | Когда | Особенность |
|---|---|---|
| `ValidateDataAnnotations()` | простые правила на свойствах | отражение в runtime |
| `Validate(o => …, "сообщение")` | одно условие | до пяти зависимостей из контейнера в лямбде |
| `IValidateOptions<T>` | сложные, межполевые правила | класс с внедрением зависимостей, легко тестировать |
| `[OptionsValidator]` | то же, что аннотации, без отражения | генератор кода, годится для AOT |

```csharp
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
```

`[Required]` на `Primary` не проверит поля внутри. Вложенные объекты и элементы коллекций проверяются только с `[ValidateObjectMembers]` и `[ValidateEnumeratedItems]`: в пробном запуске без них объект с пустым `Name` внутри прошёл проверку.

```csharp
public static IReadOnlyList<string> DataAnnotations() => Failures(s => s.AddOptions<ClientOptions>()
    .Configure(o => o.Retries = 100)
    .ValidateDataAnnotations()
    .Validate(o => o.Fallbacks.Count > 0, "At least one fallback is required."));
```

Ошибки собираются все сразу, в `OptionsValidationException.Failures`.

```csharp
[OptionsValidator]                                  // the body is generated at compile time
public sealed partial class ClientOptionsValidator : IValidateOptions<ClientOptions>;

public static IReadOnlyList<string> Generated() => Failures(s =>
{
    s.AddSingleton<IValidateOptions<ClientOptions>, ClientOptionsValidator>();
    s.Configure<ClientOptions>(o => o.Fallbacks.Add(new Endpoint()));
});
```

Генератор создаёт реализацию `Validate` по атрибутам. Регистрируете класс как `IValidateOptions<T>`.

```csharp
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
```

### Асинхронная проверка (.NET 11)

В .NET 11 проверка может быть асинхронной: `Validate(async (o, ct) => …)` и интерфейс `IAsyncValidateOptions<T>`.

```csharp
public static void ValidateAsync(IServiceCollection services, Func<string, CancellationToken, Task<bool>> ping) =>
    services.AddOptions<ClientOptions>()
        .Configure(o => o.Primary.Url = "https://x.y")
        .Validate(async (o, ct) => await ping(o.Primary.Url!, ct), "Primary URL is unreachable.")
        .ValidateOnStart();                          // async validators run only at host startup
```

Асинхронные проверки выполняются **только при запуске хоста**. Обращение к `IOptions<T>.Value` до этого, а также `IOptionsSnapshot` и повторное создание `IOptionsMonitor` после изменения настроек идут синхронно и бросают `OptionsValidationException` с объяснением. Поэтому асинхронную проверку используют вместе с `ValidateOnStart`, а для настроек, меняющихся на лету, — только синхронную. Интерфейс `IStartupValidator` объявлен устаревшим (`SYSLIB0066`) в пользу `IAsyncStartupValidator`.

## Перезагрузка настроек

```csharp
public static (int Options, int Snapshot, int Monitor) Reload()
{
    var store = new CustomProvider.Store();
    store.Set("Port", "1");
    var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new CustomProvider.StoreSource(store)).Build();
    var services = new ServiceCollection().Configure<MailOptions>(config);
    using var sp = services.BuildServiceProvider();

    var options = sp.GetRequiredService<IOptions<MailOptions>>();
    var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();
    _ = options.Value;
    _ = monitor.CurrentValue;

    store.Set("Port", "2");
    using var scope = sp.CreateScope();
    return (options.Value.Port,
            scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<MailOptions>>().Value.Port,
            monitor.CurrentValue.Port);
}
```

Результат: `(1, 2, 2)`: `IOptions` навсегда остался прежним, `IOptionsSnapshot` увидел изменение в новой области, `IOptionsMonitor` — сразу.

```csharp
public static int OnChange()
{
    var store = new CustomProvider.Store();
    var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new CustomProvider.StoreSource(store)).Build();
    using var sp = new ServiceCollection().Configure<MailOptions>(config).BuildServiceProvider();
    var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();

    var seen = 0;
    using var subscription = monitor.OnChange((o, name) => seen = o.Port);   // dispose to unsubscribe
    store.Set("Port", "9");
    return seen;
}
```

Три тонкости, проверенные запуском ([подробнее](expert.ru.md#подвохи)):

1. Запись файла один раз может вызвать `OnChange` **дважды**.
2. Если новое значение не проходит проверку, `OnChange` не вызывается, а обращение к `CurrentValue` бросает исключение.
3. Испорченный JSON не роняет приложение: конфигурация становится пустой, а монитор хранит прежний объект.

## Хост и фоновые сервисы

Порядок вызовов `IHostedLifecycleService` — `Starting`, `Start`, `Started`; остановка идёт в обратном порядке регистрации:

```csharp
public sealed class Trace { public List<string> Events { get; } = []; }

public class Probe(Trace trace, string name) : IHostedLifecycleService
{
    private Task Add(string step) { trace.Events.Add($"{name}.{step}"); return Task.CompletedTask; }
    public Task StartingAsync(CancellationToken ct) => Add("Starting");
    public Task StartAsync(CancellationToken ct) => Add("Start");
    public Task StartedAsync(CancellationToken ct) => Add("Started");
    public Task StoppingAsync(CancellationToken ct) => Add("Stopping");
    public Task StopAsync(CancellationToken ct) => Add("Stop");
    public Task StoppedAsync(CancellationToken ct) => Add("Stopped");
}

public sealed class First(Trace trace) : Probe(trace, "1");
public sealed class Second(Trace trace) : Probe(trace, "2");

public static async Task<IReadOnlyList<string>> LifecycleAsync()
{
    var builder = Host.CreateApplicationBuilder();
    builder.Logging.ClearProviders();
    builder.Services.AddSingleton<Trace>().AddHostedService<First>().AddHostedService<Second>();
    using var host = builder.Build();
    await host.StartAsync();
    await host.StopAsync();
    return host.Services.GetRequiredService<Trace>().Events;
}
```

Результат: `1.Starting 2.Starting 1.Start 2.Start 1.Started 2.Started 2.Stopping 1.Stopping 2.Stop 1.Stop 2.Stopped 1.Stopped`.

| `HostOptions` | По умолчанию (.NET 11) |
|---|---|
| `ShutdownTimeout` | 30 секунд |
| `StartupTimeout` | бесконечно |
| `ServicesStartConcurrently` / `ServicesStopConcurrently` | `false` |
| `BackgroundServiceExceptionBehavior` | `StopHost` |

Исключение из `BackgroundService` останавливает всё приложение:

```csharp
public sealed class Failing : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(20, stoppingToken);
        throw new InvalidOperationException("worker failed");
    }
}

public static async Task<bool> StopsOnFailureAsync()
{
    var builder = Host.CreateApplicationBuilder();
    builder.Logging.ClearProviders();
    builder.Services.AddHostedService<Failing>();
    using var host = builder.Build();
    var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
    var stopping = new TaskCompletionSource();
    using var registration = lifetime.ApplicationStopping.Register(stopping.SetResult);
    await host.StartAsync();
    await stopping.Task.WaitAsync(TimeSpan.FromSeconds(10));
    return true;
}
```

С .NET 10 весь `ExecuteAsync` выполняется в фоновом потоке: синхронный код до первого `await` больше не задерживает запуск остальных сервисов. Если работа должна закончиться до запуска, положите её в `StartAsync` или `StartingAsync`.

## Лучшие практики

- Настройки — через Options с проверкой и `ValidateOnStart`; `IConfiguration` напрямую — только в корне приложения.
- Включайте `ValidateScopes` и `ValidateOnBuild` в тестах и везде, где это допустимо по времени запуска.
- Singleton, которому нужен scoped-сервис, получает `IServiceScopeFactory`, а не сервис.
- Фабрика singleton не должна разрешать scoped-сервисы из `sp`.
- Библиотека регистрирует через `TryAdd*` и даёт метод расширения `AddXxx`.
- Секреты — из окружения, user secrets или хранилища секретов, не из файлов в репозитории.
- Не вызывайте `BuildServiceProvider()` во время регистрации: получится второй, независимый контейнер.

## Частые ошибки

| Ошибка | Последствие | Исправление |
|---|---|---|
| scoped в конструкторе singleton | один экземпляр на всё приложение | `IServiceScopeFactory` |
| транзиентный `IDisposable` из корня | утечка до выхода из приложения | область или `using` на объекте от `ActivatorUtilities` |
| `IOptions<T>` для меняющихся настроек | старое значение | `IOptionsMonitor<T>` |
| `[Required]` на вложенном объекте без `[ValidateObjectMembers]` | внутренние поля не проверяются | добавить атрибут |
| асинхронная проверка без `ValidateOnStart` | `OptionsValidationException` на `.Value` | `ValidateOnStart()` |
| `config["Key"] = …` в расчёте на `OnChange` | уведомление не приходит | `Reload()` или провайдер |
| `AddSingleton(new Service())` с `IDisposable` | не освобождается | регистрировать по типу или освобождать самим |

## Связанные материалы

- Назад: [базовая теория](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Рядом: [13 · DI, конфигурация, логирование](../13-di-config-logging/advanced.ru.md), [ASP.NET Core 14 · Фоновые сервисы](../../../aspnet-core/modules/14-background-services/overview.ru.md), [21 · Архитектура](../21-architecture/overview.ru.md)

## Источники

- [Dependency injection guidelines](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/guidelines)
- [Keyed services](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/service-registration)
- [Options pattern: validation](https://learn.microsoft.com/dotnet/core/extensions/options)
- [Compile-time options validation source generator](https://learn.microsoft.com/dotnet/core/extensions/options-validation-generator)
- [Generic Host](https://learn.microsoft.com/dotnet/core/extensions/generic-host)
- [BackgroundService runs ExecuteAsync on a background thread (.NET 10)](https://learn.microsoft.com/dotnet/core/compatibility/extensions/10.0/backgroundservice-executeasync-task)
