---
title: "Индексы: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Индексы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## B-дерево

Индекс — отсортированная структура «значения полей → документ». Поэтому по префиксу составного индекса искать можно (`{a, b}` годится для `a`), а по одному `b` — нет. Направления важны при сортировке по нескольким полям: `{a: 1, b: -1}` обслуживает `{a: 1, b: -1}` и `{a: -1, b: 1}`.

## Цена индексов

Каждая вставка и изменение индексированного поля обновляют все индексы, а в коллекции их не больше 64. Неиспользуемые находит `$indexStats`. Скрыть индекс перед удалением можно `hideIndex`.

## TTL

Фоновый поток раз в минуту удаляет просроченные документы, поэтому удаление не мгновенное.

## Справочник

| Вид | Пример |
|---|---|
| одиночный, составной | `{a: 1}`, `{a: 1, b: -1}` |
| multikey | по полю-массиву (создаётся сам) |
| unique, sparse, partial | параметры `createIndex` |
| TTL | `expireAfterSeconds` |
| hashed | `{a: "hashed"}` |
| text, 2dsphere, wildcard | `"text"`, `"2dsphere"`, `{"$**": 1}` |
| команды | `getIndexes`, `dropIndex`, `hideIndex`, `$indexStats` |

## Подвохи

### Подвох 1. Два массива в составном индексе

Multikey-индекс не может включать два поля-массива одного документа.

### Подвох 2. Partial без условия в запросе

Индекс не используется, даже если поля совпадают.

### Подвох 3. TTL на поле не типа date

Документ не удалится; поле должно быть датой или массивом дат.

## Чек-лист code review

- [ ] Индекс под каждый частый запрос
- [ ] Порядок полей по ESR
- [ ] Нет дублирующих префиксов
- [ ] Проверено `explain`
- [ ] Неиспользуемые удалены
- [ ] Уникальность задана индексом

## Вопросы с собеседований

**1. Что такое ESR?**

<details><summary>Ответ</summary>

Равенство, сортировка, диапазон.

</details>

**2. Что такое покрывающий запрос?**

<details><summary>Ответ</summary>

Все данные из индекса.

</details>

**3. Что такое multikey?**

<details><summary>Ответ</summary>

Индекс по элементам массива.

</details>

**4. Чем partial отличается от sparse?**

<details><summary>Ответ</summary>

Условие любое против «поле существует».

</details>

**5. Подвох: поможет ли `{a, b}` запросу по `b`?**

<details><summary>Ответ</summary>

Нет, только по префиксу.

</details>

**6. Как работает TTL?**

<details><summary>Ответ</summary>

Фоновое удаление просроченных раз в минуту.

</details>

**7. Зачем `hint`?**

<details><summary>Ответ</summary>

Принудить индекс при сравнении.

</details>

**8. Сколько индексов можно?**

<details><summary>Ответ</summary>

До 64 на коллекцию.

</details>

**9. Чем плохи лишние индексы?**

<details><summary>Ответ</summary>

Замедляют запись и занимают память.

</details>

**10. Что значит стадия `SORT`?**

<details><summary>Ответ</summary>

Сортировка в памяти, не из индекса.

</details>

## Шпаргалка

```text
ESR: equality, sort, range
explain("executionStats"): keys/docs examined vs returned
prefix rule; covered = no FETCH; TTL runs every 60 s
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Indexes](https://www.mongodb.com/docs/manual/indexes/)
- [MongoDB Manual: ESR guideline](https://www.mongodb.com/docs/manual/tutorial/equality-sort-range-guideline/)
- [MongoDB Manual: TTL indexes](https://www.mongodb.com/docs/manual/core/index-ttl/)
- [MongoDB Manual: Partial indexes](https://www.mongodb.com/docs/manual/core/index-partial/)
