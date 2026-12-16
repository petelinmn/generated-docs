---
title: "Aggregation pipeline: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Aggregation pipeline: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Оптимизатор конвейера

Сервер переставляет стадии: `$match` продвигается перед `$sort` и `$project`, `$sort` + `$limit` объединяются в top-N. Индекс используется только для начальных стадий, пока документы не изменены.

```javascript
db.sales.createIndex({ day: 1 });
const e = db.sales.explain().aggregate([{ $sort: { day: 1 } }, { $match: { day: { $gte: ISODate("2026-02-01") } } }]);
const s = JSON.stringify(e);
print("uses index:", s.includes("IXSCAN"), "| SORT stage:", s.includes('"stage":"SORT"'))
```

```text
uses index: true | SORT stage: false
```

## Память

Стадия, накапливающая данные (`$group`, `$sort`), ограничена 100 МиБ и при превышении пишет на диск (`allowDiskUse` включён по умолчанию с 6.0). Итоговый документ не больше 16 МиБ — это касается и результата `$facet`.

## Справочник

| Стадия | Действие |
|---|---|
| `$match`, `$sort`, `$skip`, `$limit` | отбор и порядок |
| `$project`, `$set`, `$unset` | поля |
| `$group`, `$bucket`, `$count`, `$sortByCount` | агрегаты |
| `$unwind`, `$lookup`, `$graphLookup`, `$unionWith` | развёртывание и соединение |
| `$facet`, `$setWindowFields`, `$densify`, `$fill` | аналитика |
| `$merge`, `$out` | запись |

| Аккумулятор | Значение |
|---|---|
| `$sum`, `$avg`, `$min`, `$max` | числа |
| `$push`, `$addToSet` | массивы |
| `$first`, `$last`, `$topN` | позиции |

## Подвохи

### Подвох 1. `$match` после `$unwind`

Фильтр по исходному полю должен стоять раньше, иначе индекс не работает.

### Подвох 2. `$first` без `$sort`

Значение берётся в произвольном порядке.

### Подвох 3. `$lookup` в большом объёме

Без индекса по `foreignField` выполняется просмотр на каждый документ.

## Чек-лист code review

- [ ] `$match` как можно раньше
- [ ] Индекс под первые стадии и `$lookup`
- [ ] Учтены пустые массивы
- [ ] Перед `$first` есть `$sort`
- [ ] Результат не превышает 16 МиБ
- [ ] Тяжёлые отчёты материализуются

## Вопросы с собеседований

**1. Что такое конвейер?**

<details><summary>Ответ</summary>

Последовательность стадий преобразования.

</details>

**2. Чем `$project` отличается от `$set`?**

<details><summary>Ответ</summary>

`$set` добавляет поля, сохраняя остальные.

</details>

**3. Когда используется индекс?**

<details><summary>Ответ</summary>

На начальных `$match` и `$sort`.

</details>

**4. Что делает `$unwind`?**

<details><summary>Ответ</summary>

Документ на каждый элемент массива.

</details>

**5. Подвох: что с пустым массивом?**

<details><summary>Ответ</summary>

Документ исчезает без `preserveNullAndEmptyArrays`.

</details>

**6. `$merge` против `$out`?**

<details><summary>Ответ</summary>

Дополняет или заменяет коллекцию.

</details>

**7. Предел памяти стадии?**

<details><summary>Ответ</summary>

100 МиБ, затем диск.

</details>

**8. Аналог `HAVING`?**

<details><summary>Ответ</summary>

`$match` после `$group`.

</details>

**9. Можно ли `$lookup` по массиву?**

<details><summary>Ответ</summary>

Да, сопоставление идёт по элементам.

</details>

**10. Когда не нужен конвейер?**

<details><summary>Ответ</summary>

Простая выборка — `find`.

</details>

## Шпаргалка

```text
$match -> $unwind -> $group -> $sort -> $project
$lookup = left outer join, index foreignField
$facet, $setWindowFields, $merge/$out
explain() shows whether the first stages use an index
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Aggregation pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [MongoDB Manual: Pipeline stages](https://www.mongodb.com/docs/manual/reference/operator/aggregation-pipeline/)
- [MongoDB Manual: Pipeline optimization](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-optimization/)
- [MongoDB Manual: Pipeline limits](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-limits/)
