---
title: "Эволюция схемы: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Эволюция схемы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Editions

Editions заменяют `syntax = "proto2" | "proto3"` на номер редакции и переключатели возможностей (features) для файла, сообщения или поля.

`ed.proto`:

```protobuf
edition = "2023";
package ed;

message Settings {
  int32 retries = 1;                                        // explicit presence by default
  int32 version = 2 [features.field_presence = IMPLICIT];   // behaves like plain proto3
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. ed.proto
```

`edition.py`:

```python
import ed_pb2

s = ed_pb2.Settings(retries=0, version=0)
print(s.HasField("retries"), s.SerializeToString())
try:
    s.HasField("version")
except ValueError as error:
    print(error)
```

```text
True b'\x08\x00'
Field ed.Settings.version does not have presence.
```

В edition 2023 присутствие по умолчанию явное: ноль, заданный явно, сериализуется. Формат на проводе при переходе не меняется, но поведение сгенерированного кода — зависит от features.

## Неизвестные поля

Получатель хранит незнакомые записи и пишет их обратно. Это теряется при преобразовании в JSON и обратно или при копировании «по известным полям».

## Справочник

| Конструкция | Назначение |
|---|---|
| `reserved 3, 9 to 11;` | запрет номеров |
| `reserved "email";` | запрет имени |
| `[deprecated = true]` | пометить поле устаревшим |
| `optional` | явное присутствие в proto3 |
| `features.field_presence` | присутствие в editions |

## Подвохи

### Подвох 1. Удалили поле без `reserved`

Следующий разработчик займёт номер, и старые данные прочитаются как новое поле — молча.

### Подвох 2. Переименование «безопасно»

Бинарный формат не заметит, а ProtoJSON, `FieldMask` и код клиентов сломаются.

### Подвох 3. Перекладывание в свой объект и обратно

Незнакомые поля исчезают на промежуточном сервисе.

## Чек-лист code review

- [ ] Новые поля получают новые номера
- [ ] Удалённые номера и имена в `reserved`
- [ ] Типы меняются только на совместимые
- [ ] Неизвестные значения enum обрабатываются
- [ ] Совместимость проверяется в CI (`buf breaking`)
- [ ] Ломающее изменение — новый пакет

## Вопросы с собеседований

**1. Что такое обратная совместимость здесь?**

<details><summary>Ответ</summary>

Новый код читает старые данные.

</details>

**2. А прямая?**

<details><summary>Ответ</summary>

Старый код читает новые.

</details>

**3. Зачем `reserved`?**

<details><summary>Ответ</summary>

Не дать переиспользовать номер и имя.

</details>

**4. Можно ли переименовать поле?**

<details><summary>Ответ</summary>

На проводе да, но JSON и код изменятся.

</details>

**5. Подвох: что случится при смене `int32` на `sint32`?**

<details><summary>Ответ</summary>

Значения молча исказятся.

</details>

**6. Что с неизвестными полями?**

<details><summary>Ответ</summary>

Сохраняются при повторной сериализации.

</details>

**7. Как делать несовместимые изменения?**

<details><summary>Ответ</summary>

Новая версия пакета и параллельная работа.

</details>

**8. Что такое editions?**

<details><summary>Ответ</summary>

Настраиваемые возможности вместо proto2/proto3.

</details>

**9. Безопасно ли добавить значение enum?**

<details><summary>Ответ</summary>

Да, если есть обработка неизвестного.

</details>

**10. Как это проверять автоматически?**

<details><summary>Ответ</summary>

Инструментом вроде `buf breaking` — см. [модуль 13](../13-testing-and-tooling/basics.ru.md).

</details>

## Шпаргалка

```text
add with new numbers; never renumber or reuse
removed -> reserved number + name
int32<->sint32 breaks; int32<->int64 compatible (may truncate)
breaking change -> new package (v2)
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [Editions overview](https://protobuf.dev/editions/overview/)
- [Versioning gRPC services](https://learn.microsoft.com/en-us/aspnet/core/grpc/versioning)
