---
title: "Справочник DI, Options и Configuration: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, service-provider, call-site, options-factory, configuration-providers, change-token, source-generator, interview-questions]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# Справочник DI, Options и Configuration: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md), [13 · DI, конфигурация, логирование: экспертная](../13-di-config-logging/expert.ru.md) · **Время:** ~4 ч

Как контейнер разрешает сервисы, как устроены Options и провайдеры конфигурации, что дают генераторы кода; сколько это стоит; справочник API; подвохи с проверенным выводом; code review; вопросы с собеседований. Числа получены на .NET 11.0.1, x64, Windows 11, сборка Release.

## Под капотом

### Разрешение сервиса

`ServiceCollection` — это список `ServiceDescriptor`. `BuildServiceProvider` строит `ServiceProvider`, в котором живёт движок разрешения `DynamicServiceProviderEngine` (проверено отражением).

```mermaid
flowchart LR
  R["GetService(type)"] --> A{"accessor в кеше?"}
  A -- нет --> C["CallSiteFactory: дерево CallSite"]
  C --> W["первый вызов: обход дерева отражением"]
  W --> J["после второго: компиляция в IL в фоне"]
  A -- да --> D["вызвать делегат"]
  J --> D
```

`CallSite` — план создания: конструктор и планы его параметров, фабрика, константа или перечисление. Он строится один раз на сервис и кешируется. Проверено отражением: после первого разрешения в кеше лежит обходчик плана, после второго — заменяется на скомпилированный метод. Поэтому первое разрешение заметно дороже последующих.

На .NET 11 делегат в кэше осмотрен после каждого разрешения: после первого это замыкание `RealizeService` (план обходится рефлексией), после второго — метод, собранный `ILEmitResolverBuilder` (его цель — `ILEmitResolverBuilderRuntimeContext`), и дальше он не меняется. Порог — деталь реализации и может меняться между версиями; там, где динамическая генерация кода недоступна (Native AOT), шаг с IL невозможен.

Зависимости проверяются, когда строится план: цикл `A → B → A` даёт ошибку при первом разрешении, а `ValidateOnBuild` строит все планы заранее. Фабрики `sp => …` проверить нельзя: проверено, что `ValidateOnBuild` пропускает регистрацию с фабрикой, внутри которой сервиса не хватает.

### Открытые обобщения и ограничения

Для открытой регистрации `IRepo<>` с ограничением `where T : struct`:

| Запрос `IRepo<string>` | Результат (проверено) |
|---|---|
| `GetServices` | неподходящая регистрация пропускается |
| `GetService`, регистрация одна | `ArgumentException`: ограничение нарушено |
| `GetService`, последняя регистрация неподходящая | то же исключение, даже если есть подходящая раньше |

### Options изнутри

```mermaid
flowchart LR
  F["OptionsFactory.Create(name)"] --> N["new T()"]
  N --> C["все IConfigureOptions по порядку"]
  C --> P["все IPostConfigureOptions"]
  P --> V["все IValidateOptions"]
  V --> M["IOptionsMonitorCache"]
```

- `IOptions<T>` — singleton (`OptionsManager<T>`) с собственным кешем: значение создаётся один раз.
- `IOptionsSnapshot<T>` — scoped: **каждая область заново** создаёт объект и проходит всю цепочку, включая привязку.
- `IOptionsMonitor<T>` — singleton с общим `IOptionsMonitorCache<T>`; подписан на `IOptionsChangeTokenSource<T>` и при изменении удаляет из кеша нужное имя.
- `IOptionsFactory<T>` создаёт новый объект на каждый вызов; `Options.Create(value)` оборачивает готовый объект — удобно в тестах.

Проверено: `IOptionsMonitorCache<T>.TryRemove(name)` заставляет монитор создать объект заново; мутация `IOptions<T>.Value` видна всем, потому что объект один.

### Свой провайдер конфигурации

`ConfigurationBuilder` хранит источники; `Build` превращает каждый в провайдер и вызывает `Load`. Корень ищет ключ, обходя провайдеры **с конца**. Провайдер — это словарь `Data` и метод `Load`; изменение объявляется вызовом `OnReload`:

