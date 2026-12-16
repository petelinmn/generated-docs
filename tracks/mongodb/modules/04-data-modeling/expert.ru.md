---
title: "Моделирование данных: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Моделирование данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Цена дублирования

Копия имени в тысячах документов при переименовании требует `updateMany`, и он не атомарен. Решайте, какие копии исторические (менять нельзя), а какие кэш (обновлять асинхронно, например через [change streams](../11-change-streams/overview.ru.md)).

## Целостность ссылок

Внешних ключей нет: ссылка на удалённый документ возможна. За неё отвечают приложение, транзакции или фоновая проверка.

## Много связей

Для «многие ко многим» храните массив идентификаторов на той стороне, где он небольшой, или отдельную коллекцию связей с индексами по обоим полям.

## Справочник

| Паттерн | Когда |
|---|---|
| embed | часть агрегата |
| reference | независимая сущность |
| extended reference | копия нескольких полей для чтения |
| subset | нужны только свежие элементы |
| bucket | поток мелких записей |
| computed | дорогой агрегат на чтении |
| outlier | несколько документов с огромными массивами |
| schema versioning | изменение формы документов |
| polymorphic | разные виды в одной коллекции |

## Подвохи

### Подвох 1. Перенос реляционной модели

Коллекция на каждую таблицу и `$lookup` везде — худшее из двух миров.

### Подвох 2. Всё в одном документе

Растущие массивы, конфликты записи и 16 МиБ.

### Подвох 3. Снимок против ссылки

Если цена в заказе ссылается на текущий товар, старые счета изменятся.

## Чек-лист code review

- [ ] Схема выведена из запросов
- [ ] Массивы имеют предел
- [ ] Дубли помечены как история или кэш
- [ ] Есть способ обновить копии
- [ ] Размер документа далёк от 16 МиБ
- [ ] Ссылки проверяются приложением

## Вопросы с собеседований

**1. Когда вкладывать?**

<details><summary>Ответ</summary>

Читается вместе, мало и не растёт.

</details>

**2. Когда ссылаться?**

<details><summary>Ответ</summary>

Растёт без предела или живёт отдельно.

</details>

**3. Что такое subset-паттерн?**

<details><summary>Ответ</summary>

Держать в документе только нужную часть.

</details>

**4. Что такое bucket?**

<details><summary>Ответ</summary>

Группировка мелких записей в документы.

</details>

**5. Есть ли внешние ключи?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Подвох: дубли всегда плохо?**

<details><summary>Ответ</summary>

Нет, исторические копии и кэш для чтения — нормальны.

</details>

**7. Что такое extended reference?**

<details><summary>Ответ</summary>

Ссылка плюс копия полей.

</details>

**8. Чем плох большой массив?**

<details><summary>Ответ</summary>

Перезапись документа, индекс multikey, предел размера.

</details>

**9. Как смоделировать многие ко многим?**

<details><summary>Ответ</summary>

Массив id или коллекция связей.

</details>

**10. Что решает схему?**

<details><summary>Ответ</summary>

Шаблоны доступа и объёмы.

</details>

## Шпаргалка

```text
model for the queries; together on read -> together on disk
embed: owned, bounded; reference: independent, unbounded
patterns: subset, bucket, computed, extended reference, outlier
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Schema design patterns](https://www.mongodb.com/docs/manual/data-modeling/design-patterns/)
- [MongoDB Manual: $lookup](https://www.mongodb.com/docs/manual/reference/operator/aggregation/lookup/)
