---
title: "Справочник DI, Options и Configuration: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, service-lifetime, service-provider, configuration, configuration-providers, options-pattern]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# Справочник DI, Options и Configuration: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [13 · DI, конфигурация, логирование](../13-di-config-logging/basics.ru.md) — идея внедрения зависимостей, хост · **Время:** ~2 ч

[Модуль 13](../13-di-config-logging/overview.ru.md) знакомит с тремя механизмами: DI, конфигурацией и логированием. Здесь собраны **все** инструменты первых трёх: способы регистрации, источники конфигурации, привязка к типам и интерфейсы Options. Логирование в этот справочник не входит. Тонкости и сценарии — в [продвинутой теории](advanced.ru.md), внутреннее устройство и замеры — в [экспертной](expert.ru.md). Примеры лежат в [code/Examples](code/Examples/Ex01_Registration.cs) и проверяются тестами (`dotnet test` в `code/`).

Пакеты: `Microsoft.Extensions.Hosting` тянет DI, конфигурацию и Options; атрибуты проверки настроек — отдельный `Microsoft.Extensions.Options.DataAnnotations`; провайдеры INI, XML и «файл на ключ» — тоже отдельные пакеты.

## Карта инструментов

| Задача | Инструменты |
|---|---|
| Зарегистрировать сервис | `AddSingleton`, `AddScoped`, `AddTransient`, `TryAdd*`, `TryAddEnumerable`, `Replace`, `RemoveAll` |
| Различать реализации | keyed-сервисы: `AddKeyed*`, `[FromKeyedServices]`, `[ServiceKey]`, `KeyedService.AnyKey` |
| Разрешить сервис | конструктор, `GetService`, `GetRequiredService`, `GetServices`, `GetKeyedService` |
| Управлять временем жизни | `CreateScope`, `CreateAsyncScope`, `IServiceScopeFactory` |
| Создать объект вне контейнера | `ActivatorUtilities.CreateInstance`, `CreateFactory`, `GetServiceOrCreateInstance` |
| Прочитать настройки | `IConfiguration`, `GetSection`, `GetValue`, `Get<T>`, `Bind` |
| Источники настроек | JSON, XML, INI, окружение, командная строка, user secrets, память, поток, файл на ключ |
| Типизированные настройки | `AddOptions<T>`, `Bind`, `BindConfiguration`, `Configure`, `PostConfigure` |
| Читать настройки в классе | `IOptions<T>`, `IOptionsSnapshot<T>`, `IOptionsMonitor<T>` |
| Проверять настройки | `ValidateDataAnnotations`, `Validate`, `IValidateOptions<T>`, `[OptionsValidator]`, `ValidateOnStart` |

## Регистрация сервисов

Контейнер строится из списка регистраций (`ServiceCollection`). Каждая говорит: для типа сервиса — что создавать и как долго держать.

```csharp
public interface IClock { DateTimeOffset Now { get; } }
public sealed class SystemClock : IClock { public DateTimeOffset Now => DateTimeOffset.UtcNow; }

public interface IStep { string Name { get; } }
public sealed class Validate : IStep { public string Name => "validate"; }
public sealed class Save : IStep { public string Name => "save"; }

public interface IReader { }
public interface IWriter { }
public sealed class FileStore : IReader, IWriter { }

public interface IRepository<T> { }
public sealed class Repository<T> : IRepository<T> { }
public sealed class AuditedRepository : IRepository<int> { }
```

```csharp
public static ServiceProvider BuildBasic()
{
    var services = new ServiceCollection();
    services.AddSingleton<IClock, SystemClock>();           // one instance per provider
    services.AddScoped<Validate>();                          // one instance per scope
    services.AddTransient<Save>();                           // new instance every time
    services.AddSingleton(TimeProvider.System);              // ready instance, not disposed by the container
    services.AddSingleton<IList<string>>(_ => new List<string>()); // factory
    return services.BuildServiceProvider();
}
```