```csharp
public sealed class Store
{
    private readonly Dictionary<string, string?> _values = new(StringComparer.OrdinalIgnoreCase);
    public event Action? Changed;
    public IReadOnlyDictionary<string, string?> Values => _values;
    public void Set(string key, string value) { _values[key] = value; Changed?.Invoke(); }
}

public sealed class StoreSource(Store store) : IConfigurationSource
{
    public IConfigurationProvider Build(IConfigurationBuilder builder) => new StoreProvider(store);
}

public sealed class StoreProvider : ConfigurationProvider
{
    private readonly Store _store;

    public StoreProvider(Store store)
    {
        _store = store;
        _store.Changed += () => { Load(); OnReload(); };   // OnReload fires the change token
    }

    public override void Load() => Data = new Dictionary<string, string?>(_store.Values, StringComparer.OrdinalIgnoreCase);
}
```

```csharp
public static (string? First, string? Second, int Changes) Watch()
{
    var store = new Store();
    store.Set("Feature:Color", "red");
    var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new StoreSource(store)).Build();

    var changes = 0;
    using var subscription = ChangeToken.OnChange(config.GetReloadToken, () => changes++);

    var first = config["Feature:Color"];
    store.Set("Feature:Color", "blue");
    return (first, config["Feature:Color"], changes);
}

public static (int AfterSet, int AfterReload) IndexerDoesNotNotify()
{
    var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
    var changes = 0;
    using var subscription = ChangeToken.OnChange(config.GetReloadToken, () => changes++);
    config["Key"] = "value";                 // writes to providers, raises nothing
    var afterSet = changes;
    config.Reload();
    return (afterSet, changes);
}
```

`ChangeToken.OnChange` подписывается на токен и перерегистрируется после каждого срабатывания; освободите результат, чтобы отписаться. Запись через индексатор меняет значение в провайдерах, но не уведомляет никого — проверено.

`ConfigurationManager` (`builder.Configuration` в хосте) — это одновременно `IConfiguration` и `IConfigurationBuilder`: источники можно менять уже после чтения, а их изменение сразу отражается на значениях.

### Источники хоста по умолчанию

Порядок источников `Host.CreateApplicationBuilder` в окружении `Development` (получено перечислением `Sources`, позже — сильнее):

| Порядок | Источник |
|---|---|
| 1 | значения в памяти и переменные `DOTNET_*` |
| 2 | аргументы командной строки (для настроек хоста) |
| 3 | `appsettings.json` |
| 4 | `appsettings.Development.json` |
| 5 | `<приложение>.settings.json` и `<приложение>.settings.Development.json` (.NET 11) |
| 6 | user secrets (если у сборки задан `UserSecretsId`) |
| 7 | переменные окружения без префикса |
| 8 | аргументы командной строки |

Файлы JSON — `optional: true` и `reloadOnChange: true`.

Проверено с заданным `UserSecretsId`: `secrets.json` (`optional: true`, `reloadOnChange: true`) идёт сразу после файлов `<приложение>.settings.*` и перед переменными окружения без префикса.

### Генераторы кода

| Генератор | Включение | Что даёт |
|---|---|---|
| привязка конфигурации | `<EnableConfigurationBindingGenerator>true</EnableConfigurationBindingGenerator>` | `Get<T>`, `Bind`, `Configure` без отражения; нужен для AOT |
| проверка настроек | атрибут `[OptionsValidator]` на классе | `Validate` по атрибутам без отражения |

Генератор привязки перехватывает вызовы на этапе компиляции: код не меняется, а замеры (ниже) показывают ускорение в 8–13 раз.

### Стоимость

Замеры: сотни тысяч — миллионы итераций после прогрева; память — `GC.GetTotalAllocatedBytes(precise: true)`. Числа зависят от машины, смотрите на порядок.

