---
title: "03 · API заказов и права доступа"
lang: ru
track: aspnet-core
kind: code-review
doc: task
slug: 03-orders-api
part: 3
tags: [code-review]
versions: ".NET 11, xUnit v3"
status: draft
updated: 2026-12-16
---


# 03 · API заказов и права доступа 🔴

🌐 **Русский** · [English](03-orders-api.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

API заказов. Аутентификация настроена в приложении. Требования:

- Все конечные точки требуют аутентифицированного пользователя (`401` без него).
- Пользователь видит в списке только свои заказы; чужой заказ по идентификатору — `404` (не `403`, чтобы не раскрывать существование). Роль `Admin` видит все заказы.
- `DELETE /orders/{id}` — только `Admin` (`403` для остальных), успех — `204`.

## Код

`OrdersApi.cs`:

```csharp
using System.Security.Claims;

namespace Review.Orders;

public sealed record Order(int Id, string Owner, decimal Total);

public sealed class OrderStore(IEnumerable<Order> orders)
{
    private readonly List<Order> _orders = orders.ToList();

    public IReadOnlyList<Order> All() => _orders;

    public Order? Find(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public bool Remove(int id) => _orders.RemoveAll(o => o.Id == id) > 0;
}

public static class OrdersApi
{
    public static IEndpointRouteBuilder MapOrders(this IEndpointRouteBuilder app, OrderStore store)
    {
        var group = app.MapGroup("/orders");

        group.MapGet("/", () => store.All());

        group.MapGet("/{id:int}", (int id) =>
            store.Find(id) is { } order ? Results.Ok(order) : Results.NotFound())
            .RequireAuthorization();

        group.MapDelete("/{id:int}", (int id, ClaimsPrincipal user) =>
            user.IsInRole("admin") && store.Remove(id) ? Results.NoContent() : Results.Forbid());

        return app;
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 3 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 24 · блокер · список без аутентификации и без фильтра по владельцу**

Этой точке забыли `RequireAuthorization()`, поэтому её видит кто угодно, и она отдаёт заказы **всех** пользователей. Требовать авторизацию надёжнее на группе (`MapGroup(...).RequireAuthorization()`): тогда новая точка не окажется открытой по забывчивости. Список фильтруется по владельцу.

**Комментарий к PR:** «Блокер: открыт всем и отдаёт всё»

</details>

<details><summary>Проблема 2</summary>

**Строка 27 · блокер · доступ к чужому заказу по идентификатору**

Аутентификации достаточно, чтобы прочитать любой заказ: идентификаторы перебираются подряд (IDOR — небезопасная прямая ссылка на объект). Проверяй владельца (или роль `Admin`) на каждом обращении к объекту и отвечай `404` для чужого.

**Комментарий к PR:** «Блокер: IDOR, нет проверки владельца»

</details>

<details><summary>Проблема 3</summary>

**Строка 30 · важно · авторизация внутри обработчика**

Точка удаления не требует аутентификации и сама решает, что ответить. Аноним получает `403`, а не `401`, и ошибки вида «нет такого заказа» неотличимы от «нет прав». Авторизация должна быть объявлена на конечной точке (политика), а обработчик отвечает только за бизнес-результат.

**Комментарий к PR:** «Политика на эндпоинте вместо проверки в коде»

</details>

<details><summary>Проблема 4</summary>

**Строка 31 · блокер · название роли не совпадает**

Роль называется `Admin`, а сравнение с `"admin"` чувствительно к регистру: администратор не может ничего удалить. Строка роли должна быть константой, общей для всех проверок. Проверку роли лучше выразить политикой: `RequireAuthorization(p => p.RequireRole(...))`.

**Комментарий к PR:** «Блокер: роль `Admin` не распознаётся»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 9.** Копия списка в конструкторе защищает хранилище от изменений снаружи. Потокобезопасность списка здесь сознательно вынесена за рамки: настоящее хранилище — база.

</details>

<details><summary>Замечания вне счёта</summary>

Проверка владельца в обработчике легко забывается; надёжнее делать её в запросе к данным (`WHERE Owner = @user`) или в политике с ресурсной авторизацией (`IAuthorizationService`).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/OrdersApi.cs](code/Fixed/OrdersApi.cs), [code/Tests/OrdersApiTests.cs](code/Tests/OrdersApiTests.cs).

```bash
cd tracks/aspnet-core/code-review/code
dotnet test --filter "FullyQualifiedName~OrdersApiTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Авторизация](../modules/10-authorization/overview.ru.md)
- [Аутентификация](../modules/09-authentication/overview.ru.md)
- [Minimal API](../modules/04-minimal-apis/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased)
- [OWASP: Broken Access Control](https://owasp.org/Top10/A01_2021-Broken_Access_Control/)

</details>
