---
title: "04 · Состояние и конфигурация: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 04 · Состояние и конфигурация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Справочник

| Средство | Назначение | Когда проверяется |
|---|---|---|
| `State<T>` | зависимость приложения | при компиляции |
| `Extension<T>` | данные запроса из middleware | во время работы, иначе 500 |
| `FromRef` | часть состояния | при компиляции |
| `from_fn_with_state` | состояние в middleware | при компиляции |
| `with_state` | превращает `Router<S>` в готовый | при компиляции |

## Изменяемое состояние

| Данные | Тип |
|---|---|
| счётчик | `AtomicU64` |
| короткое изменение структуры | `std::sync::Mutex` |
| частое чтение, редкая замена целиком | `RwLock<Arc<T>>` или `watch` |
| изменение с ожиданием внутри | задача-владелец ([каналы](../../../rust-async/modules/03-channels-and-sync/overview.ru.md)) |

Состояние в памяти принадлежит одному процессу. При двух экземплярах сервиса счётчики и сессии разойдутся.

## Секреты

Настройки часто печатают при запуске, и вместе с ними в журнал попадает ключ. Обёртка с собственным `Debug` этого не допускает:

```rust
use std::fmt;

#[derive(Clone)]
struct Secret(String);

impl fmt::Debug for Secret {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str("***")
    }
}

impl Secret {
    fn expose(&self) -> &str {
        &self.0
    }
}

#[derive(Debug)]
#[allow(dead_code)]
struct Config {
    host: String,
    jwt_key: Secret,
}

fn main() {
    let config = Config { host: "127.0.0.1".into(), jwt_key: Secret("s3cr3t".into()) };
    println!("{config:?}");
    println!("key length {}", config.jwt_key.expose().len());
}
```

```text
Config { host: "127.0.0.1", jwt_key: *** }
key length 6
```

Готовый вариант — крейт `secrecy`, который ещё и затирает память при уничтожении.

## Подвохи

- `with_state` вызывают после всех маршрутов, которым нужно это состояние.
- Замок `std::sync::Mutex` через `await` делает обработчик не-`Send`, и axum отвергает его с длинным сообщением о трейте `Handler`. Атрибут `#[axum::debug_handler]` сокращает его до сути.
- Состояние без `Arc` с большой `HashMap` копирует таблицу на каждый запрос.
- Циклическая ссылка `Arc` между состоянием и фоновой задачей мешает корректной остановке.

## Вопросы с собеседований

<details>
<summary>Почему состояние обязано быть `Clone`?</summary>


Каждый запрос получает собственную копию.


</details>

<details>
<summary>Что класть в `Arc`?</summary>


Всё тяжёлое и всё, что должно быть общим.


</details>

<details>
<summary>Нужен ли `Arc<PgPool>`?</summary>


Нет, пул уже устроен как ссылка с подсчётом.


</details>

<details>
<summary>Чем `State` лучше `Extension`?</summary>


Отсутствие значения обнаруживает компилятор.


</details>

<details>
<summary>Когда всё же нужен `Extension`?</summary>


Для данных конкретного запроса, добавленных middleware.


</details>

<details>
<summary>Что делает `FromRef`?</summary>


Получает часть состояния по ссылке на целое.


</details>

<details>
<summary>Почему настройки читают при запуске?</summary>


Ошибка обнаруживается сразу, а не на первом запросе.


</details>

<details>
<summary>Почему `set_var` помечена `unsafe`?</summary>


Среда общая для потоков, одновременное чтение и запись — гонка.


</details>

<details>
<summary>Как передать состояние в middleware?</summary>


`axum::middleware::from_fn_with_state`.


</details>

<details>
<summary>Почему счётчик в памяти неточен в production?</summary>


У каждого экземпляра сервиса он свой, а при перезапуске обнуляется.


</details>

## Чек-лист code review

- Пулы и клиенты создаются один раз.
- Нет чтения переменных среды в обработчиках.
- Замок не удерживается через `await`.
- Секреты не видны в `Debug` и журнале.
- Обработчик запрашивает только нужную часть состояния.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Каналы и синхронизация (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.ru.md)
- [Умные указатели (Rust)](../../../rust/modules/11-smart-pointers/overview.ru.md)
- [Внедрение зависимостей (FastAPI)](../../../fastapi/modules/04-dependencies/overview.ru.md)

## Источники

- [axum: State](https://docs.rs/axum/0.8/axum/extract/struct.State.html)
- [Extension](https://docs.rs/axum/0.8/axum/struct.Extension.html)
- [debug_handler](https://docs.rs/axum/0.8/axum/attr.debug_handler.html)
- [secrecy](https://docs.rs/secrecy/latest/secrecy/)