| Операция | Время | Выделено |
|---|---|---|
| `GetService` singleton | 61 нс | 0 |
| `GetService` scoped (внутри области) | 167 нс | 0 |
| `GetService` transient / граф из трёх | 105 / 142 нс | 24 / 88 Б |
| `GetKeyedService` singleton | 56 нс | 0 |
| `IEnumerable<T>` из 10 singleton-ов | 39 нс | 0 |
| `CreateScope` + `Dispose` | 235 нс | 128 Б |
| то же + один scoped | 339 нс | 336 Б |
| `ActivatorUtilities.CreateInstance` / `CreateFactory` | 896 / 245 нс | 88 Б |
| `IOptions<T>.Value` / `IOptionsMonitor<T>.CurrentValue` | ~70 / ~100 нс | 0 |
| `IOptionsSnapshot<T>` (новая область, 3 свойства) | 28 мкс | 3,3 КБ |
| то же с генератором привязки | 3,2 мкс | 2,3 КБ |
| `config["App:Port"]` / `GetValue<int>` | 45 / 340 нс | 0 / 64 Б |
| `GetValue<int>` с генератором | 117 нс | 40 Б |
| `Get<T>()` трёх свойств: без / с генератором | 23 / 1,8 мкс | 2,2 / 1,2 КБ |
| `BuildServiceProvider` на 20 регистраций | 10 мкс | 8 КБ |

Главный вывод: разрешение сервисов почти бесплатно, а дорого — **привязка конфигурации**. `IOptionsSnapshot` привязывает заново в каждой области, то есть на каждом запросе; если настройки не обязаны меняться на лету, берите `IOptions`, а если обязаны — `IOptionsMonitor`, или включайте генератор.

## Справочник

### `IServiceCollection`

| Метод | Назначение |
|---|---|
| `AddSingleton` / `AddScoped` / `AddTransient` | регистрация по типу, фабрике, экземпляру (только singleton) |
| `AddKeyedSingleton` / `…Scoped` / `…Transient` | то же с ключом |
| `TryAdd*`, `TryAddEnumerable`, `Replace`, `RemoveAll`, `RemoveAllKeyed` | управление списком |
| `AddHostedService<T>` | фоновый сервис |
| `AddOptions<T>(name)`, `AddOptionsWithValidateOnStart<T>` | `OptionsBuilder<T>` |
| `Configure<T>`, `ConfigureAll<T>`, `PostConfigure<T>` | настройка Options |
| `ConfigureHttpClientDefaults`, `AddHttpClient` | из пакета `Microsoft.Extensions.Http` |

### `IServiceProvider` и помощники

| Метод | Если сервиса нет |
|---|---|
| `GetService<T>` | `null` |
| `GetRequiredService<T>` | `InvalidOperationException` |
| `GetServices<T>` | пустая последовательность |
| `GetKeyedService<T>(key)` / `GetRequiredKeyedService<T>(key)` | `null` / исключение `No keyed service for type …` |
| `IServiceProviderIsService.IsService(type)` | `false`; `true` для `IServiceProvider`, `IServiceScopeFactory`, `IEnumerable<T>` |

### `ServiceProviderOptions`

| Свойство | По умолчанию | Что делает |
|---|---|---|
| `ValidateScopes` | `false` (`true` в `Development` у хоста) | запрещает scoped из корня |
| `ValidateOnBuild` | `false` (`true` в `Development` у хоста) | строит все планы при сборке |

### `BinderOptions`

| Свойство | По умолчанию | Что делает |
|---|---|---|
| `ErrorOnUnknownConfiguration` | `false` | ошибка на лишний ключ |
| `BindNonPublicProperties` | `false` | привязывать свойства с неоткрытым `set` |

### Исключения

| Ситуация | Исключение |
|---|---|
| неразрешимая зависимость | `InvalidOperationException: Unable to resolve service for type …` |
| то же при `ValidateOnBuild` | `AggregateException` |
| scoped из singleton при проверках | `InvalidOperationException: Cannot consume scoped service …` |
| запрос после освобождения провайдера | `ObjectDisposedException` |
| значение не приводится к типу | `InvalidOperationException: Failed to convert configuration value …` |
| не все параметры `record` есть в конфигурации | `InvalidOperationException: Cannot create instance of type …` |
| проверка настроек не прошла | `OptionsValidationException` (`Failures`) |

## Подвохи

### Списки дополняются, а не заменяются

```csharp
var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Tags:0"] = "x", ["Tags:1"] = "y" }).Build();
var holder = new ListHolder(); config.Bind(holder);
Console.WriteLine(string.Join(",", holder.Tags));   // List<string> Tags = ["default"]
```

