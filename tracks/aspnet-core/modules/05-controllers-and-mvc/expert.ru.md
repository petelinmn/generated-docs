---
title: "Контроллеры и MVC: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Контроллеры и MVC: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

При запуске MVC находит контроллеры в частях приложения (application parts) и превращает каждое действие в конечную точку. На запрос создаётся контроллер, аргументы заполняются привязкой модели, выполняется цепочка фильтров.

```mermaid
flowchart LR
    A[Authorization] --> R[Resource] --> B[Model binding] --> AF[Action filters] --> M[Action] --> E[Exception filters] --> RF[Result filters] --> W[Response]
```

## Справочник

| Фильтр | Когда выполняется |
|---|---|
| Authorization | первым |
| Resource | вокруг всего остального, до привязки |
| Action | вокруг действия |
| Exception | при исключении в контроллере, действии или привязке |
| Result | вокруг выполнения результата |

Порядок по области: глобальный → контроллер → действие, после действия — обратный. `Order` меняет это.

Что даёт `[ApiController]`: автоматический `400` при невалидной модели, вывод источников параметров, ProblemDetails для кодов ошибок, обязательные атрибутные маршруты.

В .NET 11: `[ShortCircuit]` работает и на действиях, несколько `[ProducesResponseType]` на один статус сохраняются, старые переключатели совместимости MVC удалены.

## Подвохи

### Значимый тип и [Required]

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/pay", new { });
Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
await app.StopAsync();

public record Payment([System.ComponentModel.DataAnnotations.Required] int Amount);

[ApiController]
public class PayController : ControllerBase
{
    [HttpPost("/pay")]
    public string Pay(Payment p) => $"amount={p.Amount}";
}
```

```text
200 amount=0
```

`[Required]` на `int` ничего не проверяет: отсутствующее поле уже стало нулём. Используй `int?` или `required`.

### Исключение в фильтре результата

Фильтры исключений не ловят ошибки из фильтров результата и из записи ответа. Для всего приложения нужен [обработчик на уровне middleware](../08-error-handling/overview.ru.md).

## Компромиссы и альтернативы

- Контроллеры дают развитые соглашения и фильтры, но используют рефлексию: дольше старт, нет Native AOT.
- [Minimal API](../04-minimal-apis/overview.ru.md) проще и быстрее.
- Для страниц без отдельной логики контроллеров есть [Razor Pages](../20-razor-pages/overview.ru.md), для интерактивного интерфейса — [Blazor](../../../blazor/overview.ru.md).

## Вопросы с собеседований

**1. Чем `ControllerBase` отличается от `Controller`?**

<details><summary>Ответ</summary>

`Controller` добавляет поддержку представлений.

</details>

**2. Что даёт `[ApiController]`?**

<details><summary>Ответ</summary>

Автоматический `400`, вывод источников, ProblemDetails, атрибутную маршрутизацию.

</details>

**3. Какое время жизни у контроллера?**

<details><summary>Ответ</summary>

Новый экземпляр на запрос.

</details>

**4. Порядок фильтров?**

<details><summary>Ответ</summary>

Authorization, resource, action, exception, result.

</details>

**5. Фильтр или middleware?**

<details><summary>Ответ</summary>

Фильтр знает действие и его аргументы, middleware — только запрос.

</details>

**6. Что такое `ActionResult<T>`?**

<details><summary>Ответ</summary>

Значение типа `T` или любой результат действия.

</details>

**7. Почему `[Required]` на `int` бесполезен?**

<details><summary>Ответ</summary>

Значение по умолчанию уже есть.

</details>

**8. Где лежат представления?**

<details><summary>Ответ</summary>

`Views/<Контроллер>/` и `Views/Shared/`.

</details>

**9. Поддерживает ли MVC Native AOT?**

<details><summary>Ответ</summary>

Нет.

</details>

**10. Как контроллеры обнаруживаются?**

<details><summary>Ответ</summary>

Через application parts: публичные классы с суффиксом `Controller` или атрибутом.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| API | `AddControllers`, `MapControllers` |
| с HTML | `AddControllersWithViews` |
| общий фильтр | `options.Filters.Add<T>()` |
| `201` | `CreatedAtAction` |

## Связанные материалы

- [10 · Авторизация](../10-authorization/overview.ru.md)
- [20 · Razor Pages](../20-razor-pages/overview.ru.md)

## Источники

- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
- [ASP.NET Core: Native AOT support](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/native-aot?view=aspnetcore-11.0)
