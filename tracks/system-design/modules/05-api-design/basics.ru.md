---
title: "Проектирование API: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 05-api-design
part: 1
tags: [api-design, rest, grpc, idempotency, pagination, etag, problem-details]
versions: ".NET 11, C# 15, ASP.NET Core 11 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Проектирование API: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Хранение данных](../04-data-storage/basics.ru.md), HTTP, Minimal API · **Время:** ~2 ч

## О чём этот модуль

Данные мессенджера из [модуля 04](../04-data-storage/basics.ru.md) надёжно хранятся, но пользоваться ими клиентам и другим сервисам предстоит через **API** — программный интерфейс: набор операций, которые сервис обещает выполнять. Клиентские приложения нельзя обновить одновременно с сервером: старые версии мобильного приложения будут работать годами. Значит, всё, что вы опубликовали, придётся поддерживать, а всё, что не продумали (повторы запросов, огромные списки), всплывёт под нагрузкой.

Модуль отвечает на вопросы:

1. **В каком стиле строить API** и как называть ресурсы, методы и коды ответов.
2. **Как сделать повтор запроса безопасным** (идемпотентность) и как не потерять чужое изменение (ETag).
3. **Как отдавать большие списки** и сообщать об ошибках единообразно.

После модуля можно спроектировать и запустить небольшой API заказов, который выдерживает повторные запросы, конфликты изменений и рост списков. Следующий шаг — [репликация и партиционирование](../06-replication-and-partitioning/basics.ru.md): как масштабировать само хранилище.

## Стили API

Аналогия: API — это меню ресторана. Клиент заказывает по названию блюда и не знает, как устроена кухня; а ресторан не может внезапно поменять названия блюд, не смутив постоянных гостей. Хорошее меню понятно, стабильно и честно говорит, что делать, если блюда нет.

| | REST поверх HTTP | gRPC |
|---|---|---|
| Контракт | OpenAPI (по желанию) | файл `.proto` (обязателен) |
| Формат | обычно JSON, читается человеком | Protocol Buffers, компактный двоичный |
| Потоки | ограниченно | клиентские, серверные, двунаправленные |
| Из браузера | напрямую | нужен gRPC-Web или шлюз |
| Обычно | публичные API, мобильные клиенты | вызовы между своими сервисами |

В REST (representational state transfer) данные — это **ресурсы**, у каждого свой адрес; операция задаётся методом HTTP. Подробности gRPC — в [отдельном треке](../../../grpc-and-protobuf/overview.ru.md); здесь разбирается REST, потому что именно на нём возникают задачи идемпотентности, пагинации и кодов ответов.

## Ресурсы, методы и коды

Ресурсы называют существительными во множественном числе (`/orders/1`, `/chats/7/messages`), а действие задаёт метод:

| Метод | Смысл | Безопасный | Идемпотентный |
|---|---|---|---|
| GET | прочитать | да | да |
| PUT | заменить целиком | нет | да |
| DELETE | удалить | нет | да |
| POST | создать или выполнить действие | нет | нет |
| PATCH | изменить частично | нет | нет |

**Безопасный** метод не меняет состояние сервера; **идемпотентный** можно повторить — результат такой же, как после одного вызова. По RFC 9110 безопасны GET, HEAD, OPTIONS и TRACE; идемпотентны они же, а также PUT и DELETE. POST и PATCH такими не объявлены. Именно поэтому повторить POST «на всякий случай» опасно.

| Код | Когда |
|---|---|
| 200 / 201 | успех / создан ресурс (в заголовке `Location` его адрес) |
| 202 | принято, но ещё не выполнено |
| 400 | некорректный запрос |
| 404 | нет такого ресурса |
| 409 | конфликт с текущим состоянием |
| 412 / 428 | условие не выполнено / условие обязательно |
| 422 | запрос понятен, но не может быть обработан |
| 429 | слишком много запросов |

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект и подключите ASP.NET Core:

