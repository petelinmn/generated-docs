---
title: "11 · Распространение"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 11-distribution
part: 3
levels: [1, 2, 3, 4]
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# 11 · Распространение

🌐 **Русский** · [English](overview.en.md)

> Пользователю нужен один файл, который просто запускается: без Rust, без библиотек, с понятной версией.

## Коротко

Модуль о последнем шаге: собрать утилиту для чужих систем, упаковать, выпустить и не бояться обновлений.

## Ключевые идеи

- Сборка `--release` для нужной **цели** (target): процессор, ОС, библиотека C.
- Цель `*-linux-musl` даёт статический файл, который работает в любом дистрибутиве.
- `cargo install` удобен программистам; остальным — архив или менеджер пакетов.
- Дополнения оболочки и man-страницы создаются из описания clap.
- Выпуск делает CI: тег → сборки → контрольные суммы → страница релиза.

## Минимальный пример

```rust
use clap::Parser;

/// Manage the shop catalog
#[derive(Parser)]
#[command(name = "shop", version = "1.4.0")]
struct Cli {
    /// Product name
    product: String,
}

fn main() {
    println!("{}: 250", Cli::parse().product);
}
```

```text
$ ldd $(which shop)
	statically linked
$ shop --version
shop 1.4.0
$ env -i $(which shop) tea
tea: 250
```

## Когда использовать и когда нет

| Кому | Способ |
|---|---|
| программисты на Rust | `cargo install`, `cargo binstall` |
| все остальные | архивы в релизе, Homebrew, winget, deb |
| CI и серверы | статический файл или контейнер |
| своя команда | внутренний репозиторий пакетов |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сборка для других, статический файл, cargo install, версия |
| [2. Продвинутая теория](advanced.ru.md) | дополнения оболочки, man-страницы, размер файла, выпуск в CI |
| [3. Экспертная теория](expert.ru.md) | целевые платформы, glibc, подпись, обновление, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 11-distribution level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 11-distribution level 6` |

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