| Форма | Что делает |
|---|---|
| `AddSingleton<TService, TImpl>()` | контейнер создаёт `TImpl` и освобождает его сам |
| `AddSingleton<T>()` | тип сервиса и реализации совпадают |
| `AddSingleton(instance)` | готовый объект; контейнер его **не** освобождает |
| `AddSingleton<T>(sp => …)` | фабрика: полный контроль над созданием |

### Время жизни

| Время жизни | Экземпляр | Типичное применение |
|---|---|---|
| `Singleton` | один на провайдер | кеши, `HttpClient`-фабрики, `TimeProvider`, настройки |
| `Scoped` | один на область (scope), в веб-приложении — на запрос | контекст базы, единица работы |
| `Transient` | новый при каждом разрешении | лёгкие объекты без состояния |

### Несколько регистраций одного интерфейса

Регистрации накапливаются: один `GetService` получает **последнюю**, а `GetServices` — все в порядке регистрации.

```csharp
public static (string Single, string All) Multiple()
{
    var services = new ServiceCollection();
    services.AddTransient<IStep, Validate>();
    services.AddTransient<IStep, Save>();
    using var sp = services.BuildServiceProvider();

    var single = sp.GetRequiredService<IStep>().Name;                              // last wins
    var all = string.Join(",", sp.GetServices<IStep>().Select(s => s.Name));       // registration order
    return (single, all);
}
```

Результат: `("save", "validate,save")`. Параметр конструктора `IEnumerable<IStep>` получает все реализации — так строят цепочки обработчиков и плагины.

### `TryAdd`, `Replace`, `RemoveAll`

```csharp
public static int TryAddCounts()
{
    var services = new ServiceCollection();
    services.TryAddSingleton<IStep, Validate>();   // added
    services.TryAddSingleton<IStep, Save>();       // ignored: IStep is already registered

    services.TryAddEnumerable(ServiceDescriptor.Singleton<IStep, Validate>()); // same pair: ignored
    services.TryAddEnumerable(ServiceDescriptor.Singleton<IStep, Save>());     // new implementation: added
    return services.Count;
}

public static string ReplaceAndRemove()
{
    var services = new ServiceCollection();
    services.AddSingleton<IStep, Validate>();
    services.Replace(ServiceDescriptor.Singleton<IStep, Save>());
    var name = services.BuildServiceProvider().GetRequiredService<IStep>().Name;
    services.RemoveAll<IStep>();
    return $"{name}, after RemoveAll: {services.Count}";
}
```

`TryAdd` добавляет регистрацию, только если для интерфейса ещё нет ни одной: так библиотека задаёт значение по умолчанию, не перекрывая настройку приложения. `TryAddEnumerable` сравнивает пару «интерфейс + реализация»: так добавляют элементы цепочки без дублей. Для фабрики без типа реализации `TryAddEnumerable` бросает `ArgumentException`: контейнер не может отличить её от другой.

### Открытые обобщения

Одна регистрация `IRepository<>` закрывает все `IRepository<T>`:

```csharp
public static (string ForString, string ForInt, int AllForInt) OpenGeneric()
{
    var services = new ServiceCollection();
    services.AddSingleton(typeof(IRepository<>), typeof(Repository<>));
    services.AddSingleton<IRepository<int>, AuditedRepository>();   // closed registration
    using var sp = services.BuildServiceProvider();

    return (sp.GetRequiredService<IRepository<string>>().GetType().Name,
            sp.GetRequiredService<IRepository<int>>().GetType().Name,
            sp.GetServices<IRepository<int>>().Count());
}
```

Результат: ``("Repository`1", "AuditedRepository", 2)``. Закрытая регистрация `IRepository<int>` выигрывает при одиночном запросе, а `GetServices` возвращает обе.

## Конфигурация

`IConfiguration` — плоский словарь строк с иерархическими ключами: разделитель `:`, регистр не важен. Источники добавляются слоями, и **последний побеждает**.

```csharp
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
```

Результат: `("from-memory", "25", "noreply@x.y")`: значение из памяти перекрыло JSON, хотя ключ записан заглавными.

