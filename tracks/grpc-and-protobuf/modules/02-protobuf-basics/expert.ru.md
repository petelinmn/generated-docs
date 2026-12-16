---
title: "Protocol Buffers: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Protocol Buffers: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Что лежит в байтах

Сообщение — последовательность записей «тег + значение», где тег кодирует номер поля и тип на проводе. Незнакомые поля получатель пропускает (и сохраняет при повторной сериализации). Подробно — в [модуле о формате на проводе](../11-wire-format/basics.ru.md).

## Порядок и детерминизм

Порядок полей в байтах не гарантирован стандартом, а содержимое `map` может сериализоваться в разном порядке. Не сравнивайте и не подписывайте сериализованные байты, считая их каноническими.

## Well-known types

`google.protobuf.Timestamp`, `Duration`, `FieldMask`, `Empty`, `Struct`, `Any` и обёртки (`Int32Value` и другие) — готовые типы из библиотеки. Для денег стандартного скаляра нет: берут целые минимальные единицы или `google.type.Money`.

## proto2, proto3, editions

`syntax = "proto3"` — самый распространённый вариант; editions заменяют деление на proto2 и proto3 набором настраиваемых возможностей.

## Справочник

| Конструкция | Пример |
|---|---|
| пакет | `package shop.v1;` |
| импорт | `import "google/protobuf/timestamp.proto";` |
| список | `repeated Item items = 3;` |
| словарь | `map<string, string> labels = 4;` |
| присутствие | `optional string comment = 5;` |
| выбор | `oneof payment { ... }` |
| резерв | `reserved 8, 9; reserved "old_name";` |

| Python | Действие |
|---|---|
| `SerializeToString()` | в байты |
| `Type.FromString(data)` | из байтов |
| `HasField(name)` | задано ли поле с присутствием |
| `WhichOneof(name)` | какое поле выбрано |
| `json_format` | JSON туда и обратно |

## Подвохи

### Подвох 1. Ноль и «не задано» выглядят одинаково

Для скаляра без `optional` `HasField` вызывает `ValueError`, а значение равно `0`, `""` или `false`.

### Подвох 2. Неизвестный enum не ошибка

`Order(status=42)` принимается; `switch` без ветки по умолчанию его пропустит.

### Подвох 3. Байты как ключ кэша

Одинаковые сообщения не обязаны давать одинаковые байты.

## Чек-лист code review

- [ ] Номера не меняются и не переиспользуются
- [ ] Есть значение `_UNSPECIFIED = 0` у enum
- [ ] `optional` там, где важно отсутствие
- [ ] Частые поля имеют номера 1–15
- [ ] Время — `Timestamp`, деньги — не `double`
- [ ] Пакет содержит версию

## Вопросы с собеседований

**1. Что идентифицирует поле на проводе?**

<details><summary>Ответ</summary>

Номер, не имя.

</details>

**2. Что будет с полем по умолчанию без `optional`?**

<details><summary>Ответ</summary>

Оно не сериализуется.

</details>

**3. Зачем `optional`?**

<details><summary>Ответ</summary>

Отличать «не задано» от значения по умолчанию.

</details>

**4. Что такое `oneof`?**

<details><summary>Ответ</summary>

Не больше одного из полей.

</details>

**5. Почему enum начинается с 0?**

<details><summary>Ответ</summary>

Ноль — значение по умолчанию; обычно `_UNSPECIFIED`.

</details>

**6. Подвох: упадёт ли разбор с неизвестным enum?**

<details><summary>Ответ</summary>

Нет, номер сохраняется.

</details>

**7. Какие номера дешевле?**

<details><summary>Ответ</summary>

1–15.

</details>

**8. Как описать время?**

<details><summary>Ответ</summary>

`google.protobuf.Timestamp`.

</details>

**9. Почему `int64` в JSON — строка?**

<details><summary>Ответ</summary>

Числа JSON в JavaScript теряют точность выше 2^53.

</details>

**10. Можно ли сравнивать сообщения по байтам?**

<details><summary>Ответ</summary>

Нет гарантии канонической формы.

</details>

## Шпаргалка

```text
field number is the identity; never reuse it
defaults are not serialized; optional gives presence
oneof: at most one; enums are open; keep *_UNSPECIFIED = 0
numbers 1-15 take one tag byte
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Language Guide (proto3)](https://protobuf.dev/programming-guides/proto3/)
- [Field presence](https://protobuf.dev/programming-guides/field_presence/)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [ProtoJSON format](https://protobuf.dev/programming-guides/json/)
- [Python generated code guide](https://protobuf.dev/reference/python/python-generated/)
