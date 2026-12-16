---
title: "Эволюция схемы: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Эволюция схемы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как сломать совместимость

`bad.proto`:

```protobuf
syntax = "proto3";
package bad;

message User {
  sint32 id = 1;              // different encoding of the same number
  string full_name = 2;
  string phone = 3;           // reuses the number of the removed email
}
```

`broken.py`:

```python
import v1_pb2, bad_pb2

old = v1_pb2.User(id=7, name="Ann", email="ann@example.com").SerializeToString()
new = bad_pb2.User.FromString(old)
print("id:", new.id)
print("phone:", new.phone)
```

```text
id: -4
phone: ann@example.com
```

Ошибки нет, а данные испорчены: `7` прочитано как `-4` (другое кодирование целого), а старый email стал «телефоном».

## Что можно и что нельзя

| Изменение | Безопасно? |
|---|---|
| добавить поле с новым номером | да |
| переименовать поле | на проводе да; ломает JSON и исходный код |
| удалить поле и зарезервировать номер и имя | да |
| `int32` ↔ `int64`, `uint32`, `bool` | совместимы на проводе, значения могут обрезаться |
| `int32` ↔ `sint32` | нет |
| изменить номер | нет |
| переиспользовать номер | нет |
| добавить значение enum | да, если получатели обрабатывают неизвестные |

## Версии сервиса

Несовместимое изменение — новый пакет (`acme.users.v2`) и новый сервис рядом со старым, пока клиенты переезжают.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [Editions overview](https://protobuf.dev/editions/overview/)
- [Versioning gRPC services](https://learn.microsoft.com/en-us/aspnet/core/grpc/versioning)
