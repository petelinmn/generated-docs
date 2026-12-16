---
title: "Метаданные и перехватчики: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 07-metadata-and-interceptors
part: 2
tags: [grpc, metadata, interceptors, logging, tracing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Метаданные и перехватчики: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Какие вызовы перехватываются

У `Interceptor` отдельные методы для каждого вида вызова (`UnaryServerHandler`, `ServerStreamingServerHandler` и так далее). Перехватчик, переопределивший только unary, потоковые вызовы пропустит.

## Перехватчик или middleware

| gRPC-перехватчик | ASP.NET Core middleware |
|---|---|
| видит сообщения и `ServerCallContext` | видит HTTP-запрос и поток байтов |
| только gRPC | весь конвейер |
| проверка сообщений, коды статусов | TLS, маршрутизация, аутентификация |

## Python

`ServerInterceptor.intercept_service` выбирает обработчик по имени метода; чтобы обернуть выполнение, нужно вернуть новый `RpcMethodHandler`. Здесь перехватчик только читает метаданные.

## Справочник

| Действие | C# | Python |
|---|---|---|
| отправить метаданные | `new Metadata { { "k", "v" } }` | `metadata=(("k","v"),)` |
| прочитать на сервере | `context.RequestHeaders` | `context.invocation_metadata()` |
| заголовки ответа | `WriteResponseHeadersAsync` | `send_initial_metadata` |
| trailers | `context.ResponseTrailers` | `set_trailing_metadata` |
| перехватчик клиента | `channel.Intercept(...)` | `grpc.intercept_channel` |
| перехватчик сервера | `AddGrpc(o => o.Interceptors.Add<T>())` | `grpc.server(interceptors=[...])` |

## Подвохи

### Подвох 1. Перехватчик только для unary

Потоковые методы остаются без журнала и проверки прав.

### Подвох 2. Заголовки после первого сообщения

Заголовки ответа уже отправлены: дополнить их нельзя.

### Подвох 3. Секреты в журнале

Перехватчик, пишущий все метаданные, сохранит `authorization`.

## Чек-лист code review

- [ ] Сквозная логика в перехватчиках, а не в методах
- [ ] Покрыты нужные виды вызовов
- [ ] Порядок перехватчиков продуман
- [ ] Токены не логируются
- [ ] Ошибки перехватчика превращаются в понятные статусы
- [ ] Идентификатор запроса передаётся дальше

## Вопросы с собеседований

**1. Что такое метаданные?**

<details><summary>Ответ</summary>

Пары ключ-значение вызова.

</details>

**2. Заголовки против trailers?**

<details><summary>Ответ</summary>

До данных и после них.

</details>

**3. Что такое перехватчик?**

<details><summary>Ответ</summary>

Обёртка вокруг вызова.

</details>

**4. Какие задачи им решают?**

<details><summary>Ответ</summary>

Журналы, метрики, авторизацию, трассировку.

</details>

**5. Подвох: покрывает ли unary-перехватчик стримы?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Как передать бинарное значение?**

<details><summary>Ответ</summary>

Ключ `-bin`.

</details>

**7. В каком порядке выполняются?**

<details><summary>Ответ</summary>

В порядке регистрации, первый снаружи.

</details>

**8. Чем отличается от middleware?**

<details><summary>Ответ</summary>

Работает на уровне вызова gRPC.

</details>

**9. Можно ли изменить deadline в клиентском перехватчике?**

<details><summary>Ответ</summary>

Да, через `CallOptions`.

</details>

**10. Где держать большие данные?**

<details><summary>Ответ</summary>

В сообщениях, а не в метаданных.

</details>

## Шпаргалка

```text
metadata = headers (before) + trailers (after)
Interceptor: separate overrides per call type
global interceptors run before per-service ones
binary keys end with -bin; grpc- prefix is reserved
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [gRPC: Metadata](https://grpc.io/docs/guides/metadata/)
- [gRPC: Interceptors](https://grpc.io/docs/guides/interceptors/)
- [gRPC interceptors on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/interceptors)
- [gRPC Python API: interceptors](https://grpc.github.io/grpc/python/grpc.html)
