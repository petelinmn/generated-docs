---
title: "Конфигурация, DI и options в вебе: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Конфигурация, DI и options в вебе: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Хост строит один корневой провайдер. Перед конвейером создаётся scope запроса, после ответа он освобождается: для всех scoped и transient объектов, созданных в нём и реализующих `IDisposable`, вызывается `Dispose`. В Development включена проверка scope: получить scoped из корня нельзя.

```mermaid
flowchart TD
    Root[Root provider: singletons] --> S1[Request scope 1] & S2[Request scope 2]
    S1 --> A[Scoped A]
    S2 --> B[Scoped B]
```

## Справочник

| Что | По умолчанию |
|---|---|
| `ValidateScopes`, `ValidateOnBuild` | только в Development |
| порядок источников | appsettings → appsettings.{env} → user secrets (Development) → переменные окружения → аргументы |
| несколько регистраций | `GetService<T>` даёт последнюю, `IEnumerable<T>` — все |
| `TryAdd*` | не заменяет существующую |

Middleware по соглашению создаётся один раз: scoped-сервисы передают в `InvokeAsync`, а не в конструктор.

## Подвохи

### Captive dependency

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Host.UseDefaultServiceProvider(o => o.ValidateScopes = false);
builder.Services.AddScoped<PerRequest>();
builder.Services.AddSingleton<Holder>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Holder holder, PerRequest current) => $"held={holder.Inner.Id} current={current.Id}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class PerRequest { private static int next; public int Id { get; } = Interlocked.Increment(ref next); }
class Holder(PerRequest inner) { public PerRequest Inner => inner; }
```

```text
held=1 current=2
held=1 current=3
```

Singleton навсегда удержал первый экземпляр. С `ValidateScopes = true` (так в Development) это ошибка при построении или первом получении, а не тихий баг.

### Кто освобождает объект

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddScoped<Resource>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Resource r) => "used");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetStringAsync("/");
await Task.Delay(100);
Console.WriteLine("after request");
await app.StopAsync();

class Resource : IDisposable { public void Dispose() => Console.WriteLine("disposed"); }
```

```text
disposed
after request
```

Контейнер сам освобождает то, что создал. Вызывать `Dispose` на полученном сервисе не нужно. Экземпляр, переданный в `AddSingleton(instance)`, контейнер не освобождает.

## Компромиссы и альтернативы

- Встроенный контейнер прост и быстр; сторонние нужны для декораторов и перехвата.
- `IOptions` против прямого объекта настроек: прямой объект проще в тестах, options дают проверку и перезагрузку.
- Для секретов в проде — хранилище секретов, а не файлы.

## Вопросы с собеседований

**1. Три времени жизни?**

<details><summary>Ответ</summary>

Singleton, scoped, transient.

</details>

**2. Что такое scope в веб-приложении?**

<details><summary>Ответ</summary>

Область одного запроса.

</details>

**3. Что такое captive dependency?**

<details><summary>Ответ</summary>

Долгоживущий сервис удерживает короткоживущий.

</details>

**4. Как использовать scoped-сервис в middleware?**

<details><summary>Ответ</summary>

Параметром `InvokeAsync`.

</details>

**5. `IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`?**

<details><summary>Ответ</summary>

Постоянное значение, значение на запрос, значение с уведомлениями.

</details>

**6. Зачем `ValidateOnStart`?**

<details><summary>Ответ</summary>

Узнать о неверных настройках при запуске.

</details>

**7. Что будет при двух регистрациях интерфейса?**

<details><summary>Ответ</summary>

Одиночное получение даёт последнюю, перечисление — обе.

</details>

**8. Почему плох service locator?**

<details><summary>Ответ</summary>

Зависимости скрыты, тестировать труднее.

</details>

**9. Как получить `DbContext` в фоне?**

<details><summary>Ответ</summary>

Создать scope или использовать фабрику.

</details>

**10. Как задать `Shop:Name` переменной окружения?**

<details><summary>Ответ</summary>

`Shop__Name`.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| настройки с проверкой | `AddOptions<T>().BindConfiguration().ValidateOnStart()` |
| выбор реализации | keyed services |
| вне запроса | `CreateAsyncScope` |
| перезагрузка | `IOptionsMonitor<T>` |

## Связанные материалы

- [15 · Интеграционные тесты](../15-integration-testing/overview.ru.md)

## Источники

- [.NET: Service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [.NET: Options pattern](https://learn.microsoft.com/en-us/dotnet/core/extensions/options)
