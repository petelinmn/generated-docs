---
title: "Стриминг: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 04-streaming
part: 1
tags: [grpc, streaming, async-streams, backpressure, cancellation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Стриминг: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Управление потоком

HTTP/2 имеет окна flow control: если получатель не читает, отправитель приостанавливается — `WriteAsync` перестаёт завершаться сразу. Это естественное обратное давление (backpressure), пока вы не складываете сообщения в свою неограниченную очередь.

## Время жизни

Поток занимает один HTTP/2-stream и привязан к одному соединению и одному серверу: балансировка выбирает сервер только в начале вызова. Долгие подписки периодически перезапускают и умеют возобновлять с позиции.

## Поток или много вызовов

| Поток | Отдельные вызовы |
|---|---|
| меньше накладных расходов на сообщение | проще повторы и балансировка |
| есть порядок и общий контекст | каждый вызов независим |
| после обрыва нужен протокол возобновления | повторить один вызов |

## Справочник

| Вид | Сервер (C#) | Клиент (C#) |
|---|---|---|
| server streaming | `IServerStreamWriter<T>` | `ResponseStream.ReadAllAsync()` |
| client streaming | `IAsyncStreamReader<T>` | `RequestStream.WriteAsync`, `CompleteAsync` |
| bidirectional | оба | оба |

## Подвохи

### Подвох 1. Забытый `CompleteAsync`

Сервер продолжает ждать, вызов висит до deadline.

### Подвох 2. Параллельные `WriteAsync`

Второй вызов до завершения первого приводит к исключению.

### Подвох 3. Deadline на долгой подписке

Deadline ограничивает весь поток, а не одно сообщение: он оборвёт и здоровую подписку.

## Чек-лист code review

- [ ] Поток действительно нужен
- [ ] Клиент закрывает свою сторону
- [ ] Сервер уважает отмену
- [ ] Запись идёт из одного места
- [ ] Нет неограниченных буферов
- [ ] Есть способ возобновить после обрыва

## Вопросы с собеседований

**1. Какие виды потоков есть?**

<details><summary>Ответ</summary>

Серверный, клиентский, двунаправленный.

</details>

**2. Гарантирован ли порядок?**

<details><summary>Ответ</summary>

Да, внутри одного вызова и направления.

</details>

**3. Как сервер узнаёт, что запросы кончились?**

<details><summary>Ответ</summary>

Клиент закрывает свою сторону (`CompleteAsync`).

</details>

**4. Что такое backpressure здесь?**

<details><summary>Ответ</summary>

Flow control HTTP/2 тормозит отправителя.

</details>

**5. Можно ли писать из двух задач?**

<details><summary>Ответ</summary>

Нет, нужна сериализация записей.

</details>

**6. Как балансируется поток?**

<details><summary>Ответ</summary>

Выбор сервера только при открытии.

</details>

**7. Подвох: требует ли двунаправленный поток чередования?**

<details><summary>Ответ</summary>

Нет, порядок чтения и записи определяет протокол приложения.

</details>

**8. Как отменить поток?**

<details><summary>Ответ</summary>

Токеном отмены или `Dispose` вызова.

</details>

**9. Где статус потока?**

<details><summary>Ответ</summary>

В trailers после всех сообщений.

</details>

**10. Когда не нужен поток?**

<details><summary>Ответ</summary>

Когда хватает нескольких независимых вызовов.

</details>

## Шпаргалка

```text
stream in request and/or response
client streaming: WriteAsync..., CompleteAsync, await call
one writer at a time; reader and writer are independent
deadline covers the whole stream; honor CancellationToken
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [gRPC: Core concepts, RPC life cycle](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [gRPC services with C#: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC performance best practices: streaming](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
