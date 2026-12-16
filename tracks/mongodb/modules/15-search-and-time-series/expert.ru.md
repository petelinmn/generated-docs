---
title: "Поиск и временные ряды: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Поиск и временные ряды: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Корзины

Измерения с одинаковым `metaField` и близким временем складываются в один документ и сжимаются по столбцам. Выбирайте `metaField` с неизменяемыми признаками источника; меняющееся значение в нём дробит корзины. Старые данные удаляет `expireAfterSeconds`.

## Ограничения text-индекса

Один text-индекс на коллекцию, один язык на документ, нет опечаток и автодополнения. Когда это нужно — Atlas Search (на Lucene) или отдельный поисковый движок.

## Справочник

| Параметр time series | Смысл |
|---|---|
| `timeField` | время измерения (обязателен) |
| `metaField` | источник |
| `granularity` | `seconds`, `minutes`, `hours` |
| `bucketMaxSpanSeconds` | свой размер корзины |
| `expireAfterSeconds` | срок хранения |

| Поиск | Где |
|---|---|
| `$text` | любой сервер |
| `$regex` | любой сервер, без релевантности |
| `$search` | Atlas Search |
| `$vectorSearch` | Atlas Vector Search |

## Подвохи

### Подвох 1. Высококардинальный `metaField`

Почти каждая точка — новая корзина, выгода исчезает.

### Подвох 2. `$text` в середине конвейера

Должен быть в первой стадии `$match`.

### Подвох 3. Поиск по части слова

`$text` ищет слова, а не подстроки.

## Чек-лист code review

- [ ] `metaField` неизменяемый
- [ ] Гранулярность соответствует частоте
- [ ] Задан срок хранения
- [ ] Поиск выбран по требованиям
- [ ] Релевантность проверена на реальных запросах
- [ ] Векторный индекс совпадает с моделью эмбеддингов

## Вопросы с собеседований

**1. Что такое time series коллекция?**

<details><summary>Ответ</summary>

Оптимизированное хранение измерений по корзинам.

</details>

**2. Что такое `metaField`?**

<details><summary>Ответ</summary>

Описание источника данных.

</details>

**3. Как удалять старое?**

<details><summary>Ответ</summary>

`expireAfterSeconds`.

</details>

**4. Сколько text-индексов можно?**

<details><summary>Ответ</summary>

Один на коллекцию.

</details>

**5. Что делает стемминг?**

<details><summary>Ответ</summary>

Приводит слова к основе.

</details>

**6. Подвох: ищет ли `$text` подстроку?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Чем Atlas Search лучше?**

<details><summary>Ответ</summary>

Релевантность, опечатки, автодополнение, фасеты.

</details>

**8. Что такое векторный поиск?**

<details><summary>Ответ</summary>

Поиск ближайших эмбеддингов.

</details>

**9. Когда нужен отдельный движок?**

<details><summary>Ответ</summary>

Сложный поиск и аналитика большого объёма.

</details>

**10. Как агрегировать по времени?**

<details><summary>Ответ</summary>

`$dateTrunc` и `$group`.

</details>

## Шпаргалка

```text
createCollection(..., {timeseries: {timeField, metaField, granularity}})
text index: one per collection; $text + textScore
$search / $vectorSearch need mongot (Atlas)
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Time series collections](https://www.mongodb.com/docs/manual/core/timeseries-collections/)
- [MongoDB Manual: Text indexes](https://www.mongodb.com/docs/manual/core/indexes/index-types/index-text/)
- [MongoDB Docs: Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/)
- [MongoDB Docs: Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
