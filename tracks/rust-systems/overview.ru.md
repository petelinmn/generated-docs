---
title: "Rust: системное программирование"
lang: ru
track: rust-systems
kind: track
doc: overview
slug: rust-systems
tags: [rust, unsafe, ffi, atomics, memory]
versions: "Rust 1.101"
default_level: 4
status: draft
updated: 2027-01-01
---

# Rust: системное программирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трек о низкоуровневом [Rust](../rust/overview.ru.md): размещение данных, `unsafe` и его инварианты, взаимодействие с C, атомики, аллокаторы и системные вызовы. Первое знакомство — в модулях 18 и 19 трека Rust.

**Пререквизиты:** Rust: модули 01–12, 18.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — хранилище ключ–значение для интернет-магазина.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `cargo run`; проверка `unsafe` — Miri в nightly; для FFI нужен компилятор C |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Память и размещение](modules/01-memory-layout/overview.ru.md) — стек и куча, выравнивание, `repr`
- [02 · Сырые указатели](modules/02-raw-pointers/overview.ru.md) — `unsafe`, инварианты, неопределённое поведение
- [03 · Безопасные обёртки](modules/03-safe-abstractions/overview.ru.md) — контракт, `MaybeUninit`, `Drop`, своя `Vec`
- [04 · FFI](modules/04-ffi/overview.ru.md) — вызов C из Rust и обратно, bindgen, владение через границу

### Часть 2. Продвинутые темы

- [05 · Алиасинг и Miri](modules/05-aliasing-and-miri/overview.ru.md) — правила ссылок в `unsafe`, `UnsafeCell`, проверка
- [06 · Атомики](modules/06-atomics/overview.ru.md) — порядок операций, свой spinlock и канал
- [07 · Аллокаторы](modules/07-allocators/overview.ru.md) — `GlobalAlloc`, арены, пулы
- [08 · Интерфейсы ОС](modules/08-os-interfaces/overview.ru.md) — системные вызовы, `mmap`, файлы и сокеты

### Часть 3. Темы для опытных

- [09 · Lock-free структуры](modules/09-lock-free/overview.ru.md) — CAS, проблема ABA, освобождение памяти по эпохам
- [10 · SIMD и производительность](modules/10-simd-and-performance/overview.ru.md) — кэш, векторизация, профилирование
- [11 · Без стандартной библиотеки](modules/11-no-std-and-runtime/overview.ru.md) — `core` и `alloc`, паника, точка входа

## Связанные треки

- [Rust](../rust/overview.ru.md)
- [Операционные системы](../operating-systems/overview.ru.md)
- [Архитектура компьютера](../computer-architecture/overview.ru.md)

## Источники

- [The Rustonomicon](https://doc.rust-lang.org/nomicon/)
- [std::sync::atomic](https://doc.rust-lang.org/std/sync/atomic/)
