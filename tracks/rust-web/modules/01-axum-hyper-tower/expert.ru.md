---
title: "01 · axum, hyper и Tower: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# 01 · axum, hyper и Tower: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Пути

| Шаблон | Что совпадает |
|---|---|
| `/products` | точный путь |
| `/products/{id}` | один сегмент |
| `/files/{*path}` | весь остаток пути |
| `/{{literal}}` | фигурные скобки как текст |

## Когда функция годится в обработчики

- она `async`, а будущее — `Send`;
- не более 16 аргументов, каждый — извлекатель;
- только последний может забирать тело запроса;
- результат реализует `IntoResponse`.

Сообщения компилятора о нарушении длинные; атрибут `#[axum::debug_handler]` (feature `macros`) делает их понятнее.

## Подвохи

- `Router::layer` действует только на маршруты, добавленные **до** него.
- `merge` двух маршрутизаторов с одним путём и методом паникует.
- `clone` маршрутизатора дёшев: внутри счётчики ссылок.
- `oneshot` забирает сервис, поэтому в проверках его клонируют.
- `poll_ready` нужно дождаться перед `call`.

## Вопросы с собеседований

<details>
<summary>Что такое `Service`?</summary>


Асинхронная функция «запрос → ответ» с проверкой готовности.


</details>

<details>
<summary>Что такое `Layer`?</summary>


Обёртка, строящая новый сервис из имеющегося.


</details>

<details>
<summary>Какова роль hyper?</summary>


Реализация HTTP.


</details>

<details>
<summary>Когда ответ 405?</summary>


Путь есть, метода нет.


</details>

<details>
<summary>Как проверить API без сети?</summary>


`oneshot`.


</details>

<details>
<summary>Что меняет порядок `layer` и `route`?</summary>


Маршруты после `layer` им не охвачены.


</details>

<details>
<summary>Какие требования к обработчику?</summary>


`async`, `Send`, извлекатели, `IntoResponse`.


</details>

<details>
<summary>Что будет при дубликате маршрута?</summary>


Паника при построении.


</details>

<details>
<summary>Как поймать остаток пути?</summary>


`{*name}`.


</details>

<details>
<summary>Зачем `poll_ready`?</summary>


Обратное давление: сервис может быть занят.


</details>

## Чек-лист code review

- Нет блокирующей работы в обработчиках.
- Слои добавлены после всех нужных маршрутов.
- Задан `fallback`, если нужен свой ответ 404.
- Коды статуса отражают причину.
- Маршруты покрыты проверками без сети.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Веб-сервисы (Rust)](../../../rust/modules/15-web-services/overview.ru.md)
- [net/http изнутри (Go)](../../../go-web/modules/01-net-http/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)

## Источники

- [Handlers](https://docs.rs/axum/0.8/axum/handler/)
- [debug_handler](https://docs.rs/axum/0.8/axum/attr.debug_handler.html)
