---
title: "Запросы: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Запросы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как работает курсор

`find` возвращает курсор; сервер отдаёт документы пачками (первая — 101 документ, дальше до 16 МиБ на пачку, размер задаёт `batchSize`). Неактивный курсор закрывается сервером через 10 минут. Чтение не является снимком: при параллельной записи документ может встретиться дважды или не встретиться, если не использовать транзакцию или `snapshot` read concern.

## Где выполняется фильтр

Без подходящего индекса сервер просматривает всю коллекцию (`COLLSCAN`) — см. [планы запросов](../07-query-plans/overview.ru.md). Отрицания `$ne`, `$nin` и регулярные выражения без якоря `^` плохо используют индекс.

## Справочник

| Операторы | Назначение |
|---|---|
| `$eq $ne $gt $gte $lt $lte $in $nin` | сравнение |
| `$and $or $nor $not` | логика |
| `$exists $type` | наличие и тип |
| `$regex $expr $mod` | шаблоны и выражения |
| `$all $elemMatch $size` | массивы |

| Проекция | Действие |
|---|---|
| `{a: 1}` | только `a` и `_id` |
| `{a: 0}` | всё, кроме `a` |
| `{arr: {$slice: 2}}` | первые элементы |
| `{arr: {$elemMatch: …}}` | первый подходящий элемент |

## Подвохи

### Подвох 1. Условия на массив без `$elemMatch`

Разные элементы могут выполнить разные условия, как выше.

### Подвох 2. `$size` только на точное число

Для «больше N» проверяйте `"arr.N": {$exists: true}`.

### Подвох 3. Порядок без сортировки

Без `sort` порядок не определён; на сегодняшнем наборе может совпасть случайно.

## Чек-лист code review

- [ ] Связанные условия на элементы — через `$elemMatch`
- [ ] Сортировка однозначна
- [ ] Пагинация по ключу для больших наборов
- [ ] Проекция ограничивает поля
- [ ] Операторы из ввода пользователя не подставляются
- [ ] Для запроса есть индекс

## Вопросы с собеседований

**1. Что делает `$elemMatch`?**

<details><summary>Ответ</summary>

Требует, чтобы один элемент выполнял все условия.

</details>

**2. Чем плох большой `skip`?**

<details><summary>Ответ</summary>

Читает и отбрасывает пропущенное.

</details>

**3. Как устроена keyset-пагинация?**

<details><summary>Ответ</summary>

Фильтр по значениям последнего элемента.

</details>

**4. Что такое проекция?**

<details><summary>Ответ</summary>

Выбор возвращаемых полей.

</details>

**5. Можно ли смешать включение и исключение полей?**

<details><summary>Ответ</summary>

Нет, кроме `_id`.

</details>

**6. Подвох: `{tags: "a"}` — что найдёт?**

<details><summary>Ответ</summary>

Документы, где `tags` равно `"a"` или массив содержит `"a"`.

</details>

**7. Что такое инъекция операторов?**

<details><summary>Ответ</summary>

Подстановка объекта вроде `{$ne: null}` вместо строки.

</details>

**8. Сколько документов в первой пачке?**

<details><summary>Ответ</summary>

101 по умолчанию.

</details>

**9. Когда `COLLSCAN`?**

<details><summary>Ответ</summary>

Нет подходящего индекса.

</details>

**10. Как искать без учёта регистра?**

<details><summary>Ответ</summary>

Regex с `i` или collation с индексом.

</details>

## Шпаргалка

```text
{field: {$gt: 5}}   {$or: [...]}   {tags: "x"} matches array element
$elemMatch: one element satisfies all
sort + tie-breaker; keyset pagination instead of skip
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Query documents](https://www.mongodb.com/docs/manual/tutorial/query-documents/)
- [MongoDB Manual: Query an array](https://www.mongodb.com/docs/manual/tutorial/query-arrays/)
- [MongoDB Manual: $elemMatch](https://www.mongodb.com/docs/manual/reference/operator/query/elemMatch/)
- [MongoDB Manual: cursor.sort](https://www.mongodb.com/docs/manual/reference/method/cursor.sort/)
