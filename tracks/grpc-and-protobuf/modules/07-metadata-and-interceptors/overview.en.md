---
title: "Metadata and interceptors"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 07-metadata-and-interceptors
part: 2
levels: [1, 2, 3, 4]
tags: [grpc, metadata, interceptors, logging, tracing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Metadata and interceptors

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**Metadata** is key-value pairs next to a message: headers and trailers. An **interceptor** wraps calls on the client or server and takes over cross-cutting tasks: logs, request identifiers, authorization.

## Key ideas

- Metadata is not for data
- Trailers come last
- An interceptor removes repeated code
- Each call kind has its own method
- Tokens are not logged

## Minimal example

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

## When you need this

- **An interceptor:** common logic of many methods.
- **Not needed:** a business rule of one method.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | headers, trailers, two interceptors |
| [2. Advanced](advanced.en.md) | Python, names, order |
| [3. Expert](expert.en.md) | call kinds, middleware |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: security](../08-security/overview.en.md)
- [Retries and resilience](../09-retries-and-resilience/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [ASP.NET Core: middleware](../../../aspnet-core/overview.en.md)
- [Track glossary](../../glossary.en.md)
