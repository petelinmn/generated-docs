---
title: "Квиз: Загрузка ресурсов"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Загрузка ресурсов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что по умолчанию блокирует первый показ?

- A) картинки
- B) CSS в `head`
- C) `defer`-скрипт
- D) `prefetch`

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Для чего `loading="lazy"`?

<details><summary>Ответ</summary>

Отложить загрузку того, что далеко от экрана.

</details>

## 3. 🟢 Нужен ли `lazy` главной картинке?

<details><summary>Ответ</summary>

Нет.

</details>

## 4. 🟢 Зачем `width` и `height` у `img`?

<details><summary>Ответ</summary>

Чтобы зарезервировать место.

</details>

## 5. 🟡 Какой подсказкой заранее открыть соединение с CDN?

<details><summary>Ответ</summary>

`preconnect`.

</details>

## 6. 🟡 Выберите верное

- [ ] A) `preload` исполняет скрипт.
- [ ] B) `preload` требует `as`.
- [ ] C) `media="print"` не блокирует отрисовку экрана.
- [ ] D) `@import` ускоряет загрузку стилей.

<details><summary>Ответ</summary>

**B, C.**

</details>

## 7. 🟡 Найдите ошибку: `<link rel="preload" href="t.woff2" as="font">`

<details><summary>Ответ</summary>

Нет `crossorigin`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как загрузить модуль только по нажатию?

<details><summary>Ответ</summary>

`await import(...)`.

</details>

## 9. 🔴 Что такое `103 Early Hints`?

<details><summary>Ответ</summary>

Предварительный ответ с подсказками до основного.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как уменьшить время до первого показа?

<details><summary>Ключевые пункты ответа</summary>

- меньше блокирующих ресурсов и короче цепочка;
- быстрый ответ сервера, сжатие, кэш;
- подсказки после измерения.

</details>
