---
title: "Маршрутизация: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Маршрутизация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Все шаблоны при запуске собираются в конечный автомат (дерево сегментов), поэтому поиск не зависит от порядка регистрации и почти не растёт с числом маршрутов. Кандидаты сравниваются по приоритету: литерал выше параметра с ограничением, тот выше простого параметра, тот выше catch-all.

```mermaid
flowchart LR
    P[Path] --> M[Match segments] --> C[Constraints] --> Mt[HTTP method] --> Pr[Precedence] --> E[Endpoint]
```

## Справочник

### Приоритет сегментов

| Вид | Пример | Приоритет |
|---|---|---|
| литерал | `users` | высший |
| параметр с ограничением | `{id:int}` | выше |
| параметр | `{id}` | ниже |
| catch-all | `{**rest}` | низший |

### Метаданные и методы

`WithName`, `WithTags`, `RequireAuthorization`, `AllowAnonymous`, `RequireHost`, `RequireCors`, `ShortCircuit`, `DisableAntiforgery`, `ExcludeFromDescription`.

`ShortCircuit()` выполняет конечную точку сразу после маршрутизации, минуя остальные middleware; в .NET 11 есть и атрибут `[ShortCircuit]`.

## Подвохи

### Регистр и косая черта в конце

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/Reports/Daily", () => "report");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/reports/daily", "/REPORTS/DAILY/", "/Reports/Daily?x=1" })
    Console.WriteLine($"{path} -> {await http.GetStringAsync(path)}");
await app.StopAsync();
```

```text
/reports/daily -> report
/REPORTS/DAILY/ -> report
/Reports/Daily?x=1 -> report
```

Сопоставление не различает регистр и терпит косую черту в конце. Правило доступа по строке пути на прокси может этого не учитывать.

### Кодированная косая черта

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/u/{name}", (string name) => name);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/u/a%20b"));
Console.WriteLine(await http.GetStringAsync("/u/a%2Fb"));
await app.StopAsync();
```

```text
a b
a%2Fb
```

`%20` декодируется, а `%2F` остаётся как есть: сегмент не должен превращаться в два.

## Компромиссы и альтернативы

- Группы и атрибуты маршрутов решают одну задачу; смешивать их в одном приложении лучше не стоит.
- `ShortCircuit` экономит работу, но пропускает и защиту, стоящую в конвейере.
- Версия в пути проста для клиента и кэшей, версия в заголовке не меняет адреса ресурсов.

## Вопросы с собеседований

**1. Как выбирается конечная точка?**

<details><summary>Ответ</summary>

По совпадению сегментов и ограничений, методу и приоритету шаблонов.

</details>

**2. Важен ли порядок `MapGet`?**

<details><summary>Ответ</summary>

Нет, приоритет определяется шаблонами.

</details>

**3. Что вернёт несовпадение с ограничением?**

<details><summary>Ответ</summary>

`404`, если не подошёл другой маршрут.

</details>

**4. Когда будет `405`?**

<details><summary>Ответ</summary>

Путь совпал, а метод не зарегистрирован.

</details>

**5. Что такое catch-all?**

<details><summary>Ответ</summary>

Параметр, забирающий остаток пути.

</details>

**6. Чем `UseRouting` отличается от выполнения конечных точек?**

<details><summary>Ответ</summary>

Первый только выбирает конечную точку; выполняется она в конце конвейера, и между ними работают CORS и авторизация.

</details>

**7. Как построить ссылку?**

<details><summary>Ответ</summary>

`LinkGenerator` по имени конечной точки.

</details>

**8. Что такое `MapGroup`?**

<details><summary>Ответ</summary>

Общий префикс и соглашения для набора конечных точек.

</details>

**9. Чем опасно `RequireHost` без `AllowedHosts`?**

<details><summary>Ответ</summary>

Заголовок `Host` задаёт клиент; его нужно ограничивать.

</details>

**10. Различает ли маршрутизация регистр?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| необязательный параметр | `{p?}` |
| остаток пути | `{**rest}` |
| общий префикс | `MapGroup` |
| ссылка | `LinkGenerator.GetPathByName` |

## Связанные материалы

- [11 · OpenAPI и версионирование](../11-openapi-and-versioning/overview.ru.md)
- [10 · Авторизация](../10-authorization/overview.ru.md)

## Источники

- [ASP.NET Core: Route template precedence](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0#route-template-precedence)
- [ASP.NET Core: Short-circuit routing](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0#short-circuit-middleware-after-routing)
