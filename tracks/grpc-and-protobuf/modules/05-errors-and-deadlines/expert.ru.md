---
title: "Ошибки и дедлайны: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Ошибки и дедлайны: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как передаётся статус

Код и сообщение идут в trailers `grpc-status` и `grpc-message`, подробности — в бинарном trailer `grpc-status-details-bin`. Deadline передаётся заголовком `grpc-timeout` — это длительность, а не абсолютное время, поэтому расхождение часов не мешает.

## Отмена не откатывает

Отмена лишь сообщает, что результат больше не нужен. Уже выполненная запись в базу остаётся, а клиент при `DeadlineExceeded` не знает, выполнилась ли операция.

## Справочник

| Код | Когда |
|---|---|
| `InvalidArgument` | неверный запрос независимо от состояния |
| `FailedPrecondition` | состояние не позволяет; повтор без изменения бесполезен |
| `NotFound` / `AlreadyExists` | нет объекта / уже есть |
| `Unauthenticated` / `PermissionDenied` | кто вы / вам нельзя |
| `ResourceExhausted` | квота, лимит, размер сообщения |
| `Unavailable` | временно недоступен, можно повторить |
| `DeadlineExceeded` | вышел срок |
| `Cancelled` | отменил вызывающий |
| `Aborted` | конфликт, повторить всю операцию |
| `Internal`, `Unknown` | дефект или неизвестная ошибка |
| `Unimplemented` | метода нет |

## Подвохи

### Подвох 1. Deadline по умолчанию не задан

Без него вызов может ждать бесконечно.

### Подвох 2. `DeadlineExceeded` — не «не выполнено»

Операция могла завершиться; повтор должен быть идемпотентным.

### Подвох 3. `EnableDetailedErrors` в продакшене

Текст исключения уходит клиенту.

## Чек-лист code review

- [ ] Каждый вызов имеет deadline
- [ ] Коды выбраны по смыслу
- [ ] Внутренние детали не уходят клиенту
- [ ] Сервер передаёт токен отмены дальше
- [ ] Повторяемые операции идемпотентны
- [ ] Клиент обрабатывает `RpcException` по кодам

## Вопросы с собеседований

**1. Что такое deadline?**

<details><summary>Ответ</summary>

Момент, после которого результат не нужен.

</details>

**2. Чем отличается от timeout?**

<details><summary>Ответ</summary>

Deadline — абсолютный срок на всю цепочку; по сети передаётся остаток.

</details>

**3. Во что превращается необработанное исключение?**

<details><summary>Ответ</summary>

`Unknown`.

</details>

**4. `InvalidArgument` против `FailedPrecondition`?**

<details><summary>Ответ</summary>

Плохой запрос против неподходящего состояния.

</details>

**5. Когда повторять?**

<details><summary>Ответ</summary>

Обычно `Unavailable`, если операция идемпотентна.

</details>

**6. Как сервер узнаёт об отмене?**

<details><summary>Ответ</summary>

`context.CancellationToken`.

</details>

**7. Подвох: откатывает ли отмена изменения?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Где подробности ошибки?**

<details><summary>Ответ</summary>

`grpc-status-details-bin`.

</details>

**9. Чем `Unauthenticated` отличается от `PermissionDenied`?**

<details><summary>Ответ</summary>

Не опознан против нет прав.

</details>

**10. Что вернуть при превышении лимита запросов?**

<details><summary>Ответ</summary>

`ResourceExhausted`.

</details>

## Шпаргалка

```text
throw new RpcException(new Status(StatusCode.X, "..."))
deadline on every call; pass CancellationToken down
DeadlineExceeded != not executed
rich errors: google.rpc.Status (Grpc.StatusProto)
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
- [gRPC: Error handling](https://grpc.io/docs/guides/error/)
- [gRPC: Deadlines](https://grpc.io/docs/guides/deadlines/)
- [Error handling with gRPC on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/error-handling)
- [Deadlines and cancellation in .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/deadlines-cancellation)
