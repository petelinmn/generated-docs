---
title: "The first service: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 03-first-service
part: 1
tags: [grpc, unary, csharp, python, code-generation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# The first service: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Protocol Buffers](../02-protobuf-basics/overview.en.md) · **Time:** ~2 h

The module assembles a whole working service. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## The contract

`greet.proto`:

```protobuf
syntax = "proto3";

package greet.v1;
option csharp_namespace = "Greet";

service Greeter {
  rpc SayHello(HelloRequest) returns (HelloReply);
}

message HelloRequest {
  string name = 1;
}

message HelloReply {
  string message = 1;
}
```

## The .NET project

`app.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <Protobuf Include="greet.proto" GrpcServices="Both" />
    <PackageReference Include="Grpc.AspNetCore" Version="2.*" />
    <PackageReference Include="Grpc.Net.Client" Version="2.*" />
  </ItemGroup>
</Project>
```

`Protobuf` runs generation during the build; `GrpcServices` chooses what to create: `Server`, `Client`, `Both` or `None`. The `Grpc.Tools` package comes with `Grpc.AspNetCore`.

## The server and the clients

Next to it lies `client.py`, a Python client:

```python
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))   # generated modules
import grpc
import greet_pb2
import greet_pb2_grpc

with grpc.insecure_channel(sys.argv[1]) as channel:
    stub = greet_pb2_grpc.GreeterStub(channel)
    print("python client:", stub.SayHello(greet_pb2.HelloRequest(name="Python"), timeout=5).message)
```

`Program.cs` starts the server, calls it from C# and then runs the Python client with the same address:

```csharp
using System.Diagnostics;
using System.Net;
using Greet;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http2));
builder.Services.AddGrpc();
var app = builder.Build();
app.MapGrpcService<GreeterService>();
await app.StartAsync();
var address = new Uri(app.Urls.First());

using var channel = GrpcChannel.ForAddress(address);
var client = new Greeter.GreeterClient(channel);
var reply = await client.SayHelloAsync(new HelloRequest { Name = "C#" },
    deadline: DateTime.UtcNow.AddSeconds(5));
Console.WriteLine($"C# client: {reply.Message}");

using var python = Process.Start("python", ["client.py", $"{address.Host}:{address.Port}"]);
await python.WaitForExitAsync();
await app.StopAsync();

class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context) =>
        Task.FromResult(new HelloReply { Message = $"Hello, {request.Name}" });
}
```

```text
C# client: Hello, C#
python client: Hello, Python
```

One contract, two languages.

## What to remember

- One `.proto`, all languages
- Generation at build time
- A service inherits `XBase`
- The channel is reused
- Every call gets a deadline

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Tutorial: Create a gRPC client and server in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/tutorials/grpc/grpc-start)
- [gRPC services with C#](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
- [Call gRPC services with the .NET client](https://learn.microsoft.com/en-us/aspnet/core/grpc/client)
