---
title: "Rust: async и Tokio"
lang: ru
track: rust-async
kind: track
doc: overview
slug: rust-async
tags: [rust, async-await, tokio, concurrency]
versions: "Rust 1.101, Tokio 1.55"
default_level: 4
status: draft
updated: 2026-12-31
---

# Rust: async и Tokio

🌐 **Русский** · [English](overview.en.md)

## Коротко

Асинхронный код в [Rust](../rust/overview.ru.md) устроен не так, как в C# или JavaScript: будущее ничего не делает, пока его не опрашивают, а исполнитель подключается библиотекой. Трек разбирает это вглубь: от `Future` и `poll` до отмены, остановки и диагностики. Первое знакомство — в [модуле 13 трека Rust](../rust/modules/13-async-and-tokio/overview.ru.md).

**Пререквизиты:** Rust: модули 01–03, 05, 08, 10–13.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — обработка заказов интернет-магазина «Лавка чая».

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Библиотеки | Tokio 1.55, tokio-util, futures |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `cargo new learn`, добавить крейты через `cargo add`, вставить код в `src/main.rs`, `cargo run` |

> Примеры запускались под Windows с Rust 1.101.0 (`x86_64-pc-windows-gnullvm`).

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Future и исполнитель](modules/01-futures-and-executor/overview.ru.md) — `poll`, `Waker`, во что компилируется `async`, свой исполнитель
- [02 · Runtime и задачи](modules/02-runtime-and-tasks/overview.ru.md) — `spawn`, `JoinSet`, виды runtime, блокирующий код
- [03 · Каналы и синхронизация](modules/03-channels-and-sync/overview.ru.md) — `mpsc`, `oneshot`, `broadcast`, `watch`, `Mutex`, `Semaphore`
- [04 · select! и отмена](modules/04-select-and-cancellation/overview.ru.md) — что происходит с брошенным будущим, безопасность отмены

### Часть 2. Продвинутые темы

- [05 · Таймауты и остановка](modules/05-timeouts-and-shutdown/overview.ru.md) — `timeout`, `CancellationToken`, корректное завершение
- [06 · Потоки значений](modules/06-streams/overview.ru.md) — `Stream`, адаптеры, ограничение параллельности
- [07 · Сеть и ввод-вывод](modules/07-networking-and-io/overview.ru.md) — TCP, `AsyncRead` и `AsyncWrite`, кадрирование
- [08 · Async в трейтах и замыканиях](modules/08-async-traits-and-closures/overview.ru.md) — `async fn` в трейтах, `Send`, `AsyncFn`
- [09 · Тестирование](modules/09-testing-async/overview.ru.md) — `#[tokio::test]`, управление временем

### Часть 3. Темы для опытных

- [10 · Pin и самоссылки](modules/10-pin-and-self-references/overview.ru.md) — почему будущее нельзя перемещать, `Unpin`
- [11 · Диагностика и производительность](modules/11-diagnostics/overview.ru.md) — зависания, `tracing`, tokio-console
- [12 · Проектирование](modules/12-design-patterns/overview.ru.md) — акторы, обратное давление, границы синхронного кода

## Связанные треки

- [Rust](../rust/overview.ru.md)
- [Rust: веб-сервисы](../rust-web/overview.ru.md)
- [Rust: базы данных](../rust-databases/overview.ru.md)

## Источники

- [The Rust Programming Language: async](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [Tokio tutorial](https://tokio.rs/tokio/tutorial)
