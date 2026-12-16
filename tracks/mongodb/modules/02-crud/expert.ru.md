---
title: "CRUD: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# CRUD: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Атомарность

Операция над **одним** документом атомарна, включая вложенные массивы. `updateMany` меняет документы по одному: читатели могут видеть часть изменений, а ошибка на середине не откатывает сделанное. Для «всё или ничего» нужны [транзакции](../08-transactions-and-consistency/overview.ru.md) или модель, где связанное лежит в одном документе.

## Результат записи

Ответ зависит от [write concern](../08-transactions-and-consistency/overview.ru.md): в replica set по умолчанию `majority`. Драйверы по умолчанию повторяют одиночные записи после сетевого сбоя (retryable writes) — сервер не применит их дважды.

## Справочник

| Оператор | Действие |
|---|---|
| `$set`, `$unset` | задать или удалить поле |
| `$inc`, `$mul`, `$min`, `$max` | арифметика |
| `$rename` | переименовать поле |
| `$push`, `$addToSet`, `$pull`, `$pop` | массивы |
| `$each`, `$slice`, `$sort` | модификаторы `$push` |
| `$currentDate` | время сервера |
| `$setOnInsert` | только при upsert-вставке |

| Метод | Изменяет |
|---|---|
| `updateOne` / `updateMany` | один / все |
| `replaceOne` | весь документ, кроме `_id` |
| `findOneAndUpdate` | один и возвращает его |
| `bulkWrite` | пачку разных операций |

## Подвохи

### Подвох 1. Обновление без операторов

`updateOne(filter, {age: 1})` отклоняется: нужны операторы или `replaceOne`.

### Подвох 2. Пустой фильтр в `deleteMany`

`deleteMany({})` удаляет всё. Проверяйте фильтр из пользовательского ввода.

### Подвох 3. Upsert без уникального индекса

Два одновременных upsert по неиндексированному полю могут вставить два документа.

## Чек-лист code review

- [ ] Операторы вместо перезаписи
- [ ] Условие и изменение в одной операции
- [ ] Фильтр не бывает случайно пустым
- [ ] Upsert опирается на уникальный индекс
- [ ] Результат (`matchedCount`) проверяется
- [ ] Проекция не тянет лишнее

## Вопросы с собеседований

**1. Чем `updateOne` отличается от `replaceOne`?**

<details><summary>Ответ</summary>

Операторы меняют поля, replace заменяет документ.

</details>

**2. Что такое upsert?**

<details><summary>Ответ</summary>

Обновить или вставить.

</details>

**3. Атомарно ли обновление?**

<details><summary>Ответ</summary>

Одного документа — да.

</details>

**4. Атомарен ли `updateMany` целиком?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Как избежать гонки при списании?**

<details><summary>Ответ</summary>

Условие в фильтре и `$inc`.

</details>

**6. Что делает `$addToSet`?**

<details><summary>Ответ</summary>

Добавляет элемент, если его нет.

</details>

**7. Подвох: что вернёт `updateOne`, если ничего не найдено?**

<details><summary>Ответ</summary>

Успех с `matchedCount: 0`, без ошибки.

</details>

**8. Что такое `ordered: false`?**

<details><summary>Ответ</summary>

Продолжать пачку после ошибки.

</details>

**9. Что такое retryable writes?**

<details><summary>Ответ</summary>

Безопасный повтор записи драйвером.

</details>

**10. Как получить документ после изменения?**

<details><summary>Ответ</summary>

`findOneAndUpdate` с `returnDocument`.

</details>

## Шпаргалка

```text
insertOne/Many  find/findOne  updateOne/Many  replaceOne  deleteOne/Many
$set $inc $push $addToSet $pull $unset $setOnInsert
single document = atomic; condition in the filter prevents races
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: CRUD operations](https://www.mongodb.com/docs/manual/crud/)
- [MongoDB Manual: Update operators](https://www.mongodb.com/docs/manual/reference/operator/update/)
- [MongoDB Manual: Atomicity and transactions](https://www.mongodb.com/docs/manual/core/write-operations-atomicity/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
