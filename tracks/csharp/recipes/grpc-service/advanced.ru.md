---
title: "gRPC-сервис: production"
lang: ru
track: csharp
kind: recipe
doc: advanced
slug: grpc-service
part: 2
tags: [grpc, deadline, rpc-exception, metadata, status-codes]
versions: ".NET 11, C# 15; Grpc.AspNetCore 2.85.0, Grpc.Net.Client 2.85.0"
status: verified
updated: 2026-12-30
---

# gRPC-сервис: production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Минимум](basics.ru.md) · **2. Production** · [3. Масштаб и грани](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [минимальное решение](basics.ru.md). **Время:** ~45 мин.

## Ошибки и статусы

Ошибки gRPC — это `RpcException` со статусом (`StatusCode`), а не HTTP-коды:

```csharp
// server
if (string.IsNullOrWhiteSpace(request.Name))
    throw new RpcException(new Status(StatusCode.InvalidArgument, "name is required"));

// client
try { await client.SayHelloAsync(new HelloRequest { Name = "" }); }
catch (RpcException e) { /* e.StatusCode, e.Status.Detail */ }
```

Проверено: клиент получил `InvalidArgument / name is required`. Недоступный сервер даёт `Unavailable` (проверено), превышение дедлайна — `DeadlineExceeded`.

| Статус | Когда |
|---|---|
| `InvalidArgument` | некорректный ввод |
| `NotFound` | нет сущности |
| `PermissionDenied` / `Unauthenticated` | права / нет аутентификации |
| `DeadlineExceeded` | вышло время |
| `Unavailable` | сервис недоступен (можно ретраить) |

## Дедлайны и отмена

Каждый вызов должен иметь дедлайн; сервер получает отмену через `context.CancellationToken`:

```csharp
await client.SayHelloAsync(req, deadline: DateTime.UtcNow.AddMilliseconds(200));
// server: await Task.Delay(2000, context.CancellationToken);
```

Проверено: медленный вызов (2 с на сервере) при дедлайне 200 мс завершился `DeadlineExceeded`. Дедлайн передаётся серверу и распространяется по цепочке вызовов, если пробрасывать токен дальше.

## Метаданные

Метаданные — аналог HTTP-заголовков (трассировка, токены):

```csharp
var md = new Metadata { { "x-trace", "abc" } };
await client.SayHelloAsync(req, headers: md);
// server: context.RequestHeaders.GetValue("x-trace")
```

Проверено: сервер увидел `x-trace = abc`. Токен аутентификации передают в метаданных `authorization` (см. [JWT-аутентификация](../jwt-auth/overview.ru.md)).

Сервер настраивается как обычный API: `AddJwtBearer`, `UseAuthentication`, `UseAuthorization` и `[Authorize]` на методе; без токена вызов получает `Unauthenticated`. Клиент добавляет токен через `CallCredentials`:

```csharp
var credentials = CallCredentials.FromInterceptor((context, metadata) =>
{
    metadata.Add("Authorization", "Bearer " + token);
    return Task.CompletedTask;
});
var channel = GrpcChannel.ForAddress(address, new GrpcChannelOptions
{
    Credentials = ChannelCredentials.Create(ChannelCredentials.SecureSsl, credentials)
});
```

По HTTP без TLS учётные данные не отправляются: для локальной проверки берут `ChannelCredentials.Insecure` и `UnsafeUseInsecureChannelCallCredentials = true`.

## Стримы

Серверные, клиентские и двунаправленные стримы проверены ([минимум](basics.ru.md#четыре-вида-вызовов)). Для чтения — `await foreach (var x in stream.ReadAllAsync())`, для завершения клиентского стрима — `RequestStream.CompleteAsync()`; без него сервер ждёт новых сообщений бесконечно.

## Перехватчики

Перехватчики (`Interceptor`) — middleware для gRPC: логирование, метрики, аутентификация, преобразование исключений:

```csharp
builder.Services.AddGrpc(o => o.Interceptors.Add<LoggingInterceptor>());
```

```csharp
class LoggingInterceptor(ILogger<LoggingInterceptor> logger) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
    {
        logger.LogInformation("gRPC {Method}", context.Method);   // e.g. /demo.Greeter/SayHello
        return await continuation(request, context);
    }
}
```

## Эволюция контракта

| Изменение | Совместимо? |
|---|---|
| добавить новое поле с новым номером | да |
| удалить поле | да, но номер/имя зарезервируйте (`reserved`) |
| изменить номер или тип поля | нет |
| переименовать поле | совместимо на проводе, ломает JSON и код |

## Best practices

| Правило | Почему |
|---|---|
| Дедлайн на каждый вызов | нет «вечных» вызовов |
| Один долгоживущий канал | дорого создавать |
| `RpcException` с правильным `StatusCode` | клиент может реагировать |
| Не менять номера полей | совместимость |
| Метаданные для сквозных данных | трассировка, auth |
| Ретраи только `Unavailable` и идемпотентного | как в [HttpClient](../http-client-resilience/advanced.ru.md#идемпотентность-и-ретраи) |

## Связанные материалы

- Назад: [минимум](basics.ru.md). Дальше: [масштаб и грани](expert.ru.md).
- [Устойчивый HttpClient](../http-client-resilience/overview.ru.md) — ретраи и дедлайны.
- [22 · Наблюдаемость](../../modules/22-observability/overview.ru.md) — трассировка вызовов.
- [JWT-аутентификация](../jwt-auth/overview.ru.md) — токены.

## Источники

- [gRPC error handling](https://learn.microsoft.com/aspnet/core/grpc/error-handling)
- [Deadlines and cancellation](https://learn.microsoft.com/aspnet/core/grpc/deadlines-cancellation)
- [gRPC interceptors on .NET](https://learn.microsoft.com/aspnet/core/grpc/interceptors)
