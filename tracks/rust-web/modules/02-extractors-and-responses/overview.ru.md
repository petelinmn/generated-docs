---
title: "02 · Извлекатели и ответы"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 02-extractors-and-responses
part: 1
levels: [1, 2, 3, 4]
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 02 · Извлекатели и ответы

🌐 **Русский** · [English](overview.en.md)

> Извлекатель (extractor) — тип аргумента, который сам достаёт свои данные из запроса. Всё, что реализует `IntoResponse`, можно вернуть из обработчика.

## Коротко

Модуль разбирает готовые извлекатели, формирование ответа, отказы и собственные извлекатели.

## Ключевые идеи

- Тип аргумента задаёт, откуда брать данные и как проверять.
- Неподходящий запрос отклоняется до обработчика.
- Тело запроса читается один раз, поэтому такой извлекатель идёт последним.
- Кортеж собирает ответ из статуса, заголовков и тела.
- Тело по умолчанию ограничено.

## Минимальный пример

```rust
async fn create(Json(product): Json<Product>) -> (StatusCode, Json<Product>) {
    (StatusCode::CREATED, Json(product))
}
```

## Когда использовать и когда нет

| Данные | Извлекатель |
|---|---|
| часть пути | `Path` |
| параметры после `?` | `Query` |
| JSON-тело | `Json` |
| форма | `Form` |
| заголовки | `HeaderMap` или свой тип |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Path`, `Query`, `Json`, статусы и заголовки |
| [2. Продвинутая теория](advanced.ru.md) | отказы извлекателей, свой извлекатель |
| [3. Экспертная теория](expert.ru.md) | порядок, лимит тела, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 02-extractors-and-responses level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 02-extractors-and-responses level 6` |

## Связанные материалы

- [axum, hyper и Tower](../01-axum-hyper-tower/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [Запросы и ответы (Go)](../../../go-web/modules/02-requests-and-responses/overview.ru.md)
