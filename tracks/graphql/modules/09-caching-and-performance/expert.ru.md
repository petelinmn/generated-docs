---
title: "Кеширование и производительность: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Кеширование и производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Инвалидация

По времени проста; по событиям точна, но требует знать, в каких ответах объект (теги или surrogate keys).

## Отложенная выдача

`@defer` и `@stream` присылают медленные части позже; это предложение, ещё не вошедшее в стабильную спецификацию.

> ⚠️ Проверить: статус и синтаксис зависят от версии сервера; не запускалось.

## Подвохи

- Кеш клиента объединяет объекты с одинаковым `id` одного типа.
- Ответ с `errors` кешировать опасно.
- Длинный `GET` может упереться в предел длины адреса.

## Компромиссы

Свежесть против нагрузки.

## Code review

Плохо:

```js
const key = query;
if (cache.has(key)) return cache.get(key);
```

Замечания: не учитываются переменные и пользователь: покупателю уйдёт чужой заказ.

Лучше: ключ из хеша, переменных и области доступа; личные ответы не кешировать общим кешем.

## Чек-лист code review

- Что входит в ключ кеша?
- Как сбрасывается?
- Есть ли предел размера?
- Есть ли измерения до и после?

## Вопросы с собеседований

**1. Почему HTTP-кеш сложен?**

<details><summary>Ответ</summary>

Один адрес и `POST`.

</details>

**2. Что такое persisted query?**

<details><summary>Ответ</summary>

Запрос по хешу.

</details>

**3. APQ против доверенных документов?**

<details><summary>Ответ</summary>

Регистрация на лету против списка сборки.

</details>

**4. Нормализованный кеш?**

<details><summary>Ответ</summary>

Объекты по типу и id.

</details>

**5. Что кешировать на сервере?**

<details><summary>Ответ</summary>

Документы и данные.

</details>

**6. Кеш DataLoader — это кеш приложения?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Как обновить клиент после мутации?**

<details><summary>Ответ</summary>

Вернуть объект с id.

</details>

**8. Когда `GET`?**

<details><summary>Ответ</summary>

Чтение по хешу.

</details>

**9. Что измерять?**

<details><summary>Ответ</summary>

Время полей и запросы к базе.

</details>

**10. Риск общего кеша?**

<details><summary>Ответ</summary>

Чужие данные.

</details>

## Шпаргалка

- Хеш + `GET` для публичного; ключ всегда с переменными.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [MDN: Cache-Control](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Cache-Control)
- [OpenTelemetry semantic conventions: GraphQL](https://opentelemetry.io/docs/specs/semconv/graphql/)
