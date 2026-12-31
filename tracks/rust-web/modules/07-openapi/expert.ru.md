---
title: "07 · OpenAPI: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# 07 · OpenAPI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Код из спецификации

Чужой API с готовой спецификацией удобнее вызывать через сгенерированный клиент. Крейт `progenitor` строит его макросом или в `build.rs`:

```rust
// build a client from someone else's specification at compile time
progenitor::generate_api!("supplier-openapi.json");

let client = Client::new("https://supplier.example");
let price = client.get_price("sencha").await?.into_inner();
```

> ⚠️ Проверить: генерация клиента показана по документации `progenitor` и не запускалась.

Серверную часть на Rust из спецификации тоже генерируют (`openapi-generator` с шаблоном `rust-axum`), но чаще пишут вручную и сверяют: тест сравнивает договор с описанием из кода.

| Подход | Плюс | Минус |
|---|---|---|
| макрос при сборке | всегда свежий | медленная сборка, код не виден |
| генерация в репозиторий | код виден в ревью | нужно не забыть обновить |
| ручной клиент | только нужное | расхождение с договором |

## Как устроена utoipa

`derive` порождает реализацию `ToSchema` с функцией, строящей описание при вызове. Рефлексии в Rust нет, поэтому поля чужого типа узнать нельзя: для него указывают `#[schema(value_type = String)]`. Для популярных типов (`uuid`, `chrono`, `rust_decimal`) есть возможности крейта.

## Версии API

- Путь `/v1/…` прост и виден в журналах; `OpenApiRouter::nest` добавит префикс и в описание.
- Две версии — два документа: в одном файле одноимённые схемы конфликтуют.
- Устаревшую операцию помечают `#[deprecated]` на функции: в описании появится `deprecated: true`.

## Подвохи

- Две разные структуры с именем `Item` в разных модулях дадут одну схему, и вторая молча заменит первую. Помогает `#[schema(as = orders::Item)]`.
- Рекурсивному типу нужен `#[schema(no_recursion)]`, иначе построение переполнит стек.
- `u64` в JSON теряет точность в JavaScript выше 2⁵³: большие номера отдают строками.
- Открытая спецификация показывает внутренние адреса. Служебные маршруты добавляют обычным `route`, а не через `routes!`.
- Описание `200` остаётся правильным, а тело — нет, если обработчик возвращает `impl IntoResponse`: проверяйте ответ по схеме в тесте.

## Вопросы с собеседований

<details>
<summary>Что даёт OpenAPI, кроме страницы документации?</summary>


Клиентов, проверку совместимости, заглушки и тесты договора.


</details>

<details>
<summary>Код из спецификации или спецификация из кода?</summary>


Первое — когда договор общий и согласуется заранее; второе — когда API принадлежит одной команде.


</details>

<details>
<summary>Проверяет ли `utoipa` коды ответов?</summary>


Нет, их пишет человек.


</details>

<details>
<summary>Защищает ли `maximum` в схеме от больших чисел?</summary>


Нет, это описание; нужна проверка в коде.


</details>

<details>
<summary>Какие изменения ломают клиентов?</summary>


Удаление операций и полей ответа, новые обязательные поля запроса, смена типа.


</details>

<details>
<summary>Зачем хранить спецификацию в репозитории?</summary>


Чтобы изменения договора проходили ревью и автоматическую проверку.


</details>

<details>
<summary>Что такое `operationId`?</summary>


Уникальное имя операции; из него берут имена методов клиента.


</details>

<details>
<summary>Как описать тип из чужого крейта?</summary>


`value_type` или своя обёртка с `ToSchema`.


</details>

<details>
<summary>Как пометить операцию устаревшей?</summary>


`#[deprecated]` и срок отключения в описании.


</details>

<details>
<summary>Почему `oneOf` нуждается в поле-различителе?</summary>


Без него клиент вынужден угадывать вариант по набору полей.


</details>

## Чек-лист code review

- Описаны все коды ответов, включая ошибки.
- `operationId` стабилен.
- Ограничения схемы проверяются и в коде.
- `openapi.json` обновлён, несовместимых изменений нет или они обоснованы.
- Служебные маршруты не попали в публичное описание.

## Связанные материалы

- [Ошибки и проверка данных](../05-errors-and-validation/overview.ru.md)
- [Аутентификация и безопасность](../06-authentication/overview.ru.md)
- [OpenAPI в ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [progenitor](https://docs.rs/progenitor/latest/progenitor/)
- [utoipa: features](https://docs.rs/utoipa/6.0.0/utoipa/#crate-features)
- [OpenAPI: discriminator](https://spec.openapis.org/oas/v3.1.0.html#discriminator-object)
