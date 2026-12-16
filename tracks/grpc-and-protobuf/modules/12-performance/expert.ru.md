---
title: "Производительность: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 12-performance
part: 3
tags: [grpc, performance, compression, message-size, connection-pooling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Где тратится время

Установка соединения (TCP, TLS) — дорого и делается один раз; сериализация растёт с размером; HTTP/2 мультиплексирует вызовы в одном TCP, поэтому потеря пакета задерживает все потоки соединения (head-of-line blocking на уровне TCP).

## Окна flow control

При большой задержке сети маленькое окно ограничивает пропускную способность одного потока.

## Измерять

Сравнивайте на своём профиле нагрузки инструментом вроде `ghz` или k6; смотрите перцентили, а не среднее. Здесь нагрузочные замеры не проводились: цифры зависят от машины.

## Справочник

| Настройка | Где | По умолчанию |
|---|---|---|
| `MaxReceiveMessageSize` | .NET сервер и клиент | 4 МБ |
| `MaxSendMessageSize` | .NET | без лимита |
| `grpc.max_receive_message_length` | Python | 4 МБ |
| `ResponseCompressionAlgorithm` | .NET сервер | выключено |
| `EnableMultipleHttp2Connections` | `SocketsHttpHandler` | `false` |

## Подвохи

### Подвох 1. Подняли лимит до сотен мегабайт

Сообщение целиком лежит в памяти с обеих сторон.

### Подвох 2. Сжатие мелких сообщений

Результат больше исходного, а CPU потрачен.

### Подвох 3. Канал на каждый вызов

Каждый раз TCP и TLS, исчерпание портов.

## Чек-лист code review

- [ ] Канал переиспользуется
- [ ] Большие данные идут потоком
- [ ] Лимиты заданы осознанно
- [ ] Сжатие проверено измерением
- [ ] Нет блокирующих вызовов
- [ ] Есть метрики задержки по перцентилям

## Вопросы с собеседований

**1. Лимит приёма по умолчанию?**

<details><summary>Ответ</summary>

4 МБ.

</details>

**2. Как передать файл в гигабайт?**

<details><summary>Ответ</summary>

Клиентским или серверным потоком по частям.

</details>

**3. Когда сжатие вредно?**

<details><summary>Ответ</summary>

Маленькие или уже сжатые данные.

</details>

**4. Почему переиспользуют канал?**

<details><summary>Ответ</summary>

Соединение дорого.

</details>

**5. Что ограничивает параллельные вызовы в одном соединении?**

<details><summary>Ответ</summary>

Лимит потоков HTTP/2.

</details>

**6. Подвох: всегда ли поток быстрее unary?**

<details><summary>Ответ</summary>

Нет: он усложняет балансировку и код.

</details>

**7. Что такое head-of-line blocking здесь?**

<details><summary>Ответ</summary>

Потеря TCP-пакета тормозит все потоки соединения.

</details>

**8. Какой код при превышении лимита?**

<details><summary>Ответ</summary>

`ResourceExhausted`.

</details>

**9. Чем мерить?**

<details><summary>Ответ</summary>

`ghz`, k6, метрики сервера.

</details>

**10. Что смотреть в результатах?**

<details><summary>Ответ</summary>

p95 и p99, ошибки, насыщение.

</details>

## Шпаргалка

```text
reuse channels; 4 MB receive limit by default
big payloads -> streaming chunks
gzip helps repetitive data only
EnableMultipleHttp2Connections for many concurrent streams
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Performance best practices with gRPC (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance)
- [gRPC: Performance best practices](https://grpc.io/docs/guides/performance/)
- [gRPC: Compression](https://grpc.io/docs/guides/compression/)
- [Reliable gRPC services with deadlines and message limits (.NET configuration)](https://learn.microsoft.com/en-us/aspnet/core/grpc/configuration)
