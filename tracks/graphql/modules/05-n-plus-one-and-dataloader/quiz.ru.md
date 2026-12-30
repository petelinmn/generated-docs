---
title: "Квиз: N+1 и DataLoader"
lang: ru
track: graphql
kind: module
doc: quiz
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# Квиз: N+1 и DataLoader

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько запросов сделал наивный вариант за авторами?

<details><summary>Ответ</summary>

Пять.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 А с загрузчиком?

<details><summary>Ответ</summary>

Один.

</details>

## 3. 🟢 Почему в `IN` только 1 и 2?

<details><summary>Ответ</summary>

Кеш по ключу.

</details>

## 4. 🟢 Что принимает пакетная функция?

<details><summary>Ответ</summary>

Массив ключей.

</details>

## 5. 🟡 В каком порядке возвращать?

<details><summary>Ответ</summary>

В порядке ключей.

</details>

## 6. 🟡 Где создавать загрузчик?

<details><summary>Ответ</summary>

На каждый запрос.

</details>

## 7. 🟡 Что делает `maxBatchSize`?

<details><summary>Ответ</summary>

Ограничивает пакет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: вернуть строки базы как есть

<details><summary>Ответ</summary>

Нарушен порядок.

</details>

## 9. 🔴 Почему `await` в цикле мешает?

<details><summary>Ответ</summary>

Ключи уходят по одному.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как защитить исправление от регресса?

<details><summary>Ответ</summary>

Тест, считающий запросы.

</details>
