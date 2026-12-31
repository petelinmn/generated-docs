---
title: "Квиз: 03 · Middleware"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# Квиз: 03 · Middleware

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что получает функция `from_fn` кроме запроса?

<details>
<summary>Ответ</summary>


`Next`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `.layer(a).layer(b)`: кто внешний?

- A) `a`
- B) `b`
- C) порядок не определён
- D) оба параллельно

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как не вызвать обработчик?

<details>
<summary>Ответ</summary>


Вернуть ответ без `next.run`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как обработчик получает данные от middleware?

<details>
<summary>Ответ</summary>


`Extension`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Неизвестный путь при `route_layer` с проверкой?

<details>
<summary>Ответ</summary>


404. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что происходит с обработчиком при таймауте?

<details>
<summary>Ответ</summary>


Его будущее уничтожается. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Какой статус даёт лимит тела?

<details>
<summary>Ответ</summary>


413. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Что реализует `Layer`?

<details>
<summary>Ответ</summary>


Построение сервиса из внутреннего. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `route_layer` на пустом маршрутизаторе?

<details>
<summary>Ответ</summary>


Паника. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Можно ли слоем `Router::layer` переписать путь до выбора маршрута?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