Вывод: `default,x,y`. То же для массивов и `IReadOnlyList<string>`. Значение по умолчанию задавайте через `PostConfigure` или пустым списком.

### `record` требует значения для всех параметров

`config.Get<Retry>()` для `record Retry(int Count, TimeSpan Delay)` без ключа `Delay` бросает `Cannot create instance of type 'Retry' because parameter 'Delay' has no matching config`. Свойство класса молча осталось бы значением по умолчанию.

### `OnChange` может прийти дважды

При `reloadOnChange: true` одна запись файла в замере вызвала `OnChange` два раза. Обработчик должен быть идемпотентным или сравнивать значения ([упражнение 6](exercises.ru.md)).

### Неверная перезагрузка

Если обновлённый файл не проходит `Validate`, монитор не вызывает `OnChange`, а следующий `CurrentValue` бросает `OptionsValidationException`. Испорченный JSON (`{ broken`) в замере дал `cfg["Port"] = null`, а монитор сохранил прежнее значение `1`; после исправления файла он получил новое. Приложение в обоих случаях не падает.

### `GetDebugView` печатает секреты

```csharp
Console.WriteLine(config.GetDebugView());                                                        // Password=s3cret
Console.WriteLine(config.GetDebugView(c => c.Key.Contains("Password") ? "***" : c.Value ?? "")); // Password=***
```

Никогда не выводите `GetDebugView` в лог без маскирования.

### `AddKeyPerFile` сохраняет перевод строки

Если файл секрета заканчивается переводом строки, он окажется в значении: `'pw\n'`. Записывайте файл без него или обрезайте значение в `PostConfigure`.

### Забытый `ValidateOnStart`

Без него проверка выполнится при первом обращении к настройкам — возможно, в середине ночи. Асинхронная проверка без запуска хоста не выполняется вообще: `.Value` бросает исключение.

### Опечатка в имени настроек

`monitor.Get("primray")` вернёт объект со значениями по умолчанию без ошибки.

## Чек-лист code review

1. Ни один singleton не получает scoped-сервис — ни конструктором, ни фабрикой.
2. `GetService` не вызывается из бизнес-кода; `BuildServiceProvider` не вызывается при регистрации.
3. Настройки читаются через Options с проверкой и `ValidateOnStart`; `IConfiguration` не раздаётся по классам.
4. Выбран правильный интерфейс: `IOptions`, `IOptionsSnapshot` или `IOptionsMonitor`; `OnChange` идемпотентен и отписывается.
5. Секретов нет в файлах репозитория и в логах.
6. `IDisposable` и `IAsyncDisposable` сервисы не разрешаются из корня как transient.
7. Фоновые сервисы создают области и не роняют процесс из-за разовой ошибки.

### Пример ревью

Задача: сервис отправляет уведомление на адрес из конфигурации и пишет запись в журнал аудита (`AuditLog` — scoped).

```csharp
public class Notifier(IConfiguration config, IServiceProvider services)
{
    private readonly string? _url = config["Notify:Url"];

    public string Send(string message)
    {
        var log = services.GetRequiredService<AuditLog>();
        return $"POST {_url ?? "<null>"} '{message}', audit entries: {log.Add(message)}";
    }
}

// services.AddScoped<AuditLog>(); services.AddSingleton<Notifier>();
```

Замечания ревьюера:

1. **Ключ читается напрямую.** Опечатка `Notify:Ulr` не даёт ошибки: в запуске ушло `POST <null> 'one'`.
2. **Service locator.** Зависимость `AuditLog` не видна в конструкторе.
3. **Scoped из singleton.** `services` — корневой провайдер, и `AuditLog` стал вечным: в двух разных областях счётчик дал `1`, затем `2`.
4. **Нет проверки настроек** и проверок контейнера (`ValidateScopes`).

Исправленный код:

```csharp
public class NotifyOptions { public string Url { get; set; } = ""; }

public class FixedNotifier(IOptionsSnapshot<NotifyOptions> options, AuditLog log)
{
    public string Send(string message) => $"POST {options.Value.Url} '{message}', audit entries: {log.Add(message)}";
}

services.AddOptions<NotifyOptions>()
    .BindConfiguration("Notify", o => o.ErrorOnUnknownConfiguration = true)
    .Validate(o => Uri.IsWellFormedUriString(o.Url, UriKind.Absolute), "Notify:Url must be an absolute URL.")
    .ValidateOnStart();
services.AddScoped<AuditLog>();
services.AddScoped<FixedNotifier>();
```

