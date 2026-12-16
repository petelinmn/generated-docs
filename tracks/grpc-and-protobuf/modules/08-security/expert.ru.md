---
title: "Безопасность: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 08-security
part: 2
tags: [grpc, tls, mtls, authentication, authorization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## ALPN и HTTP/2

При TLS клиент и сервер договариваются о HTTP/2 через ALPN, поэтому на одном порту могут жить HTTP/1.1 и HTTP/2.

## Проверка сертификата

Проверять нужно цепочку доверия, срок, имя (SAN) и назначение. Обратный вызов, который всегда возвращает `true`, отключает защиту от перехвата. В примере доверие задано явно через `CustomRootTrust`.

## Где заканчивается TLS

Если TLS снимает прокси или service mesh, приложение видит открытый трафик и узнаёт о клиенте только из заголовков прокси — им можно верить, лишь когда прямой доступ мимо прокси закрыт.

## Справочник

| Настройка | Назначение |
|---|---|
| `UseHttps` | TLS в Kestrel |
| `ClientCertificateMode` | требовать клиентский сертификат |
| `SslOptions.ClientCertificates` | сертификат клиента |
| `ChannelCredentials.SecureSsl` | защищённый канал |
| `CallCredentials` | токен на вызов |
| `grpc.ssl_server_credentials` / `ssl_channel_credentials` | TLS в Python |

## Подвохи

### Подвох 1. `ServerCertificateCustomValidationCallback => true`

Любой посредник может выдать себя за сервер.

### Подвох 2. Аутентификация без авторизации

Опознанный пользователь всё ещё может читать чужой заказ: проверяйте владельца.

### Подвох 3. Токен в журнале или URL

Его достаточно, чтобы действовать от имени пользователя.

## Чек-лист code review

- [ ] TLS везде, кроме локальной разработки
- [ ] Проверка сертификата не отключена
- [ ] Права проверяются на каждом методе и объекте
- [ ] Секреты и ключи вне репозитория
- [ ] Сертификаты ротируются
- [ ] Токены не логируются

## Пример code review 1: Проверка доступа

Плохо:

```csharp
var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (_, _, _, _) => true   // "temporary"
};

public override Task<OrderReply> GetOrder(OrderRequest request, ServerCallContext context) =>
    repository.Find(request.OrderId);
```

Замечания ревьюера: проверка сертификата отключена; метод не проверяет, кто вызывает и чей это заказ.

Лучше: доверять своему центру сертификации явно (как в примере этого модуля), поставить `[Authorize]` и сверить владельца:

```csharp
var user = context.GetHttpContext().User.FindFirst("sub")?.Value;
var order = await repository.FindAsync(request.OrderId);
if (order is null || order.OwnerId != user)
    throw new RpcException(new Status(StatusCode.NotFound, "order not found"));
```

Фрагмент не запускался.

## Вопросы с собеседований

**1. Что даёт TLS?**

<details><summary>Ответ</summary>

Шифрование, целостность и проверку сервера.

</details>

**2. Что добавляет mTLS?**

<details><summary>Ответ</summary>

Проверку клиента по сертификату.

</details>

**3. Где передают токен?**

<details><summary>Ответ</summary>

В метаданных `authorization`.

</details>

**4. `Unauthenticated` против `PermissionDenied`?**

<details><summary>Ответ</summary>

Не опознан против нет прав.

</details>

**5. Подвох: достаточно ли mTLS для прав пользователя?**

<details><summary>Ответ</summary>

Нет, он удостоверяет сервис.

</details>

**6. Что такое ALPN?**

<details><summary>Ответ</summary>

Согласование протокола при TLS.

</details>

**7. Чем опасен `return true`?**

<details><summary>Ответ</summary>

Отключает проверку сервера.

</details>

**8. Что такое SAN?**

<details><summary>Ответ</summary>

Имена, для которых выдан сертификат.

</details>

**9. Зачем ротация?**

<details><summary>Ответ</summary>

Ограничить последствия утечки и не дать сроку истечь внезапно.

</details>

**10. Где проверять владельца объекта?**

<details><summary>Ответ</summary>

В методе, после аутентификации.

</details>

## Шпаргалка

```text
TLS always; mTLS between services; token per call for the user
never accept any certificate
authorize per method and per object
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [gRPC: Authentication](https://grpc.io/docs/guides/auth/)
- [Security considerations in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/security)
- [Authentication and authorization in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/authn-and-authz)
- [Certificate authentication in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/certauth)