```bash
dotnet new console -o api
cd api
```

В `api.csproj` добавьте внутрь `<Project>`:

```xml
<ItemGroup>
  <FrameworkReference Include="Microsoft.AspNetCore.App" />
</ItemGroup>
```

Файлы `Ex01_Idempotency.cs`, `Ex02_Pagination.cs` и `Ex03_OrdersApi.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты к ним — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям; в конце файла нужна функция `Show`, которая печатает ответы, — она приведена в начале.

## Идемпотентность

Клиент отправил POST «создать заказ», и ответ потерялся по пути (обрыв мобильной сети). Что делать? Не повторить — вдруг заказа нет. Повторить — вдруг будет второй. Решение: клиент присылает уникальный ключ в заголовке `Idempotency-Key`; сервер запоминает результат по этому ключу и при повторе **возвращает тот же ответ**, не выполняя действие снова.

Файл `Ex01_Idempotency.cs`:

```csharp
// Example: idempotency keys: execute once, replay the stored result.
// Module: system-design/05-api-design (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Idempotency"
using System.Collections.Concurrent;

namespace ApiDesign.Examples;

public enum IdempotencyOutcome { Executed, Replayed, InProgress, KeyReused }

// Per process and without expiry. In production the record lives in the database,
// is written in the same transaction as the effect and is removed after a retention period.
public sealed class IdempotencyStore<TResult>
{
    private sealed record Entry(string Fingerprint, bool Done, TResult? Result);

    private readonly ConcurrentDictionary<string, Entry> _entries = new();

    public async Task<(IdempotencyOutcome Outcome, TResult? Result)> RunAsync(
        string key, string fingerprint, Func<Task<TResult>> action)
    {
        var pending = new Entry(fingerprint, Done: false, default);

        // TryAdd is the atomic claim: only one caller gets to run the action.
        while (!_entries.TryAdd(key, pending))
        {
            if (!_entries.TryGetValue(key, out Entry? existing)) continue;
            if (existing.Fingerprint != fingerprint) return (IdempotencyOutcome.KeyReused, default);
            return existing.Done
                ? (IdempotencyOutcome.Replayed, existing.Result)
                : (IdempotencyOutcome.InProgress, default);
        }

        try
        {
            TResult result = await action();
            _entries[key] = pending with { Done = true, Result = result };
            return (IdempotencyOutcome.Executed, result);
        }
        catch
        {
            _entries.TryRemove(key, out _); // let the client retry a failed attempt
            throw;
        }
    }
}
```

`RunAsync` принимает ключ, «отпечаток» запроса (по нему узнают, что тот же ключ пришёл с другим телом) и само действие. Первый вызов с новым ключом записывает пометку «выполняется» атомарно (`TryAdd`) и запускает действие. Повтор после завершения получает сохранённый результат (`Replayed`); повтор во время выполнения — `InProgress`; тот же ключ с другим телом — `KeyReused`. Если действие упало, ключ освобождается, чтобы клиент мог повторить. В рабочей системе запись хранят в базе в одной транзакции с самим действием; здесь для наглядности — словарь в памяти.

Файл `Ex03_OrdersApi.cs` встраивает это в API заказов и добавляет защиту от потерянных обновлений:

```csharp
// Example: a Minimal API with Idempotency-Key, ETag, If-Match and problem details.
// Module: system-design/05-api-design (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~OrdersApi"
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ApiDesign.Examples;

public sealed record NewOrder(string Item, int Quantity);
public sealed record OrderDto(int Id, string Item, int Quantity, int Version);

public static class OrdersApi
{
    private static string ETag(OrderDto order) => $"\"{order.Version}\"";

    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0"); // port 0: the OS picks a free port
        var app = builder.Build();

        var orders = new ConcurrentDictionary<int, OrderDto>();
        var idempotency = new IdempotencyStore<OrderDto>();
        int lastId = 0;

