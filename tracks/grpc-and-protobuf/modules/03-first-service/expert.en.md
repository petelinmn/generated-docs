---
title: "The first service: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 03-first-service
part: 1
tags: [grpc, unary, csharp, python, code-generation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# The first service: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What is generated

| For C# | What it is |
|---|---|
| `HelloRequest`, `HelloReply` | message classes |
| `Greeter.GreeterBase` | the server base class |
| `Greeter.GreeterClient` | the client |

A base class method that you did not override answers with the `Unimplemented` status.

## Synchronous and asynchronous calls

`SayHelloAsync` returns `AsyncUnaryCall<T>`: it can be awaited, and response headers, status and trailers can be read from it. The client also has a blocking `SayHello`; in asynchronous code it occupies a thread.

## Threads of a Python server

The synchronous `grpc.server` runs handlers in a thread pool: a long call occupies a thread. For asynchronous code there is `grpc.aio`.

## Reference

| Setting | Where | Meaning |
|---|---|---|
| `AddGrpc(o => ...)` | server | limits, interceptors, error details |
| `MapGrpcService<T>()` | server | connect a service |
| `GrpcChannel.ForAddress` | client | a channel |
| `deadline:` | call | the latest time |
| `csharp_namespace` | `.proto` | the C# namespace |
| `add_insecure_port` | Python | a port without TLS |

## Gotchas

### Gotcha 1. `http://` without HTTP/2

Without TLS there is no ALPN, so Kestrel must be set to `Http2` explicitly or calls fail.

### Gotcha 2. Generated code in the repository

In .NET it is created at build time in `obj/`; manual edits are lost.

### Gotcha 3. The import in `*_pb2_grpc.py`

The generator writes `import greet_pb2`: the module must be on `sys.path`, as in `client.py`.

## Code review checklist

- [ ] `.proto` is the common source for client and server
- [ ] The channel is reused
- [ ] Calls are asynchronous and have a deadline
- [ ] Without TLS only locally
- [ ] Generated files are not edited
- [ ] The `package` has a version

## Code review example 1: A client in a request handler

Bad:

```csharp
app.MapGet("/hello/{name}", (string name) =>
{
    var channel = GrpcChannel.ForAddress("http://greeter:5000");
    var reply = new Greeter.GreeterClient(channel).SayHello(new HelloRequest { Name = name });
    return reply.Message;
});
```

Reviewer's notes: a channel is created for each request and not released; the call blocks; there is no deadline or cancellation; the address is hard-coded.

Better:

```csharp
builder.Services.AddGrpcClient<Greeter.GreeterClient>(o =>
    o.Address = new Uri(builder.Configuration["Greeter:Url"]!));

app.MapGet("/hello/{name}", async (string name, Greeter.GreeterClient client, CancellationToken ct) =>
{
    var reply = await client.SayHelloAsync(new HelloRequest { Name = name },
        deadline: DateTime.UtcNow.AddSeconds(2), cancellationToken: ct);
    return reply.Message;
});
```

This fragment was not run; it uses the `Grpc.Net.ClientFactory` package.

## Interview questions

**1. What does `GrpcServices` set?**

<details><summary>Answer</summary>

Whether to generate a server, a client, both or only messages.

</details>

**2. How to add a service in ASP.NET Core?**

<details><summary>Answer</summary>

`AddGrpc` and `MapGrpcService`.

</details>

**3. What does a method that is not overridden return?**

<details><summary>Answer</summary>

`Unimplemented`.

</details>

**4. Is a channel reused?**

<details><summary>Answer</summary>

Yes.

</details>

**5. The default lifetime of a service?**

<details><summary>Answer</summary>

An instance per call.

</details>

**6. What does `grpc_tools.protoc` create?**

<details><summary>Answer</summary>

`*_pb2.py` and `*_pb2_grpc.py`.

</details>

**7. Can the client be in another language?**

<details><summary>Answer</summary>

Yes, with the same contract.

</details>

**8. Trick: why do HTTP/1.1 and HTTP/2 not work on one `http://` port?**

<details><summary>Answer</summary>

Without TLS there is no protocol negotiation, a separate `Http2` port is needed.

</details>

**9. What is a stub?**

<details><summary>Answer</summary>

The client object with the methods of the service.

</details>

**10. Where are message limits?**

<details><summary>Answer</summary>

In the `AddGrpc` settings and `GrpcChannelOptions`.

</details>

## Cheat sheet

```text
<Protobuf Include="x.proto" GrpcServices="Both|Server|Client|None"/>
server: AddGrpc + MapGrpcService<T>; override methods of XBase
client: reuse GrpcChannel; await XAsync(request, deadline: ...)
python: python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. x.proto
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Tutorial: Create a gRPC client and server in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/tutorials/grpc/grpc-start)
- [gRPC services with C#](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
- [Call gRPC services with the .NET client](https://learn.microsoft.com/en-us/aspnet/core/grpc/client)
