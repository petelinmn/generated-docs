---
title: "04 · chi, Gin и Echo: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 04-routers-and-frameworks
part: 1
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# 04 · chi, Gin и Echo: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Как устроена маршрутизация

`ServeMux` выбирает самый конкретный шаблон и паникует при регистрации конфликтующих. chi, Gin и Echo строят префиксное дерево путей: поиск зависит от длины пути, а не от числа маршрутов.

## Контекст

`gin.Context` и `echo.Context` берутся из пула и переиспользуются после ответа. Ссылка на них в фоновой горутине указывает на чужой запрос. Отмену запроса несёт `c.Request.Context()` (Gin) и `c.Request().Context()` (Echo).

## Подвохи

- `Use` после объявления маршрутов: chi паникует, Gin применит только к объявленным позже.
- Gin доверяет всем прокси при разборе `X-Forwarded-For`, пока не вызван `SetTrustedProxies`: `ClientIP` можно подделать.
- Значения `c.Set` не типизированы; общие данные удобнее класть в `context.Context` своими ключами.
- `middleware.RealIP` в chi доверяет заголовкам клиента; перед сервисом должен стоять прокси, который их перезаписывает.
- Echo 5 несовместим с 4: обработчик принимает `*echo.Context`, примеры из старых статей не соберутся.

## Вопросы с собеседований

<details>
<summary>Что такое маршрутизатор в терминах `net/http`?</summary>


`Handler`, выбирающий другой `Handler`.


</details>

<details>
<summary>Что умеет `ServeMux` с Go 1.22?</summary>


Методы и параметры в шаблонах.


</details>

<details>
<summary>Главное отличие chi от Gin?</summary>


chi сохраняет стандартные сигнатуры.


</details>

<details>
<summary>Что даёт возврат `error` из обработчика?</summary>


Единую обработку ошибок.


</details>

<details>
<summary>Почему нельзя хранить `gin.Context`?</summary>


Он переиспользуется.


</details>

<details>
<summary>Как подключить стандартный обработчик в Gin?</summary>


`gin.WrapH`.


</details>

<details>
<summary>404 или 405 на неверный метод?</summary>


`ServeMux` — 405; у Gin по умолчанию 404.


</details>

<details>
<summary>Что делает `Abort`?</summary>


Не даёт выполняться следующим обработчикам цепочки.


</details>

<details>
<summary>Опасность `ClientIP`?</summary>


Подделка заголовка без списка доверенных прокси.


</details>

<details>
<summary>Когда фреймворк не нужен?</summary>


Мало маршрутов и достаточно `ServeMux`.


</details>

## Чек-лист code review

- Заданы таймауты `http.Server`.
- Подключено восстановление после паники.
- Админская группа защищена middleware, а не проверкой в каждом обработчике.
- Контекст фреймворка не уходит в горутины.
- Доверенные прокси настроены.

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)

## Источники

- [Gin: trusted proxies](https://pkg.go.dev/github.com/gin-gonic/gin#Engine.SetTrustedProxies)
- [Echo API](https://pkg.go.dev/github.com/labstack/echo/v5)
- [chi middleware](https://pkg.go.dev/github.com/go-chi/chi/v5/middleware)
