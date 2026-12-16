---
title: "Упражнения: первый сервис"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 03-first-service
part: 1
tags: [grpc, unary, csharp, python, code-generation]
status: draft
updated: 2026-12-16
---

# Упражнения: первый сервис

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Новый метод

Добавьте `SayBye`.

<details><summary>Подсказка</summary>

rpc и переопределение.

</details>

<details><summary>Решение</summary>

```protobuf
rpc SayBye(HelloRequest) returns (HelloReply);
```
```csharp
public override Task<HelloReply> SayBye(HelloRequest r, ServerCallContext c) =>
    Task.FromResult(new HelloReply { Message = $"Bye, {r.Name}" });
```

</details>

## 2. Только клиент

Что изменить в `.csproj` для проекта, где нужен только клиент?

<details><summary>Подсказка</summary>

`GrpcServices`.

</details>

<details><summary>Решение</summary>

`<Protobuf Include="greet.proto" GrpcServices="Client" />` и пакеты `Grpc.Net.Client`, `Google.Protobuf`, `Grpc.Tools`.

</details>

## 3. Deadline в Python

Как задать 2 секунды?

<details><summary>Подсказка</summary>

Параметр вызова.

</details>

<details><summary>Решение</summary>

```python
stub.SayHello(request, timeout=2)
```

</details>
