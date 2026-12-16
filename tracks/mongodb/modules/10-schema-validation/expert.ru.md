---
title: "Валидация схемы и её эволюция: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Валидация схемы и её эволюция: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Когда проверка выполняется

Только при вставке и обновлении, не при чтении. Изменение validator не проверяет старые данные — это делают запросом, как выше. Обойти проверку может клиент с правом `bypassDocumentValidation`.

## Стратегии эволюции

| Стратегия | Суть |
|---|---|
| lazy | приводить документ при чтении/записи |
| batch | обновить всё пакетами с паузами |
| dual write | писать оба поля до перехода всех читателей |
| версия в документе | поле `schemaVersion` и код на каждую версию |

Порядок при изменении, ломающем читателей: сначала код, читающий обе формы, затем запись новой формы, затем миграция, затем удаление старой.

## Справочник

| Параметр | Значения |
|---|---|
| `validator` | `$jsonSchema` и/или выражения запроса |
| `validationLevel` | `strict` (по умолчанию), `moderate`, `off` |
| `validationAction` | `error` (по умолчанию), `warn`, `errorAndLog` |
| ключевые слова | `bsonType`, `required`, `properties`, `enum`, `minimum`, `pattern`, `items`, `additionalProperties` |

## Подвохи

### Подвох 1. `additionalProperties: false` без `_id`

Вставка упадёт: `_id` тоже свойство, опишите его.

### Подвох 2. `int` против `double`

`age: 30` из `mongosh` — `int`, но из другого клиента может прийти `double` или `long`; перечислите допустимые типы.

### Подвох 3. `warn` навсегда

Предупреждения в логе никто не читает; перейдите к `error`.

## Чек-лист code review

- [ ] Обязательные поля и типы заданы
- [ ] Уровень и действие выбраны осознанно
- [ ] Старые данные проверены запросом
- [ ] Изменения совместимы с действующим кодом
- [ ] Миграция идёт пакетами
- [ ] Есть `schemaVersion` при нескольких формах

## Вопросы с собеседований

**1. Есть ли в MongoDB проверка схемы?**

<details><summary>Ответ</summary>

Да, validator.

</details>

**2. Уровни проверки?**

<details><summary>Ответ</summary>

`strict`, `moderate`, `off`.

</details>

**3. Действия?**

<details><summary>Ответ</summary>

`error`, `warn`, `errorAndLog`.

</details>

**4. Проверяются ли старые документы при добавлении правил?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Подвох: что делает `moderate` с плохим старым документом?**

<details><summary>Ответ</summary>

Разрешает обновления, не проверяя его.

</details>

**6. Как найти нарушителей?**

<details><summary>Ответ</summary>

`$nor` с `$jsonSchema`.

</details>

**7. Как переименовать поле без простоя?**

<details><summary>Ответ</summary>

Поэтапно: читать оба, писать новое, мигрировать, удалить.

</details>

**8. Где ещё проверять?**

<details><summary>Ответ</summary>

В приложении.

</details>

**9. Что такое schema versioning?**

<details><summary>Ответ</summary>

Номер формы в документе.

</details>

**10. Заменяет ли validator индексы уникальности?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

```text
createCollection(..., { validator: { $jsonSchema } })
collMod to change; strict | moderate; error | warn
audit: find({ $nor: [ {$jsonSchema} ] })
evolve: read both -> write new -> backfill -> drop old
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Schema validation](https://www.mongodb.com/docs/manual/core/schema-validation/)
- [MongoDB Manual: $jsonSchema](https://www.mongodb.com/docs/manual/reference/operator/query/jsonSchema/)
- [MongoDB Manual: Specify validation level](https://www.mongodb.com/docs/manual/core/schema-validation/specify-validation-level/)
- [MongoDB Manual: Updates with aggregation pipeline](https://www.mongodb.com/docs/manual/tutorial/update-documents-with-aggregation-pipeline/)