Проверка: с опечаткой `Ulr` получено `InvalidOperationException` о неизвестном ключе `'Ulr'`; с правильным ключом — `POST https://x.y 'msg1', audit entries: 1` и `… 'msg2', audit entries: 1`: у каждой области свой журнал.

## Компромиссы и альтернативы

| Выбор | За | Против |
|---|---|---|
| Встроенный контейнер | стандарт, быстрый, совместим со всем .NET | нет декораторов, сканирования, свойств |
| Autofac, Lamar | модули, декораторы, внедрение в свойства | зависимость и своя модель освобождения |
| Scrutor поверх встроенного | `Scan` и `Decorate` | неявные регистрации труднее найти |
| Pure DI (ручная композиция) | всё видно компилятору | много кода в корне приложения |
| `IOptions` против статических настроек | подменяется в тестах, есть проверка | лишняя обёртка для констант |
| `IOptionsSnapshot` против `IOptionsMonitor` | согласованное значение на запрос | привязка на каждый запрос |
| Отражение против генераторов | работает без настроек проекта | медленнее и не годится для AOT |

Другие контейнеры подключаются через `IServiceProviderFactory<TBuilder>` (`ConfigureContainer`).

## Вопросы с собеседований

<details>
<summary>1. Чем `Scoped` отличается от `Singleton` и `Transient`?</summary>

`Singleton` — один объект на провайдер, `Scoped` — один на область (в веб-приложении на запрос), `Transient` — новый при каждом разрешении. Освобождаются: singleton с провайдером, остальные с областью, в которой созданы.

</details>

<details>
<summary>2. Что такое захваченная зависимость и как её поймать?</summary>

Singleton получает в конструктор scoped-сервис и держит его всю жизнь приложения. Ловят `ValidateScopes` и `ValidateOnBuild` (включены хостом в `Development`); решение — `IServiceScopeFactory`.

</details>

<details>
<summary>3. Singleton зарегистрирован фабрикой `sp => new X(sp.GetRequiredService&lt;Db&gt;())`, `Db` — scoped. Что будет? (вопрос с подвохом)</summary>

`sp` — корневой провайдер, а `ValidateOnBuild` фабрики не проверяет. С `ValidateScopes` — `Cannot resolve scoped service from root provider` при первом разрешении; без проверок — `Db` молча станет вечным.

</details>

<details>
<summary>4. Что вернёт `GetService`, если интерфейс зарегистрирован дважды?</summary>

Последнюю регистрацию. `GetServices` вернёт обе в порядке регистрации.

</details>

<details>
<summary>5. Чем `TryAdd` отличается от `TryAddEnumerable`?</summary>

`TryAdd` не добавляет, если для интерфейса уже есть любая регистрация. `TryAddEnumerable` сравнивает пару «интерфейс + тип реализации», поэтому добавляет новую реализацию в коллекцию и не дублирует старую.

</details>

<details>
<summary>6. Чем `IOptions`, `IOptionsSnapshot` и `IOptionsMonitor` отличаются?</summary>

`IOptions` — singleton, значение вычислено один раз. `IOptionsSnapshot` — scoped, вычисляется заново в каждой области. `IOptionsMonitor` — singleton с уведомлениями об изменениях и `CurrentValue`.

</details>

<details>
<summary>7. Почему нельзя внедрить `IOptionsSnapshot` в singleton?</summary>

Он scoped: при проверках будет ошибка `Cannot consume scoped service`, без них — одно значение на всю жизнь приложения. Singleton берёт `IOptionsMonitor`.

</details>

<details>
<summary>8. В каком порядке применяются `Configure`, `PostConfigure` и проверки?</summary>

Сначала все `Configure`/`Bind` в порядке регистрации, потом все `PostConfigure`, потом `Validate`.

</details>

<details>
<summary>9. Кто освобождает сервисы и в каком порядке?</summary>

