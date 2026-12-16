---
title: "Упражнения: безопасность"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 08-security
part: 2
tags: [grpc, tls, mtls, authentication, authorization]
status: draft
updated: 2026-12-16
---

# Упражнения: безопасность

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Права

Отдайте `PermissionDenied`, если вызывает не `orders-service`.

<details><summary>Подсказка</summary>

Проверьте `Subject`.

</details>

<details><summary>Решение</summary>

```csharp
if (context.GetHttpContext().Connection.ClientCertificate!.Subject != "CN=orders-service")
    throw new RpcException(new Status(StatusCode.PermissionDenied, "not allowed"));
```

</details>

## 2. Второй клиент

Что будет с сертификатом, выданным другим центром?

<details><summary>Подсказка</summary>

Кто его проверяет?

</details>

<details><summary>Решение</summary>

Проверка `IssuedBy` на сервере вернёт `false`, TLS-соединение не состоится: клиент получит `Unavailable`.

</details>

## 3. Секреты

Где хранить ключ сервера в Kubernetes?

<details><summary>Подсказка</summary>

Не в образе.

</details>

<details><summary>Решение</summary>

В Secret (или внешнем хранилище), с ограниченным доступом и ротацией.

</details>
