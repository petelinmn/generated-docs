---
title: "02 · Извлекатели и ответы: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 02-extractors-and-responses
part: 1
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 02 · Извлекатели и ответы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Извлекатели

| Извлекатель | Читает | Тело |
|---|---|---|
| `Path<T>` | параметры пути | нет |
| `Query<T>` | строку запроса | нет |
| `HeaderMap`, `Method`, `Uri` | части запроса | нет |
| `State<S>` | состояние приложения | нет |
| `Extension<T>` | расширения запроса | нет |
| `String`, `Bytes` | тело | да |
| `Json<T>`, `Form<T>` | тело или строку запроса для `GET` у `Form` | да |
| `Request` | запрос целиком | да |

## Подвохи

- `Option<T>` как извлекатель работает не для всех типов: в axum 0.8 тип должен это поддерживать отдельно.
- Неразобранный `Extension` даёт 500: это ошибка сборки приложения, а не клиента.
- `Json` требует заголовок `content-type: application/json`.
- Лишние поля JSON молча пропускаются, если нет `#[serde(deny_unknown_fields)]`.
- `(StatusCode, ...)` в ответе заменяет статус всей конструкции.

## Вопросы с собеседований

<details>
<summary>Что такое извлекатель?</summary>


Тип, получающий значение из запроса.


</details>

<details>
<summary>Почему тело — последним?</summary>


Оно читается один раз и забирает запрос.


</details>

<details>
<summary>Чем `FromRequestParts` отличается от `FromRequest`?</summary>


Не имеет доступа к телу.


</details>

<details>
<summary>Когда 415?</summary>


Не тот `content-type`.


</details>

<details>
<summary>Когда 422?</summary>


JSON верен, но не соответствует типу.


</details>

<details>
<summary>Как обработать отказ самому?</summary>


Принять `Result<T, Rejection>` или написать свой извлекатель.


</details>

<details>
<summary>Что такое `IntoResponse`?</summary>


Превращение значения в ответ.


</details>

<details>
<summary>Какой лимит тела по умолчанию?</summary>


2 МБ.


</details>

<details>
<summary>Что вернуть после создания?</summary>


201 и `Location`.


</details>

<details>
<summary>Как отклонить лишние поля?</summary>


`deny_unknown_fields`.


</details>

## Чек-лист code review

- Извлекатель тела стоит последним.
- Лимит тела задан осознанно.
- Коды статусов соответствуют ситуации.
- Внутренние подробности не попадают в отказ.
- Личность не берётся из непроверенного заголовка.

## Связанные материалы

- [axum, hyper и Tower](../01-axum-hyper-tower/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [Запросы и ответы (Go)](../../../go-web/modules/02-requests-and-responses/overview.ru.md)

## Источники

- [FromRequest](https://docs.rs/axum/0.8/axum/extract/trait.FromRequest.html)
- [Optional extractors](https://docs.rs/axum/0.8/axum/extract/index.html#optional-extractors)
