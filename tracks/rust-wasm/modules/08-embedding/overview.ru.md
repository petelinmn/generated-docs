---
title: "08 · Встраивание в приложение"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 08-embedding
part: 2
levels: [1, 2, 3, 4]
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 08 · Встраивание в приложение

🌐 **Русский** · [English](overview.en.md)

> Правило скидки от клиента выполняется прямо внутри вашего сервера — и не может ни прочитать файл, ни зависнуть навсегда.

## Коротко

Модуль показывает, как запускать WebAssembly внутри программы на Rust с помощью Wasmtime: загрузить плагин, дать ему функции, ограничить время и память.

## Ключевые идеи

- `Engine` и `Module` — одни на программу, `Store` — на каждый запуск.
- Плагин видит только то, что ему дали через `Linker`.
- Время ограничивает epoch или топливо, память — `StoreLimits`.
- Ошибка плагина — обычный `Result` у хозяина.
- Сложные типы — через компоненты и `bindgen!`.

## Минимальный пример

`src/bin/first.rs`:

```rust
use wasmtime::{Engine, Instance, Module, Result, Store};

fn main() -> Result<()> {
    let engine = Engine::default(); // the compiler and its settings: one per program
    let module = Module::new(&engine, r#"
        (module (func (export "total") (param i32 i32) (result i32)
            local.get 0 local.get 1 i32.mul))"#)?;

    let mut store = Store::new(&engine, ()); // the memory and the state of one launch
    let instance = Instance::new(&mut store, &module, &[])?;
    let total = instance.get_typed_func::<(u32, u32), u32>(&mut store, "total")?; // types are checked here
    println!("{}", total.call(&mut store, (450, 3))?);
    Ok(())
}
```

```bash
cargo run -q --bin first
```

```text
1350
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| чужие правила и расширения | WebAssembly |
| простая формула | свой маленький язык выражений |
| свой код, нужна скорость | обычный crate |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | загрузить модуль в программу на Rust, функции хозяина |
| [2. Продвинутая теория](advanced.ru.md) | лимиты времени и памяти, плагины-компоненты |
| [3. Экспертная теория](expert.ru.md) | скорость запуска, безопасность, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 08-embedding level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 08-embedding level 6` |

## Связанные материалы

- [Компонентная модель](../07-component-model/overview.ru.md)
- [WASI](../06-wasi/overview.ru.md)
- [Веб на Rust](../../../rust-web/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
