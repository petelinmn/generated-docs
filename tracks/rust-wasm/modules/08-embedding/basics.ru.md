---
title: "08 · Встраивание в приложение: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 08 · Встраивание в приложение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модель WebAssembly](../01-wasm-model/overview.ru.md), [компоненты](../07-component-model/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Каждый крупный клиент магазина хочет свою скидку. Писать их все самим — не успеть, а запускать чужой код в своём процессе опасно. До сих пор плагины запускала программа `wasmtime`; теперь её место займёт сам магазин. К концу модуля читатель умеет:

- загрузить модуль и вызвать функцию;
- дать плагину свою функцию и состояние;
- понять, что создавать один раз, а что — на каждый запуск.

## Модель: съёмная кухня

`Engine` — здание с плитами. `Module` — рецепт, переведённый для этих плит. `Store` — кухня, снятая на один вечер: свои продукты, свой мусор. Вечер закончился — кухню убрали целиком, следующему гостю ничего не осталось.

```mermaid
flowchart LR
  F["rule.wasm"] -->|"компиляция, один раз"| M["Module"]
  M --> S1["Store: запрос 1"]
  M --> S2["Store: запрос 2"]
  L["Linker: функции хозяина"] --> S1
  L --> S2
```

Программу, которая запускает, называют **хозяином** (host), плагин — **гостем** (guest).

## Подготовка

`Cargo.toml`:

```toml
[package]
name = "host"
version = "0.1.0"
edition = "2024"

[dependencies]
wasmtime = "52"
wasmtime-wasi = "52"
```

Wasmtime тянет компилятор, первая сборка занимает минуты.

## Первый вызов

Код — в [обзоре](overview.ru.md). Тип функции проверяет `get_typed_func`: если у модуля другая подпись, ошибка придёт здесь, а не при вызове.

## Плагин и функции хозяина

Правило клиента спрашивает остаток на складе:

`Cargo.toml`:

```toml
[package]
name = "rule"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]
```

`src/lib.rs`:

```rust
#[link(wasm_import_module = "shop")]
unsafe extern "C" {
    safe fn stock(tea: u32) -> u32; // given by the host
}

/// The rule of a client: the more there is in stock, the bigger the discount.
#[unsafe(no_mangle)]
pub extern "C" fn discount(tea: u32, count: u32) -> u32 {
    if stock(tea) > 100 { count.min(20) } else { 0 }
}

#[unsafe(no_mangle)]
pub extern "C" fn forever() {
    loop { std::hint::black_box(0); }
}

#[unsafe(no_mangle)]
pub extern "C" fn greedy() -> usize {
    let mut blocks = Vec::new();
    for _ in 0..1000 { blocks.push(vec![1_u8; 1_000_000]); }
    blocks.len()
}
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
```

Магазин:

`src/bin/plugin.rs`:

```rust
use std::collections::HashMap;
use wasmtime::{Caller, Engine, Linker, Module, Result, Store};

/// What the functions of the host can see.
struct State { stock: HashMap<u32, u32>, questions: u32 }

fn main() -> Result<()> {
    let engine = Engine::default();
    let module = Module::from_file(&engine, "rule.wasm")?;

    let mut linker = Linker::new(&engine);
    linker.func_wrap("shop", "stock", |mut caller: Caller<'_, State>, tea: u32| -> u32 {
        let state = caller.data_mut();
        state.questions += 1;
        state.stock.get(&tea).copied().unwrap_or(0)
    })?;

    let state = State { stock: HashMap::from([(1, 500), (2, 30)]), questions: 0 };
    let mut store = Store::new(&engine, state);
    let rule = linker.instantiate(&mut store, &module)?;
    let discount = rule.get_typed_func::<(u32, u32), u32>(&mut store, "discount")?;
    println!("{}% {}%", discount.call(&mut store, (1, 12))?, discount.call(&mut store, (2, 12))?);
    println!("the plugin asked {} times", store.data().questions);
    Ok(())
}
```

```bash
cargo run -q --bin plugin
```

```text
12% 0%
the plugin asked 2 times
```

1. `func_wrap("shop", "stock", …)` — имена те же, что в `wasm_import_module` и в объявлении функции плагина.
2. `Caller` даёт доступ к состоянию. Плагин не видит склада, он получает одно число в ответ на вопрос.
3. Состояние принадлежит `Store`: после вызова его можно прочитать.
4. Чая 1 много — скидка 12 %, чая 2 мало — скидки нет.

Забыли дать функцию — `instantiate` откажет и назовёт её.

## Когда использовать

| | WebAssembly | Lua, Rhai | `.dll`/`.so` | отдельный процесс |
|---|---|---|---|---|
| язык плагина | многие | один | многие | любой |
| изоляция | да | зависит от среды | нет | да |
| скорость | близка к родной | меньше | родная | вызов дорогой |
| сбой плагина | `Err` | ошибка | падает всё | `Err` |

**Не подходит:** плагину нужны потоки, драйверы или готовая библиотека операционной системы.

## Попробуйте сами

<details>
<summary>Переименуйте `stock` в `store` у хозяина.</summary>


Ошибка при `instantiate`: неизвестный импорт `shop::stock`.


</details>

<details>
<summary>Создавайте `Engine` и `Module` внутри каждого запроса.</summary>


Ответ тот же, но каждый запрос заново компилирует плагин.


</details>

## Ошибки новичка

- ❌ Один `Store` на все запросы → ✅ новый на каждый: память в нём не уменьшается.
- ❌ `unwrap()` на вызове плагина → ✅ обработать: плагин чужой.
- ❌ Доверять числу из плагина → ✅ проверить: скидка от 0 до 100.
- ❌ `Engine` с разными настройками для модуля и `Store` → ✅ один общий.

## Итоги

- Компиляция одна, запусков много.
- Хозяин решает, какие функции есть у гостя.
- Ошибка гостя не роняет хозяина.

**Дальше:** сколько весит и как быстро работает собранный код — [модуль 09](../09-size-and-performance/overview.ru.md).

## Связанные материалы

- [Компонентная модель](../07-component-model/overview.ru.md)
- [WASI](../06-wasi/overview.ru.md)
- [Веб на Rust](../../../rust-web/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Wasmtime: embedding in Rust](https://docs.wasmtime.dev/lang-rust.html)
- [Crate wasmtime](https://docs.rs/wasmtime/latest/wasmtime/)
- [Linker](https://docs.rs/wasmtime/latest/wasmtime/struct.Linker.html)