        app.MapPost("/orders", async (NewOrder body, HttpContext http) =>
        {
            string? key = http.Request.Headers["Idempotency-Key"];
            if (string.IsNullOrEmpty(key))
                return Results.Problem("Idempotency-Key header is required.", statusCode: 400);

            // A record's ToString covers every property, which is enough as a fingerprint here.
            var (outcome, order) = await idempotency.RunAsync(key, body.ToString(), () =>
            {
                int id = Interlocked.Increment(ref lastId);
                var created = new OrderDto(id, body.Item, body.Quantity, Version: 1);
                orders[id] = created;
                return Task.FromResult(created);
            });

            return outcome switch
            {
                IdempotencyOutcome.KeyReused => Results.Problem("The key was used with another payload.", statusCode: 422),
                IdempotencyOutcome.InProgress => Results.Problem("The original request is still running.", statusCode: 409),
                _ => Results.Created($"/orders/{order!.Id}", order),
            };
        });

        app.MapGet("/orders/{id:int}", (int id, HttpContext http) =>
        {
            if (!orders.TryGetValue(id, out OrderDto? order)) return Results.NotFound();
            http.Response.Headers.ETag = ETag(order);
            return Results.Ok(order);
        });

        app.MapPut("/orders/{id:int}", (int id, NewOrder body, HttpContext http) =>
        {
            if (!orders.TryGetValue(id, out OrderDto? current)) return Results.NotFound();

            string? ifMatch = http.Request.Headers.IfMatch;
            if (string.IsNullOrEmpty(ifMatch)) return Results.Problem("If-Match is required.", statusCode: 428);

            var updated = new OrderDto(id, body.Item, body.Quantity, current.Version + 1);

            // TryUpdate makes check-and-write one atomic step.
            if (ifMatch != ETag(current) || !orders.TryUpdate(id, updated, current))
                return Results.Problem("The order has changed.", statusCode: 412);

            http.Response.Headers.ETag = ETag(updated);
            return Results.Ok(updated);
        });