Контейнер освобождает созданное им в порядке, обратном созданию. Переданный готовый экземпляр не освобождается. Транзиентные `IDisposable` он помнит до освобождения своей области.

</details>

<details>
<summary>10. Как настроить порядок источников конфигурации и что побеждает?</summary>

Побеждает добавленный позже. В хосте: `appsettings.json` < `appsettings.{env}.json` < user secrets < переменные окружения < командная строка.

</details>

<details>
<summary>11. Как задать вложенный ключ переменной окружения?</summary>

`Mail__Host` вместо `Mail:Host`: двоеточие в именах переменных не везде разрешено. Для массива — `Tags__0`.

</details>

<details>
<summary>12. Что произойдёт с приложением, если в `BackgroundService` брошено исключение?</summary>

По умолчанию (`BackgroundServiceExceptionBehavior.StopHost`) хост остановится. Обрабатывайте ошибки внутри цикла работы.

</details>

<details>
<summary>13. Как заставить приложение упасть при запуске, если настройки неверны?</summary>

`AddOptions<T>().Bind(…).Validate(…).ValidateOnStart()`: проверка выполняется в `StartAsync` хоста.

</details>

<details>
<summary>14. Что быстрее и почему: `IOptionsSnapshot` или `IOptions`?</summary>

`IOptions`: значение кешируется один раз. `IOptionsSnapshot` привязывает конфигурацию заново в каждой области — в замере 28 мкс против десятков наносекунд (3,2 мкс с генератором).

</details>

<details>
<summary>15. Нужен ли `IDisposable`-сервису `using`, если его дал контейнер? (вопрос с подвохом)</summary>

Нет: освобождает контейнер. `using` на сервисе из DI может освободить объект, которым пользуются другие (например, singleton). Исключение — объекты от `ActivatorUtilities.CreateInstance` и `new`: их освобождает вызывающий.

</details>

<details>
<summary>16. Что такое keyed-сервисы?</summary>

Несколько реализаций одного интерфейса под ключами; запрашиваются `GetRequiredKeyedService` или атрибутом `[FromKeyedServices]`. Обычный `GetService` их не видит.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| регистрация по умолчанию в библиотеке | `services.TryAddSingleton<IFoo, Foo>()` |
| все реализации | параметр `IEnumerable<IFoo>` |
| имя вместо типа | `AddKeyedScoped<IFoo, Foo>("a")` |
| scoped внутри singleton | `IServiceScopeFactory.CreateAsyncScope()` |
| аргумент от вызывающего + зависимости | `ActivatorUtilities.CreateFactory<T>([typeof(string)])` |
| настройки с проверкой при старте | `AddOptions<T>().BindConfiguration("X").ValidateDataAnnotations().ValidateOnStart()` |
| горячая перезагрузка | `IOptionsMonitor<T>.CurrentValue` |
| поймать опечатку | `o.ErrorOnUnknownConfiguration = true` |
| без отражения | `EnableConfigurationBindingGenerator` + `[OptionsValidator]` |

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md)
- Самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md)
- Рядом: [13 · DI, конфигурация, логирование](../13-di-config-logging/expert.ru.md), [20 · Reflection и source generators](../20-reflection-and-source-generators/overview.ru.md), [19 · Производительность](../19-performance/expert.ru.md), [ASP.NET Core 07](../../../aspnet-core/modules/07-configuration-and-di/expert.ru.md)

## Источники

- [Dependency injection in .NET](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)
- [DynamicServiceProviderEngine, исходный код](https://source.dot.net/Microsoft.Extensions.DependencyInjection/ServiceLookup/DynamicServiceProviderEngine.cs.html)
- [Options pattern in .NET](https://learn.microsoft.com/dotnet/core/extensions/options)
- [Implement a custom configuration provider](https://learn.microsoft.com/dotnet/core/extensions/custom-configuration-provider)
- [Configuration source generator](https://learn.microsoft.com/dotnet/core/extensions/configuration-generator)
- [Compile-time options validation source generator](https://learn.microsoft.com/dotnet/core/extensions/options-validation-generator)
- [Detect changes with change tokens](https://learn.microsoft.com/dotnet/core/extensions/primitives#change-notifications)
