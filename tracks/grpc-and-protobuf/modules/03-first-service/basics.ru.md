---
title: "Первый сервис: базовая теория"
lang: ru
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

# Первый сервис: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Protocol Buffers](../02-protobuf-basics/overview.ru.md) · **Время:** ~2 ч

Модуль собирает рабочий сервис целиком. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Контракт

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

## Проект .NET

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

`Protobuf` запускает генерацию при сборке; `GrpcServices` выбирает, что создать: `Server`, `Client`, `Both` или `None`. Пакет `Grpc.Tools` приходит вместе с `Grpc.AspNetCore`.

## Сервер и клиенты

Рядом лежит `client.py` — клиент на Python:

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

`Program.cs` поднимает сервер, вызывает его из C#, а затем запускает Python-клиента с тем же адресом:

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

Один контракт — два языка.

## Что запомнить

- Один `.proto` — все языки
- Генерация при сборке
- Сервис наследует `XBase`
- Канал переиспользуется
- Каждому вызову — deadline

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Tutorial: Create a gRPC client and server in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/tutorials/grpc/grpc-start)
- [gRPC services with C#](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
- [Call gRPC services with the .NET client](https://learn.microsoft.com/en-us/aspnet/core/grpc/client)
