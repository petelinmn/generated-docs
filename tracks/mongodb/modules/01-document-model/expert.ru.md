---
title: "Документная модель: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Документная модель: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## BSON

BSON — двоичный формат: каждое поле хранит тип, имя и значение, а строки и вложенные объекты — длину. Это позволяет пропускать ненужное и хранить типы, которых нет в JSON: `date`, `decimal128`, `binData`, `ObjectId`. Имена полей хранятся в каждом документе, поэтому очень длинные имена занимают место (сжатие WiredTiger это смягчает).

## Порядок полей

BSON сохраняет порядок, и сравнение вложенного документа целиком учитывает его: `{a: 1, b: 2}` и `{b: 2, a: 1}` не равны. Обращайтесь к вложенным полям по пути (`"spec.ramGb"`).

## Где схема всё же есть

В коде приложения. Гибкость базы не отменяет договорённостей; их закрепляют [валидацией схемы](../10-schema-validation/overview.ru.md).

## Справочник

| Тип BSON | Псевдоним | Пример в `mongosh` |
|---|---|---|
| String | `string` | `"a"` |
| Int32 / Int64 | `int` / `long` | `NumberInt(1)`, `NumberLong(1)` |
| Double | `double` | `1.5` |
| Decimal128 | `decimal` | `NumberDecimal("0.1")` |
| Boolean | `bool` | `true` |
| Date | `date` | `ISODate("2026-01-01")` |
| ObjectId | `objectId` | `ObjectId()` |
| Array / Object | `array` / `object` | `[1]`, `{a: 1}` |
| Null | `null` | `null` |
| Binary | `binData` | `UUID()` |

| Предел | Значение |
|---|---|
| размер документа | 16 МиБ |
| уровней вложенности | 100 |

## Подвохи

### Подвох 1. Поле `null` и отсутствующее

Запрос `{x: null}` находит и документы без поля `x`. Различайте через `$exists`.

### Подвох 2. Деньги в `double`

`0.1` в двоичном виде неточен; используйте `NumberDecimal`.

### Подвох 3. Числа из разных драйверов

Один клиент пишет `int`, другой `double`: запросы по значению сработают, а проверки типа и схемы — нет.

## Чек-лист code review

- [ ] `_id` выбран осознанно
- [ ] Типы одинаковы во всех документах поля
- [ ] Деньги — `decimal`, даты — `date`
- [ ] Массивы не растут бесконечно
- [ ] Связанное, читаемое вместе, лежит рядом
- [ ] Имена полей согласованы

## Вопросы с собеседований

**1. Что такое документ?**

<details><summary>Ответ</summary>

Упорядоченный набор пар имя–значение в BSON.

</details>

**2. Чем BSON отличается от JSON?**

<details><summary>Ответ</summary>

Двоичный, с типами и длинами.

</details>

**3. Есть ли в MongoDB схема?**

<details><summary>Ответ</summary>

Не обязательная; можно включить валидацию.

</details>

**4. Что такое `_id`?**

<details><summary>Ответ</summary>

Уникальный идентификатор документа с индексом.

</details>

**5. Из чего состоит ObjectId?**

<details><summary>Ответ</summary>

Время, случайное значение, счётчик.

</details>

**6. Подвох: сортируется ли ObjectId строго по времени создания?**

<details><summary>Ответ</summary>

Не гарантированно: точность — секунда, клиенты и счётчики независимы.

</details>

**7. Предел документа?**

<details><summary>Ответ</summary>

16 МиБ.

</details>

**8. Чем коллекция отличается от таблицы?**

<details><summary>Ответ</summary>

Не задаёт фиксированный набор столбцов.

</details>

**9. Когда MongoDB подходит плохо?**

<details><summary>Ответ</summary>

Много произвольных соединений и строгая ссылочная целостность.

</details>

**10. Как хранить деньги?**

<details><summary>Ответ</summary>

`Decimal128`.

</details>

## Шпаргалка

```text
database -> collection -> document (BSON)
_id unique, ObjectId by default
16 MiB per document, 100 levels of nesting
types: string int long double decimal bool date objectId array object null
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Documents](https://www.mongodb.com/docs/manual/core/document/)
- [MongoDB Manual: BSON types](https://www.mongodb.com/docs/manual/reference/bson-types/)
- [MongoDB Manual: Limits and thresholds](https://www.mongodb.com/docs/manual/reference/limits/)
- [MongoDB Manual: ObjectId](https://www.mongodb.com/docs/manual/reference/method/ObjectId/)
