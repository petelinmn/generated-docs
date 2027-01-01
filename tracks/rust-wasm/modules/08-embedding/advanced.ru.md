---
title: "08 · Встраивание в приложение: продвинутая теория"
lang: ru
track: rust-wasm
kind: module
doc: advanced
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 08 · Встраивание в приложение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Пределы

В плагине есть вечный цикл и жадная функция. Три защиты сразу:

`src/bin/limits.rs`:

```rust
use std::{thread, time::{Duration, Instant}};
use wasmtime::{Config, Engine, Linker, Module, Result, Store, StoreLimits, StoreLimitsBuilder, Trap, UpdateDeadline};

fn main() -> Result<()> {
    let mut config = Config::new();
    config.epoch_interruption(true).consume_fuel(true);
    let engine = Engine::new(&config)?;
    let module = Module::from_file(&engine, "rule.wasm")?;
    let mut linker = Linker::<StoreLimits>::new(&engine);
    linker.func_wrap("shop", "stock", |_: u32| 500_u32)?;

    // A clock for all launches: one tick every 10 ms.
    let ticker = engine.clone();
    thread::spawn(move || loop { thread::sleep(Duration::from_millis(10)); ticker.increment_epoch() });

    let launch = |fuel: u64, ticks: u64| -> Result<Store<StoreLimits>> {
        let limits = StoreLimitsBuilder::new().memory_size(16 << 20).instances(1).build(); // 16 MB
        let mut store = Store::new(&engine, limits);
        store.limiter(|limits| limits);
        store.set_fuel(fuel)?;
        store.set_epoch_deadline(ticks);
        store.epoch_deadline_callback(|_| Ok(UpdateDeadline::Interrupt));
        Ok(store)
    };

    // 1. Time: an endless loop is stopped from outside.
    let mut store = launch(u64::MAX, 10)?;
    let rule = linker.instantiate(&mut store, &module)?;
    let start = Instant::now();
    let error = rule.get_typed_func::<(), ()>(&mut store, "forever")?.call(&mut store, ()).unwrap_err();
    println!("{:?}, in time: {}", error.downcast_ref::<Trap>(), start.elapsed() < Duration::from_secs(1));

    // 2. Work: every instruction costs fuel, the answer is the same on any machine.
    let mut store = launch(100_000, 1000)?;
    let rule = linker.instantiate(&mut store, &module)?;
    let before = store.get_fuel()?;
    rule.get_typed_func::<(u32, u32), u32>(&mut store, "discount")?.call(&mut store, (1, 5))?;
    println!("a discount costs {} units", before - store.get_fuel()?);
    let error = rule.get_typed_func::<(), ()>(&mut store, "forever")?.call(&mut store, ()).unwrap_err();
    println!("{:?}", error.downcast_ref::<Trap>());

    // 3. Memory: growth over the limit is refused, and the plugin itself gives up.
    let mut store = launch(u64::MAX, 1000)?;
    let rule = linker.instantiate(&mut store, &module)?;
    let error = rule.get_typed_func::<(), u32>(&mut store, "greedy")?.call(&mut store, ()).unwrap_err();
    println!("{:?}", error.downcast_ref::<Trap>());
    Ok(())
}
```

```bash
cargo run -q --bin limits
```

```text
Some(Interrupt), in time: true
a discount costs 13 units
Some(OutOfFuel)
Some(UnreachableCodeReached)
```

| | epoch | топливо (fuel) |
|---|---|---|
| что считает | отрезки времени | команды |
| цена | малая | заметная |
| ответ повторим | нет | да |
| когда брать | защита от зависания | тарификация, одинаковый результат |

**Память.** `vec!` запросил больше 16 МБ, среда отказала, и Rust внутри плагина остановился ловушкой. Хозяин цел.

Пределы действуют на код гостя. Если функция **хозяина** ждёт сеть десять секунд, epoch её не прервёт: ставьте предел и там.

## Плагины-компоненты

С числами далеко не уйдёшь. Плагин из [прошлого модуля](../07-component-model/overview.ru.md) принимает список записей:

`wit/shop.wit`:

```wit
package shop:pricing@1.0.0;

interface rules {
  enum kind { green, black }
  record line { name: string, kind: kind, price: u32, count: u32 }
  variant refusal { empty, too-many(u32) }
  total: func(lines: list<line>) -> result<u32, refusal>;
}

world plugin {
  export rules;
}
```

`src/bin/component.rs`:

```rust
use wasmtime::{Config, Engine, Result, Store, component::{Component, Linker, ResourceTable, bindgen}};
use wasmtime_wasi::{WasiCtx, WasiCtxView, WasiView};

bindgen!({ world: "plugin", path: "wit" }); // types of Rust from the same contract

use exports::shop::pricing::rules::{Kind, Line};

struct State { wasi: WasiCtx, table: ResourceTable }

impl WasiView for State {
    fn ctx(&mut self) -> WasiCtxView<'_> {
        WasiCtxView { ctx: &mut self.wasi, table: &mut self.table }
    }
}

fn main() -> Result<()> {
    let engine = Engine::new(&Config::new())?;
    let component = Component::from_file(&engine, "discount.wasm")?;
    let mut linker = Linker::<State>::new(&engine);
    wasmtime_wasi::p2::add_to_linker_sync(&mut linker)?; // std of the plugin needs it

    // An empty context: no files, no variables, no network.
    let state = State { wasi: WasiCtx::builder().build(), table: ResourceTable::new() };
    let mut store = Store::new(&engine, state);
    let plugin = Plugin::instantiate(&mut store, &component, &linker)?;

    let line = Line { name: "sencha".into(), kind: Kind::Green, price: 450, count: 10 };
    let rules = plugin.shop_pricing_rules();
    println!("{:?}", rules.call_total(&mut store, &[line])?); // the outer Result is a trap, the inner is an answer
    println!("{:?}", rules.call_total(&mut store, &[])?);
    Ok(())
}
```

```bash
cargo run -q --bin component
```

```text
Ok(3825)
Err(Refusal::Empty)
```

`bindgen!` на стороне хозяина — пара к `generate!` у гостя: создаёт типы и методы вызова. Два уровня `Result` говорят о разном: внешний — плагин сломался, внутренний — плагин ответил отказом.

`WasiCtx` пустой: плагин собран с `std` и просит WASI, но за этими функциями ничего нет. Папка только для чтения выдаётся так: `WasiCtx::builder().preopened_dir("data", "/in", FsPerms::ReadOnly)?`.

## Асинхронный хозяин

На сервере с Tokio долгий плагин занял бы поток. Включите `call_async` и `epoch_deadline_async_yield_and_update`: гость будет уступать поток на каждом отрезке. Функции хозяина объявляют через `func_wrap_async`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| нет предела времени | зависший поток | epoch |
| предел только для `memory` | таблицы тоже растут | `table_elements`, `instances` |
| функция хозяина принимает путь | выход из песочницы | номер или имя из списка |
| весь `inherit_stdio` | чужой текст в журнале | свой приёмник с пределом |

## Связанные материалы

- [Компонентная модель](../07-component-model/overview.ru.md)
- [WASI](../06-wasi/overview.ru.md)
- [Веб на Rust](../../../rust-web/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Interrupting wasm execution](https://docs.wasmtime.dev/examples-interrupting-wasm.html)
- [StoreLimitsBuilder](https://docs.rs/wasmtime/latest/wasmtime/struct.StoreLimitsBuilder.html)
- [component::bindgen](https://docs.rs/wasmtime/latest/wasmtime/component/macro.bindgen.html)
