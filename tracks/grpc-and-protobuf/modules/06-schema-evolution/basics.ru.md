---
title: "Эволюция схемы: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Эволюция схемы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Protocol Buffers](../02-protobuf-basics/overview.ru.md) · **Время:** ~2 ч

Модуль о том, какие изменения `.proto` безопасны и что случается при нарушении правил. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Две версии схемы

`v1.proto`:

```protobuf
syntax = "proto3";
package v1;

message User {
  int32 id = 1;
  string name = 2;
  string email = 3;
}
```

`v2.proto`:

```protobuf
syntax = "proto3";
package v2;

message User {
  int64 id = 1;               // int32 -> int64 is wire compatible
  string full_name = 2;       // renamed, same number
  reserved 3;                 // email was removed
  reserved "email";
  optional string phone = 4;  // new field
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. v1.proto v2.proto bad.proto
```

## Совместимость в обе стороны

`compat.py`:

```python
import v1_pb2, v2_pb2

old = v1_pb2.User(id=7, name="Ann", email="ann@example.com").SerializeToString()
new = v2_pb2.User.FromString(old)
print("new reads old:", new.id, new.full_name, new.HasField("phone"))

data = v2_pb2.User(id=8, full_name="Bob", phone="555").SerializeToString()
back = v1_pb2.User.FromString(data)
print("old reads new:", back.id, back.name, repr(back.email))

# an old service in the middle: parse, change, send on
back.name = "Robert"
relayed = v2_pb2.User.FromString(back.SerializeToString())
print("after relay:", relayed.full_name, relayed.phone)
```

```text
new reads old: 7 Ann False
old reads new: 8 Bob ''
after relay: Robert 555
```

- Новый код читает старые данные: отсутствующего поля просто нет.
- Старый код читает новые: незнакомое поле пропускает.
- Поле, которого старый сервис не знает, переживает пересылку: `phone` дошёл после разбора и повторной сериализации в v1.

## Что запомнить

- Номер — это контракт
- `reserved` для удалённого
- Не все типы взаимозаменяемы
- Ошибки совместимости молчаливы
- Ломающее — новая версия

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [Editions overview](https://protobuf.dev/editions/overview/)
- [Versioning gRPC services](https://learn.microsoft.com/en-us/aspnet/core/grpc/versioning)
