---
title: "11 · Распространение: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 11-distribution
part: 3
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# 11 · Распространение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [аргументы с clap](../02-clap/overview.ru.md), [Cargo](../../../rust/modules/01-basics-and-cargo/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Утилита работает на машине автора. Коллега копирует файл на сервер и видит `version GLIBC_2.39 not found` — или ничего не может запустить, потому что у него Mac. После модуля читатель умеет:

- собрать файл, который запустится у других;
- показать в нём точную версию;
- выбрать способ доставки.

## Модель: еда навынос

Блюдо из ресторана можно отдать тремя способами. **Рецепт** — пусть готовят сами: это `cargo install`, нужна кухня (Rust). **Блюдо без приборов** — поешь, если дома есть вилка: обычная сборка Linux, которой нужна системная библиотека C не старше, чем на машине автора. **Набор с приборами** — открыл и ешь: статический файл. И для каждой страны нужна своя коробка: Windows, macOS и Linux читают разные форматы.

```mermaid
flowchart TD
  S["исходники"] --> L["x86_64-unknown-linux-musl"] --> A1["архив .tar.gz"]
  S --> M["aarch64-apple-darwin"] --> A2["архив .tar.gz"]
  S --> W["x86_64-pc-windows-msvc"] --> A3["архив .zip"]
  A1 --> R["страница релиза + SHA256SUMS"]
  A2 --> R
  A3 --> R
```

## Цель сборки

**Цель** (target) — имя вида `x86_64-unknown-linux-musl`: процессор, производитель, ОС, библиотека C.

```bash
rustup target add x86_64-unknown-linux-musl
cargo build --release --target x86_64-unknown-linux-musl
# the file: target/x86_64-unknown-linux-musl/release/shop
```

Результат — в обзоре: `ldd` не нашёл внешних библиотек, файл запустился с пустым окружением. **musl** — библиотека C, которую удобно вложить в сам файл. Обычная цель `…-linux-gnu` использует **glibc** системы, и собранное на новой системе может не запуститься на старой.

`rustup` добавляет стандартную библиотеку для цели, но компоновщик нужен свой. Проще всего собирать каждую ОС на ней самой — в CI ([продвинутая теория](advanced.ru.md)).

## Версия

Первый вопрос к жалобе пользователя — «какая версия?». Номер берётся из `Cargo.toml`: у clap достаточно `#[command(version)]`. Полезно добавить и коммит — его узнаёт `build.rs`, программа, которую Cargo выполняет перед сборкой:

```rust
use std::process::Command;

fn main() {
    let commit = std::env::var("SHOP_COMMIT").ok().or_else(|| {
        let output = Command::new("git").args(["rev-parse", "--short", "HEAD"]).output().ok()?;
        output.status.success().then(|| String::from_utf8_lossy(&output.stdout).trim().to_string())
    });
    println!("cargo::rustc-env=SHOP_COMMIT={}", commit.unwrap_or_else(|| "unknown".into()));
    println!("cargo::rerun-if-env-changed=SHOP_COMMIT");
}
```

```rust
const VERSION: &str = concat!(env!("CARGO_PKG_VERSION"), " (", env!("SHOP_COMMIT"), ")");

fn main() {
    println!("shop {VERSION}");
}
```

```text
shop 0.1.0 (a1b2c3d)
```

`env!` подставляет переменную при компиляции. Если git недоступен (сборка из архива), программа всё равно соберётся — со словом `unknown`.

Номера — по **SemVer**: исправление — третье число, новая возможность — второе, поломка совместимости — первое. Поломка для утилиты — это изменение опций, кодов возврата и формата для скриптов.

## Самый простой способ: cargo install

```bash
cargo install --path .                                  # from the folder
cargo install shop --locked                             # from crates.io
cargo install --git https://github.com/example/shop     # from a repository
```

`--locked` берёт версии из `Cargo.lock` автора; без него зависимости обновятся, и сборка может отличаться от проверенной. `cargo binstall` скачивает готовый файл из релиза вместо сборки.

## Когда использовать

**Подходит:** как только утилитой пользуется кто-то кроме автора.

**Не подходит, лучше взять другое:**

- личная утилита → `cargo install --path .`;
- десяток строк → скрипт;
- служба на сервере → контейнер ([Docker](../../../docker/overview.ru.md)).

| | `cargo install` | Архив | Менеджер пакетов | Контейнер |
|---|---|---|---|---|
| Нужен Rust | да | нет | нет | нет |
| Установка | минуты | скачать, распаковать | одна команда | `docker run` |
| Обновление | повторить | вручную | общее с системой | новый образ |
| Работа автора | почти нет | CI | описание для каждого | образ |

## Попробуйте сами

<details>
<summary>Запустите `ldd` для обычной сборки на Linux. Что увидите?</summary>


Список: `libc.so.6`, `libgcc_s.so.1` и загрузчик. Версия glibc в системе должна быть не старее той, которой требует файл.


</details>

<details>
<summary>Измените `version` в `Cargo.toml` и соберите. Что покажет `--version`?</summary>


Новый номер: Cargo передал его через `CARGO_PKG_VERSION`.


</details>

<details>
<summary>Соберите без `git` и без `SHOP_COMMIT`. Почему сборка не должна падать?</summary>


Пакет собирают из архива исходников, где папки `.git` нет.


</details>

## Ошибки новичка

- ❌ Отдать файл из `target/debug` → ✅ `--release`.
- ❌ Собирать на самой новой системе для старых серверов → ✅ musl или старый образ.
- ❌ Библиотеки OpenSSL ради одного запроса → ✅ `rustls`: статический файл собрать проще.
- ❌ Не хранить `Cargo.lock` утилиты в git → ✅ хранить: сборка повторяется.

## Итоги

- Цель определяет, где файл запустится; musl — самый независимый вариант для Linux.
- Версия и коммит видны в `--version`.
- Способ доставки выбирают по тому, кто получатель.

**Дальше:** трек пройден. Утилиты, которым нужна сеть и много одновременной работы, продолжает [Rust: async и Tokio](../../../rust-async/overview.ru.md); ближе к системе — [Rust: системное программирование](../../../rust-systems/overview.ru.md).

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [rustc: Platform Support](https://doc.rust-lang.org/rustc/platform-support.html)
- [cargo install](https://doc.rust-lang.org/cargo/commands/cargo-install.html)
- [The Cargo Book: Build Scripts](https://doc.rust-lang.org/cargo/reference/build-scripts.html)
