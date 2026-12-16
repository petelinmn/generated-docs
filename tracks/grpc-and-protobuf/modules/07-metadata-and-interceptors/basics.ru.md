---
title: "Метаданные и перехватчики: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 07-metadata-and-interceptors
part: 2
tags: [grpc, metadata, interceptors, logging, tracing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Метаданные и перехватчики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Первый сервис](../03-first-service/overview.ru.md), [Ошибки и дедлайны](../05-errors-and-deadlines/overview.ru.md) · **Время:** ~2 ч

Модуль о служебной информации вызова и общем коде вокруг методов. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Заголовки, trailers и два перехватчика

Клиентский перехватчик добавляет `x-request-id`, серверный пишет журнал, сервис отправляет заголовок ответа и trailer.

`Program.cs`:

```csharp
using System.Net;
using Greet;
using Grpc.Core;
using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http2));
builder.Services.AddGrpc(o => o.Interceptors.Add<LoggingInterceptor>());
var app = builder.Build();
app.MapGrpcService<GreeterService>();
await app.StartAsync();

using var channel = GrpcChannel.ForAddress(app.Urls.First());
var invoker = channel.Intercept(new RequestIdInterceptor());
var client = new Greeter.GreeterClient(invoker);

using var call = client.SayHelloAsync(new HelloRequest { Name = "Ann" });
var headers = await call.ResponseHeadersAsync;
var reply = await call;
Console.WriteLine($"client: {reply.Message}");
Console.WriteLine($"header x-served-by = {headers.GetValue("x-served-by")}");
Console.WriteLine($"trailer x-rows = {call.GetTrailers().GetValue("x-rows")}");

try { await client.SayHelloAsync(new HelloRequest()); }
catch (RpcException e) { Console.WriteLine($"client: {e.StatusCode}"); }
await app.StopAsync();

class RequestIdInterceptor : Interceptor            // client side
{
    private int _next;

    public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(TRequest request,
        ClientInterceptorContext<TRequest, TResponse> context, AsyncUnaryCallContinuation<TRequest, TResponse> next)
    {
        var headers = context.Options.Headers ?? [];
        headers.Add("x-request-id", $"req-{++_next}");
        var options = context.Options.WithHeaders(headers);
        return next(request, new ClientInterceptorContext<TRequest, TResponse>(context.Method, context.Host, options));
    }
}

class LoggingInterceptor : Interceptor              // server side
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(TRequest request,
        ServerCallContext context, UnaryServerMethod<TRequest, TResponse> next)
    {
        var id = context.RequestHeaders.GetValue("x-request-id");
        try
        {
            var response = await next(request, context);
            Console.WriteLine($"server: {id} {context.Method} OK");
            return response;
        }
        catch (RpcException e)
        {
            Console.WriteLine($"server: {id} {context.Method} {e.StatusCode}");
            throw;
        }
    }
}

class GreeterService : Greeter.GreeterBase
{
    public override async Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        if (request.Name == "")
            throw new RpcException(new Status(StatusCode.InvalidArgument, "name is required"));
        await context.WriteResponseHeadersAsync(new Metadata { { "x-served-by", "node-1" } });
        context.ResponseTrailers.Add("x-rows", "1");
        return new HelloReply { Message = $"Hello, {request.Name}" };
    }
}
```

```text
server: req-1 /greet.v1.Greeter/SayHello OK
client: Hello, Ann
header x-served-by = node-1
trailer x-rows = 1
server: req-2 /greet.v1.Greeter/SayHello InvalidArgument
client: InvalidArgument
```

- Заголовки ответа приходят до сообщения, trailers — после, вместе со статусом.
- Один перехватчик видит и успех, и ошибку, не меняя код методов.

## Что запомнить

- Метаданные — не место для данных
- Trailers приходят последними
- Перехватчик убирает повторяющийся код
- Каждый вид вызова — свой метод
- Токены не логируют

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Metadata](https://grpc.io/docs/guides/metadata/)
- [gRPC: Interceptors](https://grpc.io/docs/guides/interceptors/)
- [gRPC interceptors on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/interceptors)
- [gRPC Python API: interceptors](https://grpc.github.io/grpc/python/grpc.html)
