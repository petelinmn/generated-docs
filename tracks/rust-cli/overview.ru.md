---
title: "Rust: консольные утилиты"
lang: ru
track: rust-cli
kind: track
doc: overview
slug: rust-cli
tags: [rust, cli, clap, tui]
versions: "Rust 1.101, clap 4, ratatui"
default_level: 4
status: draft
updated: 2026-12-31
---

# Rust: консольные утилиты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трек о консольных программах на [Rust](../rust/overview.ru.md): разбор аргументов, ввод и вывод, ошибки, интерфейс в терминале и распространение готового бинарного файла.

**Пререквизиты:** Rust: модули 01–08.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — утилита управления каталогом интернет-магазина.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `cargo new learn`, добавить крейты через `cargo add`, `cargo run -- --help` |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Первая утилита](modules/01-first-tool/overview.ru.md) — аргументы, коды возврата, stdout и stderr
- [02 · Разбор аргументов с clap](modules/02-clap/overview.ru.md) — derive, подкоманды, проверки, справка
- [03 · Файлы и потоки](modules/03-files-and-streams/overview.ru.md) — чтение построчно, конвейеры, большие объёмы
- [04 · Ошибки для пользователя](modules/04-errors/overview.ru.md) — `anyhow`, `thiserror`, понятные сообщения

### Часть 2. Продвинутые темы

- [05 · Конфигурация](modules/05-configuration/overview.ru.md) — файлы, переменные окружения, приоритеты, каталоги ОС
- [06 · Вывод](modules/06-output/overview.ru.md) — цвета, прогресс, таблицы, JSON для скриптов
- [07 · Процессы и сигналы](modules/07-processes-and-signals/overview.ru.md) — запуск команд, `Ctrl+C`, временные файлы
- [08 · Тестирование](modules/08-testing/overview.ru.md) — запуск бинарного файла из тестов, снимки вывода

### Часть 3. Темы для опытных

- [09 · Интерфейс в терминале](modules/09-tui/overview.ru.md) — ratatui, события, состояние экрана
- [10 · Производительность](modules/10-performance/overview.ru.md) — буферизация, параллельный обход, профилирование
- [11 · Распространение](modules/11-distribution/overview.ru.md) — кросс-компиляция, релизы, дополнения для оболочки

## Связанные треки

- [Rust](../rust/overview.ru.md)
- [Linux](../linux/overview.ru.md)
- [PowerShell](../powershell/overview.ru.md)

## Источники

- [Command Line Applications in Rust](https://rust-cli.github.io/book/)
- [clap documentation](https://docs.rs/clap/4/clap/)
