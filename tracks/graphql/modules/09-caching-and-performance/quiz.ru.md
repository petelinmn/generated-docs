---
title: "Квиз: Кеширование и производительность"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: Кеширование и производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что отправляют вместо текста?

<details><summary>Ответ</summary>

Хеш.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что ответил сервер на неизвестный хеш?

<details><summary>Ответ</summary>

`PersistedQueryNotFound`.

</details>

## 3. 🟢 Сколько раз разобран запрос?

<details><summary>Ответ</summary>

Один.

</details>

## 4. 🟢 Зачем проверять хеш?

<details><summary>Ответ</summary>

Против подмены.

</details>

## 5. 🟡 Где объекты кешируются по `id`?

<details><summary>Ответ</summary>

В клиенте.

</details>

## 6. 🟡 Что должна вернуть мутация?

<details><summary>Ответ</summary>

Изменённый объект с `id`.

</details>

## 7. 🟡 Что делает `stripIgnoredCharacters`?

<details><summary>Ответ</summary>

Убирает лишние символы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: ключ без переменных

<details><summary>Ответ</summary>

Чужие ответы.

</details>

## 9. 🔴 Защищает ли APQ от произвольных запросов?

<details><summary>Ответ</summary>

Нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спланируйте кеш главной страницы

<details><summary>Ответ</summary>

Доверенный запрос, `GET`, CDN с коротким сроком, кеш данных.

</details>
