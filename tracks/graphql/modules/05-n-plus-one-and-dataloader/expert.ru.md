---
title: "N+1 и DataLoader: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# N+1 и DataLoader: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как планируется пакет

По умолчанию DataLoader откладывает отправку через `process.nextTick` после очереди промисов, поэтому объединяет все `load` одного шага выполнения. Свой планировщик задаётся `batchScheduleFn`.

## Глубина

Каждый уровень дерева даёт свой пакет: список → авторы → их города = три запроса независимо от числа элементов.

## Подвохи

- Разная глубина полей с одним загрузчиком может дать несколько пакетов.
- Кеш хранит промис, в том числе отклонённый, пока его не очистить.
- Пакет с проверкой прав должен учитывать пользователя из context.

## Компромиссы

Меньше запросов против больших `IN` и памяти.

## Code review

Плохо:

```js
async ids => db.query('SELECT * FROM authors WHERE id IN (?)', [ids])
```

Замечания: порядок и пропуски строк не совпадают с ключами: отзывы получат чужих авторов.

Лучше: разложить строки по `Map` и вернуть `ids.map(...)`.

## Чек-лист code review

- Есть ли загрузчик у каждой связи в списках?
- Результат в порядке ключей?
- Загрузчик на запрос?
- Есть ли тест на число запросов?

## Вопросы с собеседований

**1. Что такое N+1?**

<details><summary>Ответ</summary>

Запрос на список плюс по запросу на элемент.

</details>

**2. Почему GraphQL к ней склонен?**

<details><summary>Ответ</summary>

Резолверы независимы.

</details>

**3. Что делает DataLoader?**

<details><summary>Ответ</summary>

Пакетирует и кеширует.

</details>

**4. Контракт пакетной функции?**

<details><summary>Ответ</summary>

Та же длина и порядок.

</details>

**5. Где создавать загрузчик?**

<details><summary>Ответ</summary>

В context запроса.

</details>

**6. Это кеш приложения?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Один ко многим?**

<details><summary>Ответ</summary>

Вернуть массив массивов.

</details>

**8. Сколько запросов на три уровня?**

<details><summary>Ответ</summary>

Три.

</details>

**9. Что после мутации?**

<details><summary>Ответ</summary>

`clear` ключа.

</details>

**10. Есть ли N+1 в REST и ORM?**

<details><summary>Ответ</summary>

Да, особенно в ORM.

</details>

## Шпаргалка

- Связь в списке → загрузчик на запрос.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [DataLoader API](https://github.com/graphql/dataloader#api)
