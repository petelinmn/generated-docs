---
title: "Rust: встраиваемые системы"
lang: ru
track: rust-embedded
kind: track
doc: overview
slug: rust-embedded
tags: [rust, embedded, no-std, microcontrollers]
versions: "Rust 1.101, embedded-hal 1.0, Embassy"
default_level: 4
status: draft
updated: 2027-01-02
---

# Rust: встраиваемые системы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трек о программах на [Rust](../rust/overview.ru.md) для микроконтроллеров: работа без операционной системы, периферия, прерывания и асинхронность. Начальные модули рассчитаны на эмулятор QEMU, плата нужна только для периферии.

**Пререквизиты:** Rust: модули 01–09, 18.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — контроллер складского датчика интернет-магазина.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `rustup target add thumbv6m-none-eabi`, запуск в QEMU; для платы — `probe-rs` |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Программа без ОС](modules/01-no-std/overview.ru.md) — `no_std`, `no_main`, обработчик паники, запуск в QEMU
- [02 · Сборка и память](modules/02-toolchain-and-memory/overview.ru.md) — целевые платформы, компоновщик, Flash и RAM
- [03 · Регистры и PAC](modules/03-registers-and-pac/overview.ru.md) — memory-mapped I/O, volatile, сгенерированные крейты
- [04 · HAL и GPIO](modules/04-hal-and-gpio/overview.ru.md) — `embedded-hal`, выводы, задержки

### Часть 2. Продвинутые темы

- [05 · Прерывания](modules/05-interrupts/overview.ru.md) — векторы, критические секции, общее состояние
- [06 · Таймеры и шины](modules/06-timers-and-buses/overview.ru.md) — UART, I2C, SPI, датчики
- [07 · Отладка](modules/07-debugging/overview.ru.md) — `probe-rs`, `defmt`, разбор аварий
- [08 · Асинхронность и Embassy](modules/08-embassy/overview.ru.md) — исполнитель, задачи, сон процессора

### Часть 3. Темы для опытных

- [09 · RTIC](modules/09-rtic/overview.ru.md) — приоритеты, ресурсы, гарантии
- [10 · DMA и энергопотребление](modules/10-dma-and-power/overview.ru.md) — передача без процессора, режимы сна
- [11 · Тесты и обновление](modules/11-testing-and-updates/overview.ru.md) — тесты на хосте и на плате, загрузчик

## Связанные треки

- [Rust](../rust/overview.ru.md)
- [Архитектура компьютера](../computer-architecture/overview.ru.md)

## Источники

- [The Embedded Rust Book](https://docs.rust-embedded.org/book/)
- [Embassy Book](https://embassy.dev/book/)
