---
title: "Упражнения: производительность"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 12-performance
part: 3
tags: [grpc, performance, compression, message-size, connection-pooling]
status: draft
updated: 2026-12-16
---

# Упражнения: производительность

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Чанки

Опишите контракт загрузки файла.

<details><summary>Подсказка</summary>

Клиентский поток.

</details>

<details><summary>Решение</summary>

```protobuf
rpc Upload(stream Chunk) returns (UploadResult);
message Chunk { bytes data = 1; }
```

</details>

## 2. Сжатие вызова

Включите gzip для одного вызова в Python.

<details><summary>Подсказка</summary>

Параметр `compression`.

</details>

<details><summary>Решение</summary>

```python
stub.Get(request, compression=grpc.Compression.Gzip)
```

</details>

## 3. Лимит сервера

Разрешите серверу .NET принимать до 8 МБ.

<details><summary>Подсказка</summary>

Настройки `AddGrpc`.

</details>

<details><summary>Решение</summary>

```csharp
builder.Services.AddGrpc(o => o.MaxReceiveMessageSize = 8 * 1024 * 1024);
```

</details>
