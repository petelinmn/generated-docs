---
title: "Эволюция схемы"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 06-schema-evolution
part: 2
levels: [1, 2, 3, 4]
tags: [protobuf, schema-evolution, backward-compatibility, editions]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Эволюция схемы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Старые и новые версии клиентов и серверов работают вместе, если соблюдать правила: **номера не переиспользуются**, удалённые поля резервируются, типы меняются только на совместимые.

## Ключевые идеи

- Номер — это контракт
- `reserved` для удалённого
- Не все типы взаимозаменяемы
- Ошибки совместимости молчаливы
- Ломающее — новая версия

## Минимальный пример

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

## Когда это нужно

- **Всегда:** как только схемой пользуется больше одного развёртывания.
- **Особенно:** сообщения, лежащие в очередях и хранилищах.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | две версии и совместимость |
| [2. Продвинутая](advanced.ru.md) | поломки и таблица изменений |
| [3. Экспертная](expert.ru.md) | editions, неизвестные поля |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: метаданные и перехватчики](../07-metadata-and-interceptors/overview.ru.md)
- [Формат на проводе](../11-wire-format/overview.ru.md)
- [Kafka: эволюция схем сообщений](../../../kafka/overview.ru.md)
- [Архитектура и system design](../../../system-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [03 · Контракты и эволюция (Go microservices)](../../../go-microservices/modules/03-contracts/overview.ru.md)