### Какие источники бывают

| Метод | Откуда | Особенности |
|---|---|---|
| `AddJsonFile`, `AddJsonStream` | JSON | `optional`, `reloadOnChange`; массивы дают ключи `A:0`, `A:1` |
| `AddXmlFile`, `AddIniFile` | XML, INI | отдельные пакеты |
| `AddEnvironmentVariables(prefix)` | окружение | `__` означает `:`; префикс отрезается |
| `AddCommandLine(args, mappings)` | аргументы | `--k=v`, `/k v`, `k=v`; короткие ключи `-v` требуют словаря соответствий |
| `AddUserSecrets<T>()` | секреты разработчика | файл в профиле пользователя, только для разработки |
| `AddKeyPerFile(dir)` | файл на ключ | имя файла — ключ; так монтируют секреты Docker и Kubernetes |
| `AddInMemoryCollection` | словарь | значения по умолчанию и тесты |
| `Add(source)` | свой источник | база, сервис настроек ([экспертная теория](expert.ru.md#свой-провайдер-конфигурации)) |

```csharp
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
```

```csharp
public static (string? Host, string? Port) EnvironmentVariables()
{
    Environment.SetEnvironmentVariable("EXCFG_Mail__Host", "env-host");
    Environment.SetEnvironmentVariable("EXCFG_Mail__Port", "587");
    var config = new ConfigurationBuilder().AddEnvironmentVariables("EXCFG_").Build();  // the prefix is removed
    return (config["Mail:Host"], config["Mail:Port"]);                                   // __ means ':'
}
```

Переменные окружения не позволяют `:` в именах на всех системах, поэтому пишут `Mail__Host`.

### Командная строка

```csharp
public static IReadOnlyList<string> CommandLine()
{
    var mappings = new Dictionary<string, string> { ["-v"] = "Verbose" };
    var config = new ConfigurationBuilder()
        .AddCommandLine(["--Mail:Host=a", "/Port", "25", "-v", "x", "Key=val"], mappings)
        .Build();
    return [.. config.AsEnumerable().Where(p => p.Value is not null).Select(p => $"{p.Key}={p.Value}").Order()];
}
```

Результат: `["Key=val", "Mail:Host=a", "Port=25", "Verbose=x"]`.

### Чтение значений

```csharp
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
```

Отсутствующий ключ — не ошибка: `config["X"]` вернёт `null`, а `GetValue("Missing", 42)` — значение по умолчанию. Неподходящее значение бросает `InvalidOperationException` с путём ключа.

### Привязка к типам

```csharp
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
```

Правила привязки: имена свойств сравниваются без учёта регистра; `[ConfigurationKeyName]` задаёт другое имя ключа; перечисления читаются по имени без учёта регистра; `TimeSpan`, `Uri`, `Guid` разбираются из строки; словарь заполняется из дочерних ключей; список **дополняется**, а не заменяется: `Tags` получится `["default", "a", "b"]`.

## Шаблон Options

Классу нужен не весь словарь настроек, а свой типизированный объект:

```csharp
public sealed class MailOptions
{
    public const string Section = "Mail";
    public string Host { get; set; } = "";
    public int Port { get; set; } = 25;
}

public static (string Host, int Port) Bind()
{
    var config = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Mail:Host"] = "smtp", ["Mail:Port"] = "587" })
        .Build();
    var services = new ServiceCollection();
    services.AddSingleton<IConfiguration>(config);
    services.AddOptions<MailOptions>().BindConfiguration(MailOptions.Section);
    using var sp = services.BuildServiceProvider();
    var o = sp.GetRequiredService<IOptions<MailOptions>>().Value;
    return (o.Host, o.Port);
}
```

`BindConfiguration("Mail")` берёт секцию из `IConfiguration` из контейнера; `Bind(section)` принимает секцию напрямую. Класс получает настройки через один из трёх интерфейсов:

| Интерфейс | Время жизни | Видит изменения | Когда |
|---|---|---|---|
| `IOptions<T>` | singleton | нет | настройки не меняются после старта |
| `IOptionsSnapshot<T>` | scoped | на следующей области | веб-запрос: согласованное значение на весь запрос |
| `IOptionsMonitor<T>` | singleton | да, `CurrentValue` и `OnChange` | долгоживущие сервисы, горячая перезагрузка |

### Именованные настройки

Один тип можно настроить несколько раз под разными именами:

```csharp
public static (string Primary, string Backup, string Unknown) Named()
{
    var services = new ServiceCollection();
    services.Configure<MailOptions>("primary", o => o.Host = "smtp1");
    services.Configure<MailOptions>("backup", o => o.Host = "smtp2");
    using var sp = services.BuildServiceProvider();
    var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();
    return (monitor.Get("primary").Host, monitor.Get("backup").Host, $"'{monitor.Get("typo").Host}'"); // no error
}
```

Результат: `("smtp1", "smtp2", "''")`. Запрос имени, которого никто не настраивал, **не бросает ошибку**, а возвращает объект со значениями по умолчанию.

## Проверка настроек

Неверное значение лучше обнаружить при запуске, а не на первом запросе:

```csharp
public static void ValidateAtStartup(IServiceCollection services) =>
    services.AddOptions<ClientOptions>().ValidateDataAnnotations().ValidateOnStart();
```

Без `ValidateOnStart` проверка случится при первом обращении к `Value`. Подробнее о способах проверки — в [продвинутой теории](advanced.ru.md#проверка-настроек).

## Что выбрать

| Нужно | Возьмите |
|---|---|
| сервис без состояния | `AddTransient` или `AddSingleton`, если он потокобезопасен |
| один объект на запрос | `AddScoped` |
| библиотека задаёт значение по умолчанию | `TryAdd*` |
| несколько реализаций по имени | keyed-сервисы ([продвинутая](advanced.ru.md#keyed-сервисы)) |
| значение из контейнера и строка от вызывающего | `ActivatorUtilities` |
| настройки, которые не меняются | `IOptions<T>` |
| настройки, меняющиеся на лету | `IOptionsMonitor<T>` |
| секреты локально | user secrets, не `appsettings.json` |

## Ошибки новичка

- **Подставлять `IConfiguration` во все классы.** Нет типов, нет проверки, нельзя понять, какие настройки нужны классу. Используйте Options.
- **Scoped-зависимость в singleton.** Сервис «застревает» на всё время приложения ([захваченная зависимость](advanced.ru.md#захваченная-зависимость)).
- **`new` внутри класса вместо параметра конструктора.** Зависимость нельзя подменить в тесте.
- **`GetService<T>()` из бизнес-кода** (service locator): зависимости не видны по конструктору.
- **Ждать, что `IOptions<T>` обновится.** Для этого есть `IOptionsSnapshot` и `IOptionsMonitor`.
- **Опечатка в ключе.** Свойство молча остаётся со значением по умолчанию; включите `ErrorOnUnknownConfiguration` и проверку.
- **Секреты в `appsettings.json` под git.**

## Связанные материалы

- Пререквизиты: [13 · DI, конфигурация, логирование](../13-di-config-logging/basics.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)
- Рядом: [ASP.NET Core 07 · Конфигурация и DI](../../../aspnet-core/modules/07-configuration-and-di/basics.ru.md), [16 · Модульные тесты](../16-testing-unit/basics.ru.md), [application-security 09 · Секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
- Аналог: [Angular 05 · Dependency injection](../../../angular/modules/05-dependency-injection/overview.ru.md)

## Источники

- [Dependency injection in .NET](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)
- [Service registration methods](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/service-registration)
- [Configuration in .NET](https://learn.microsoft.com/dotnet/core/extensions/configuration)
- [Configuration providers](https://learn.microsoft.com/dotnet/core/extensions/configuration-providers)
- [Options pattern in .NET](https://learn.microsoft.com/dotnet/core/extensions/options)