        await app.StartAsync();
        string address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
```

Начало `Program.cs`:

```csharp
using System.Net.Http.Json;
using ApiDesign.Examples;

var (app, address) = await OrdersApi.StartAsync();
await using var server = app;
using var client = new HttpClient { BaseAddress = address };

static async Task Show(string label, HttpResponseMessage r)
{
    string body = await r.Content.ReadAsStringAsync();
    Console.WriteLine($"{label}: {(int)r.StatusCode} {r.Content.Headers.ContentType?.MediaType} etag={r.Headers.ETag} {body}");
}

HttpRequestMessage Post(NewOrder order, string? key)
{
    var request = new HttpRequestMessage(HttpMethod.Post, "/orders") { Content = JsonContent.Create(order) };
    if (key is not null) request.Headers.Add("Idempotency-Key", key);
    return request;
}

// 1. Idempotent creation: a retry with the same key returns the same order.
await Show("POST key=k1", await client.SendAsync(Post(new("book", 2), "k1")));
await Show("POST key=k1 (retry)", await client.SendAsync(Post(new("book", 2), "k1")));
await Show("POST key=k1 other body", await client.SendAsync(Post(new("pen", 9), "k1")));
await Show("POST without key", await client.SendAsync(Post(new("book", 2), null)));
```

```text
POST key=k1: 201 application/json etag= {"id":1,"item":"book","quantity":2,"version":1}
POST key=k1 (retry): 201 application/json etag= {"id":1,"item":"book","quantity":2,"version":1}
POST key=k1 other body: 422 application/problem+json etag= {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"Unprocessable Entity","status":422,"detail":"The key was used with another payload."}
POST without key: 400 application/problem+json etag= {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"Bad Request","status":400,"detail":"Idempotency-Key header is required."}
```

Разбор:

- Первый и второй запросы с ключом `k1` вернули **один и тот же** заказ с `id` 1: повтор не создал второй заказ.
- Тот же ключ с другим телом (`pen` вместо `book`) — `422`: ключ нельзя использовать повторно для другого запроса.
- Без ключа — `400`: сервер требует заголовок, чтобы клиент не мог случайно «забыть» защиту.
- Ошибки пришли как `application/problem+json` с полями `title`, `status`, `detail`: так устроен формат RFC 9457 (раздел об ошибках ниже).

Коды `409` и `422` для ключа соответствуют проекту стандарта IETF для заголовка `Idempotency-Key`; это черновик, а не RFC, и подробности могут измениться.

## Оптимистичная конкурентность: ETag и If-Match

Два клиента открыли заказ, оба правят его и сохраняют. Без защиты последний записавший молча затирает изменения первого («потерянное обновление»). Решение без блокировок: сервер отдаёт с ресурсом метку версии — **ETag**, а клиент при изменении присылает её в заголовке `If-Match`; если версия на сервере уже другая, изменение отклоняется кодом `412`.

Продолжение `Program.cs`:

```csharp
// 2. Optimistic concurrency with ETag and If-Match.
await Show("GET /orders/1", await client.GetAsync("/orders/1"));
HttpRequestMessage Put(string? ifMatch)
{
    var request = new HttpRequestMessage(HttpMethod.Put, "/orders/1") { Content = JsonContent.Create(new NewOrder("book", 5)) };
    if (ifMatch is not null) request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
    return request;
}
await Show("PUT without If-Match", await client.SendAsync(Put(null)));
await Show("PUT If-Match \"1\"", await client.SendAsync(Put("\"1\"")));
await Show("PUT If-Match \"1\" again", await client.SendAsync(Put("\"1\"")));
await Show("GET missing", await client.GetAsync("/orders/99"));
```

```text
GET /orders/1: 200 application/json etag="1" {"id":1,"item":"book","quantity":2,"version":1}
PUT without If-Match: 428 application/problem+json etag= {"title":"Precondition Required","status":428,"detail":"If-Match is required."}
PUT If-Match "1": 200 application/json etag="2" {"id":1,"item":"book","quantity":5,"version":2}
PUT If-Match "1" again: 412 application/problem+json etag= {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.13","title":"Precondition Failed","status":412,"detail":"The order has changed."}
GET missing: 404  etag= 
```

Разбор:

- `GET` вернул заказ и `etag="1"` — версию, которую клиент запомнит.
- `PUT` без `If-Match` — `428` (условие обязательно): сервер не позволяет менять вслепую.
- `PUT` с `"1"` прошёл, версия стала `"2"`, а новый ETag вернулся в ответе.
- Повторный `PUT` со старой версией `"1"` — `412`: заказ уже изменён, клиент должен перечитать его и решить, как объединить правки.
- Проверка и запись выполняются одним атомарным шагом (`TryUpdate`): без этого два запроса одновременно могли бы пройти проверку.

## Пагинация

Список сообщений чата нельзя отдавать целиком: клиенту нужна страница. Первое, что приходит в голову, — смещение (offset): «пропустить 2, взять 2». Но если между запросами страниц в начало списка добавилась запись, смещение «съезжает», и одна и та же строка попадает на две страницы. Надёжнее курсор (keyset): «взять 2 записи старше последней увиденной».

Файл `Ex02_Pagination.cs`:

```csharp
// Example: offset pagination drifts under inserts, keyset pagination does not.
// Module: system-design/05-api-design (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Pagination"
using System.Buffers.Text;
using System.Globalization;
using System.Text;

namespace ApiDesign.Examples;

public sealed record Post(long Id, string Title);

public static class Pagination
{
    // Newest first.
    public static IReadOnlyList<Post> ByOffset(IEnumerable<Post> posts, int offset, int size) =>
        [.. posts.OrderByDescending(p => p.Id).Skip(offset).Take(size)];

    public static (IReadOnlyList<Post> Items, string? NextCursor) AfterCursor(
        IEnumerable<Post> posts, string? cursor, int size)
    {
        long before = cursor is null ? long.MaxValue : Decode(cursor);

        // One extra row tells whether there is a next page without a COUNT.
        List<Post> page = [.. posts.Where(p => p.Id < before).OrderByDescending(p => p.Id).Take(size + 1)];

        bool hasMore = page.Count > size;
        if (hasMore) page.RemoveAt(size);
        return (page, hasMore ? Encode(page[^1].Id) : null);
    }

    // Opaque to clients, so the server can change what it holds. Not signed: validate it.
    public static string Encode(long id) =>
        Base64Url.EncodeToString(Encoding.UTF8.GetBytes(id.ToString(CultureInfo.InvariantCulture)));

    public static long Decode(string cursor) =>
        long.Parse(Encoding.UTF8.GetString(Base64Url.DecodeFromChars(cursor)), CultureInfo.InvariantCulture);
}
```

`AfterCursor` читает на одну запись больше размера страницы: наличие лишней записи говорит, что следующая страница есть, а отдельный подсчёт всех строк не нужен. Курсор — закодированный идентификатор последней записи; для клиента он непрозрачен, поэтому сервер может позже изменить его содержимое. Конец `Program.cs`:

```csharp
// 3. Pagination: offset repeats a row after an insert, keyset does not.
List<Post> posts = [.. Enumerable.Range(1, 4).Select(i => new Post(i, $"#{i}"))];
var first = Pagination.ByOffset(posts, 0, 2);
posts.Add(new Post(5, "new"));
var second = Pagination.ByOffset(posts, 2, 2);
Console.WriteLine("offset page 1: " + string.Join(",", first.Select(p => p.Id)));
Console.WriteLine("offset page 2: " + string.Join(",", second.Select(p => p.Id)) + "  (3 again)");

posts = [.. Enumerable.Range(1, 4).Select(i => new Post(i, $"#{i}"))];
var (k1, cursor) = Pagination.AfterCursor(posts, null, 2);
posts.Add(new Post(5, "new"));
var (k2, next) = Pagination.AfterCursor(posts, cursor, 2);
Console.WriteLine("keyset page 1: " + string.Join(",", k1.Select(p => p.Id)) + $" cursor={cursor}");
Console.WriteLine("keyset page 2: " + string.Join(",", k2.Select(p => p.Id)) + $" next={next ?? "null"}");
```

```text
offset page 1: 4,3
offset page 2: 3,2  (3 again)
keyset page 1: 4,3 cursor=Mw
keyset page 2: 2,1 next=null
```

Разбор: пока клиент читал первую страницу (сообщения 4 и 3), пришло новое сообщение 5. Со смещением вторая страница сдвинулась и снова показала 3. С курсором `Mw` (закодированный id 3) вторая страница продолжила ровно с 2 и закончилась: `next=null` — больше страниц нет. Курсор также быстрее на больших таблицах, потому что опирается на индекс ([модуль 04](../04-data-storage/basics.ru.md)), а не пропускает строки.

## Ошибки

Единый формат ошибок — **problem details** (RFC 9457): ответ с типом `application/problem+json` и полями `type`, `title`, `status`, `detail`, `instance`. В ASP.NET Core его возвращает `Results.Problem`, как видно в выводах выше. Клиент разбирает ошибки одинаково, а не угадывает по тексту сообщения. Ошибку возвращают с подходящим кодом статуса, а не `200` с полем `error` в теле: иначе прокси, кэши и мониторинг не отличат успех от сбоя.

## Когда использовать

| Ситуация | Что выбрать |
|---|---|
| Публичный API для сторонних разработчиков и браузера | REST + JSON, контракт в OpenAPI |
| Вызовы между своими сервисами, высокая нагрузка | gRPC |
| Мобильный клиент, которому нужны разные наборы полей | REST с выбором полей или GraphQL |
| Операция создаёт заказ, платёж, письмо | POST с `Idempotency-Key` |
| Несколько клиентов правят один ресурс | ETag + `If-Match` |
| Список растёт или меняется во время чтения | курсорная пагинация |

| Критерий | REST/JSON | gRPC | GraphQL |
|---|---|---|---|
| Простота входа | высокая | средняя | средняя |
| Эффективность | средняя | высокая | зависит от запроса |
| Кэширование на уровне HTTP | есть, по умолчанию | нет | сложно |
| Строгий контракт | по желанию | обязателен | схема обязательна |
| Гибкость запроса клиента | фиксированные ресурсы | фиксированные методы | клиент выбирает поля |

## Попробуйте сами

<details>
<summary>1. Вызовите <code>IdempotencyStore.RunAsync</code> дважды одновременно с одним ключом и медленным действием. Что получит второй вызов?</summary>

Второй вызов получит исход `InProgress`, а API превратит его в `409` с текстом «The original request is still running»: ключ уже занят выполняющимся запросом. После завершения первого повтор получит сохранённый результат (`Replayed`). Так защита работает и от гонки двух повторов.

</details>

<details>
<summary>2. Что произойдёт, если сервер сгенерирует ETag не из версии, а из текущего времени?</summary>

Метка будет меняться при каждом чтении, и `If-Match` почти никогда не совпадёт: клиенты будут получать `412` без причины. ETag должен меняться только при изменении самого ресурса.

</details>

<details>
<summary>3. Почему курсор в примере кодируют, а не отдают голое число?</summary>

Клиент не должен разбирать курсор и полагаться на его устройство: непрозрачная строка позволяет серверу позже заменить содержимое (например, добавить сортировочный ключ) без поломки клиентов. Но кодирование не защищает: курсор нужно проверять на сервере как любой ввод.

</details>

## Типичные ошибки новичков

- ❌ `200` с `{"error": ...}` → ✅ подходящий код статуса и problem details.
- ❌ GET, меняющий данные → ✅ GET только читает: его повторяют браузеры, кэши и прокси.
- ❌ Список без ограничения размера → ✅ пагинация с максимальным размером страницы.
- ❌ Отдавать сущности базы данных как есть → ✅ отдельные DTO: схема таблицы не должна становиться контрактом.
- ❌ POST без защиты от повтора для платежа или заказа → ✅ `Idempotency-Key`.
- ❌ Менять опубликованное поведение «потихоньку» → ✅ версионирование и совместимость ([продвинутая теория](advanced.ru.md#версионирование-и-совместимость)).

## Итоги

- API — обещание клиентам: опубликованное придётся поддерживать, поэтому его проектируют с запасом на повторы, конфликты и рост.
- Ресурсы называют существительными, действие задаёт метод HTTP; безопасные и идемпотентные методы можно повторять, POST и PATCH — нет.
- `Idempotency-Key` делает повтор POST безопасным: сервер возвращает сохранённый результат вместо второго действия.
- ETag и `If-Match` защищают от потерянных обновлений: устаревшее изменение получает `412`.
- Курсорная пагинация не дублирует и не теряет записи при вставках; ошибки отдают единым форматом problem details с настоящим кодом статуса.

**Дальше:** API получает больше запросов, и одной базы уже мало — данные нужно копировать и делить между серверами. Как это делается, и чем за это платят — в [модуле 06 · Репликация и партиционирование](../06-replication-and-partitioning/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — хранилище ключей идемпотентности, версионирование, совместимость
- До этого: [04 · Хранение данных](../04-data-storage/basics.ru.md)
- Следующий модуль: [06 · Репликация и партиционирование](../06-replication-and-partitioning/basics.ru.md)
- Аналог: [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md), [gRPC и Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md)

## Источники

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457)
- [Проект IETF: Idempotency-Key](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/)
