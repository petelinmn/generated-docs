---
title: "06 · WASI"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 06-wasi
part: 2
levels: [1, 2, 3, 4]
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 06 · WASI

🌐 **Русский** · [English](overview.en.md)

> Обычная программа на Rust с `println!` и `fs::read_to_string` — но файл она откроет, только если ей выдали папку.

## Коротко

WASI — набор системных функций для WebAssembly вне браузера. Модуль показывает, как запустить программу в Wasmtime и выдать ей ровно те права, что нужны.

## Ключевые идеи

- Цель `wasm32-wasip2`, обычный `main`.
- По умолчанию нет ни файлов, ни переменных, ни сети.
- Папку выдают при запуске: `--dir data::/in`.
- Один файл `.wasm` работает на любой системе и процессоре.
- Потоков и запуска процессов нет.

## Минимальный пример

`src/main.rs`:

```rust
use std::{env, error::Error, fs, io::{self, Read}};

/// Adds up the orders: from a file or from the input.
fn main() -> Result<(), Box<dyn Error>> {
    let text = match env::args().nth(1) {
        Some(path) => fs::read_to_string(&path).map_err(|e| format!("{path}: {e}"))?,
        None => {
            let mut text = String::new();
            io::stdin().read_to_string(&mut text)?;
            text
        }
    };
    let total: u32 = text.lines().filter_map(|l| l.split_once(';')?.1.parse::<u32>().ok()).sum();
    let currency = env::var("CURRENCY").unwrap_or("RUB".into());
    println!("{} orders, {total} {currency}", text.lines().count());
    Ok(())
}
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/report.wasm .
```

```bash
wasmtime run report.wasm < data/orders.csv
wasmtime run --env CURRENCY=EUR report.wasm < data/orders.csv
```

```text
3 orders, 1650 RUB
3 orders, 1650 EUR
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| чужой код с ограниченными правами | WASI |
| обработчик HTTP с быстрым запуском | WASI |
| база данных, много потоков | обычная программа |
| нужен Linux целиком | [контейнер](../../../docker/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | программа вне браузера, права, файлы |
| [2. Продвинутая теория](advanced.ru.md) | аргументы, переменные, сеть, HTTP-обработчик |
| [3. Экспертная теория](expert.ru.md) | preview1 и preview2, устройство прав, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 06-wasi level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 06-wasi level 6` |

## Связанные материалы

- [Модель WebAssembly](../01-wasm-model/overview.ru.md)
- [Компонентная модель](../07-component-model/overview.ru.md)
- [Встраивание](../08-embedding/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
