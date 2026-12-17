---
title: "01 · API каталога товаров"
lang: ru
track: aspnet-core
kind: code-review
doc: task
slug: 01-catalog-api
part: 1
tags: [code-review]
versions: ".NET 11, xUnit v3"
status: draft
updated: 2026-12-16
---


# 01 · API каталога товаров 🟢

🌐 **Русский** · [English](01-catalog-api.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Minimal API каталога. Требования:

- `GET /products/{id}`: товар или `404`.
- `GET /products?maxPrice=10`: товары не дороже `maxPrice`; без параметра — все товары.
- `POST /products` с `{ "name": "...", "price": 1.5 }`: название непустое и не длиннее 50 символов, цена больше нуля. Успех — `201` с заголовком `Location` и созданным товаром. Ошибка — `400` с описанием ошибок по полям.

## Код

`CatalogApi.cs`:

```csharp
namespace Review.Catalog;

public sealed record Product(int Id, string Name, decimal Price);

public sealed record NewProduct(string Name, decimal Price);

public static class CatalogApi
{
    public static IEndpointRouteBuilder MapCatalog(this IEndpointRouteBuilder app)
    {
        var products = new List<Product>();

        app.MapGet("/products/{id:int}", (int id) =>
            Results.Ok(products.FirstOrDefault(p => p.Id == id)));

        app.MapGet("/products", (decimal? maxPrice) =>
            products.Where(p => p.Price <= maxPrice));

        app.MapPost("/products", (NewProduct input) =>
        {
            var product = new Product(products.Count + 1, input.Name, input.Price);
            products.Add(product);
            return Results.Ok(product);
        });

        return app;
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 14 · важно · отсутствующий товар отдаётся как `200`**

`FirstOrDefault` вернёт `null`, а `Results.Ok(null)` — это `200` с пустым телом. Клиент не отличит «нет такого» от «есть». Проверь результат и верни `Results.NotFound()`.

**Комментарий к PR:** «Для отсутствующего товара нужен `404`»

</details>

<details><summary>Проблема 2</summary>

**Строка 17 · блокер · сравнение с `null` даёт пустой список**

Для `decimal?` оператор `<=` с `null` возвращает `false`: без параметра `maxPrice` не проходит ни один товар. Фильтр должен быть необязательным: `maxPrice is null || p.Price <= maxPrice`.

**Комментарий к PR:** «Блокер: без `maxPrice` каталог пуст»

</details>

<details><summary>Проблема 3</summary>

**Строка 21 · важно · нет проверки входных данных**

Пустое и слишком длинное название, `null` (поле отсутствует в JSON) и отрицательная цена попадают в каталог. Нужна проверка и ответ `400` через `Results.ValidationProblem`.

**Комментарий к PR:** «Валидация входа и `400`»

</details>

<details><summary>Проблема 4</summary>

**Строка 23 · важно · создание отвечает `200` без `Location`**

Для созданного ресурса нужен `201 Created` и адрес нового ресурса: `Results.Created($"/products/{id}", product)`.

**Комментарий к PR:** «`201` и `Location`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 13.** Ограничение маршрута `:int` верно: запрос `/products/abc` не совпадёт с маршрутом и получит `404` без кода в обработчике.

</details>

<details><summary>Замечания вне счёта</summary>

`List<Product>` изменяется из параллельных запросов — в настоящем сервисе нужен потокобезопасный или внешний репозиторий. Идентификатор `Count + 1` тоже ненадёжен. В исправленной версии это решено `ConcurrentDictionary` и `Interlocked`, но настоящее хранилище — база.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/CatalogApi.cs](code/Fixed/CatalogApi.cs), [code/Tests/CatalogApiTests.cs](code/Tests/CatalogApiTests.cs).

```bash
cd tracks/aspnet-core/code-review/code
dotnet test --filter "FullyQualifiedName~CatalogApiTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Minimal API](../modules/04-minimal-apis/overview.ru.md)
- [Привязка и валидация](../modules/06-binding-and-validation/overview.ru.md)
- [Маршрутизация](../modules/03-routing/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Minimal APIs: responses](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses)
- [TypedResults and Results](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.results)
- [Validation in minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding#validation)

</details>
