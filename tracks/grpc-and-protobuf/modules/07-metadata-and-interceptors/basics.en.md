---
title: "Metadata and interceptors: basics"
lang: en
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

# Metadata and interceptors: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [The first service](../03-first-service/overview.en.md), [Errors and deadlines](../05-errors-and-deadlines/overview.en.md) · **Time:** ~2 h

The module is about the service information of a call and common code around methods. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## Headers, trailers and two interceptors

The client interceptor adds `x-request-id`, the server one writes a log, the service sends a response header and a trailer.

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

- Response headers arrive before the message, trailers after, together with the status.
- One interceptor sees both success and error without changing method code.

## What to remember

- Metadata is not for data
- Trailers come last
- An interceptor removes repeated code
- Each call kind has its own method
- Tokens are not logged

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Metadata](https://grpc.io/docs/guides/metadata/)
- [gRPC: Interceptors](https://grpc.io/docs/guides/interceptors/)
- [gRPC interceptors on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/interceptors)
- [gRPC Python API: interceptors](https://grpc.github.io/grpc/python/grpc.html)
