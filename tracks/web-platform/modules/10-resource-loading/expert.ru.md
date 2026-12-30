---
title: "Загрузка ресурсов: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Загрузка ресурсов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Приоритеты в Chromium

Документ и стили — самые высокие; шрифты и скрипты в `head` — высокие; картинки по умолчанию низкие и повышаются, когда оказываются в видимой области; `async`/`defer` — низкие. `fetchpriority` сдвигает в пределах типа. Это поведение реализации, а не стандарта, и оно меняется между версиями.

## Ранние подсказки

Статус `103 Early Hints` позволяет серверу прислать `Link: <...>; rel=preload` до готового ответа.

## Кэш и повторные визиты

Ресурс из HTTP-кэша не требует сети; имена файлов с хэшем содержимого позволяют кэшировать их надолго.

## Справочник `as`

| `as` | Ресурс |
|---|---|
| `style` | CSS |
| `script` | классический скрипт |
| `font` | шрифт |
| `image` | картинка |
| `fetch` | данные для `fetch` |

## Подвохи

- Неиспользованный `preload` вызывает предупреждение в консоли.
- Порог ленивой загрузки зависит от браузера и скорости сети: «за экраном» не значит «не загрузится».
- Картинку из CSS `background` нельзя сделать ленивой атрибутом.
- `async`-скрипт может блокировать разбор на время выполнения.
- Preload scanner не видит ресурсов, добавляемых скриптом.

## Компромиссы и альтернативы

Встраивание ресурсов в HTML убирает запрос ценой кэширования. Серверный рендеринг раньше показывает содержимое, но увеличивает время ответа. CDN сокращает расстояние до пользователя.

## Code review

Плохо:

```html
<head>
  <script src="https://example.com/analytics.js"></script>
  <link rel="preload" href="a.jpg"><link rel="preload" href="b.jpg">
</head>
<body><img src="hero.jpg" loading="lazy"></body>
```

Замечания: чужой скрипт блокирует страницу; `preload` без `as` и не для главной картинки; главная картинка отложена и без размеров.

Лучше:

```html
<head><script src="https://example.com/analytics.js" async></script></head>
<body><img src="hero.jpg" width="800" height="400" fetchpriority="high" alt="Green tea"></body>
```

## Чек-лист code review

- Что блокирует первый показ и необходимо ли это?
- Не ленива ли главная картинка?
- Обоснован ли каждый `preload`?
- Есть ли размеры у картинок?
- Не подключён ли чужой скрипт синхронно?

## Вопросы с собеседований

**1. Почему CSS блокирует отрисовку?**

<details><summary>Ответ</summary>

Чтобы не показать неоформленную страницу.

</details>

**2. `preload` против `prefetch`?**

<details><summary>Ответ</summary>

Для этой страницы сейчас против для следующей потом.

</details>

**3. Что делает `preconnect`?**

<details><summary>Ответ</summary>

DNS, TCP и TLS заранее.

</details>

**4. Когда вреден `lazy`?**

<details><summary>Ответ</summary>

На картинках первого экрана.

</details>

**5. Зачем `crossorigin` у preload шрифта?**

<details><summary>Ответ</summary>

Режим запроса должен совпасть, иначе повторная загрузка.

</details>

**6. Что такое preload scanner?**

<details><summary>Ответ</summary>

Ранний просмотр HTML для запуска загрузок.

</details>

**7. Что такое критический путь рендеринга?**

<details><summary>Ответ</summary>

Ресурсы и шаги, без которых нет первого показа.

</details>

**8. Как разбить код?**

<details><summary>Ответ</summary>

Динамический `import()`.

</details>

**9. Что меняет HTTP/2?**

<details><summary>Ответ</summary>

Мультиплексирование: много запросов в одном соединении.

</details>

**10. Почему плох `@import` в CSS?**

<details><summary>Ответ</summary>

Удлиняет цепочку запросов.

</details>

**11. Как узнать, был ли ответ из кэша?**

<details><summary>Ответ</summary>

`transferSize` равен 0, пометка в Network.

</details>

## Шпаргалка

- Стили раньше, скрипты `defer`, картинки `lazy` — кроме первого экрана.

## Связанные материалы

- [HTTP-кэш и service worker](../16-caching-and-service-workers/overview.ru.md)

## Источники

- [web.dev: Resource hints](https://web.dev/learn/performance/resource-hints)
- [RFC 8297: Early Hints](https://www.rfc-editor.org/rfc/rfc8297)
