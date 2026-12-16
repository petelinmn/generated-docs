---
title: "Тестирование и инструменты: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 13-testing-and-tooling
part: 3
tags: [grpc, testing, grpcurl, reflection, buf, lint]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, grpcurl 1.9.3, buf 1.76"
status: draft
updated: 2026-12-16
---

# Тестирование и инструменты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Что тестировать где

| Уровень | Что | Как |
|---|---|---|
| юнит | логика без gRPC | вызов обычных функций |
| сервис | статусы, метаданные, deadline | сервер в процессе |
| контракт | совместимость схемы | `buf breaking` |
| сквозной | развёрнутая система | `grpcurl`, нагрузочные инструменты |

## Тесты в .NET

`WebApplicationFactory` поднимает приложение в тестовом сервере; канал создают с его обработчиком: `new GrpcChannelOptions { HttpHandler = factory.Server.CreateHandler() }`. Методы сервиса можно вызывать и напрямую, подставив свой `ServerCallContext`. Эти варианты здесь не запускались.

## Отладка

`GRPC_VERBOSITY=debug` у grpcio; логи `Grpc` в .NET; Wireshark умеет разбирать gRPC на незашифрованном канале.

## Справочник

| Команда | Действие |
|---|---|
| `grpcurl -plaintext host list` | сервисы |
| `grpcurl ... describe Name` | описание |
| `grpcurl -d '{...}' ... pkg.Svc/Method` | вызов |
| `buf lint` | стиль |
| `buf breaking --against ...` | совместимость |
| `buf generate` | генерация по `buf.gen.yaml` |

## Подвохи

### Подвох 1. Тест вызывает метод напрямую и всё «зелёное»

Перехватчики, лимиты и сериализация не проверены.

### Подвох 2. Тесты без timeout

Зависший вызов вешает весь прогон.

### Подвох 3. Фиксированный порт в тестах

Конфликты при параллельном запуске и в исключённых диапазонах ОС.

## Чек-лист code review

- [ ] Есть тесты через настоящий канал
- [ ] Проверяются коды ошибок
- [ ] Порты свободные
- [ ] У вызовов есть timeout
- [ ] `buf lint` и `breaking` в CI
- [ ] Reflection выключен там, где не нужен

## Вопросы с собеседований

**1. Как протестировать gRPC-сервис?**

<details><summary>Ответ</summary>

Поднять в процессе и вызвать клиентом.

</details>

**2. Что такое reflection?**

<details><summary>Ответ</summary>

Сервис, отдающий описания API.

</details>

**3. Для чего `grpcurl`?**

<details><summary>Ответ</summary>

Ручные вызовы из командной строки.

</details>

**4. Что делает `buf lint`?**

<details><summary>Ответ</summary>

Проверяет стиль схемы.

</details>

**5. А `buf breaking`?**

<details><summary>Ответ</summary>

Находит несовместимые изменения.

</details>

**6. Подвох: достаточно ли юнит-тестов методов?**

<details><summary>Ответ</summary>

Нет: транспортное поведение не проверено.

</details>

**7. Как проверить deadline?**

<details><summary>Ответ</summary>

Обработчик с задержкой и короткий timeout.

</details>

**8. Нужен ли reflection для клиента приложения?**

<details><summary>Ответ</summary>

Нет, он генерируется из `.proto`.

</details>

**9. Что делать с кодом возврата `buf`?**

<details><summary>Ответ</summary>

Валить сборку.

</details>

**10. Как тестировать стриминг?**

<details><summary>Ответ</summary>

Читать весь поток и проверять порядок и завершение.

</details>

## Шпаргалка

```text
test through a real channel on a free loopback port, with timeouts
grpcurl + reflection for manual calls
buf lint; buf breaking --against <previous>
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [grpcurl](https://github.com/fullstorydev/grpcurl)
- [gRPC: Reflection](https://grpc.io/docs/guides/reflection/)
- [Buf: lint](https://buf.build/docs/lint/overview/)
- [Buf: breaking change detection](https://buf.build/docs/breaking/overview/)
- [Test gRPC services in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/test-services)
