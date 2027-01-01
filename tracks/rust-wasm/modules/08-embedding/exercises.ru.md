---
title: "Упражнения: 08 · Встраивание в приложение"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Упражнения: 08 · Встраивание в приложение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Ответ на языке магазина

**Задача:** оберните плагин типом `Rule`, чей метод возвращает `Percent`, `TooSlow` или `Broken`. Остальной код магазина не должен знать о Wasmtime.

<details>
<summary>Подсказка</summary>


`downcast_ref::<Trap>()` отличает ловушки друг от друга.


</details>

<details>
<summary>Решение</summary>


`src/bin/ex1.rs`:

```rust
use wasmtime::{Config, Engine, Instance, Module, Result, Store, Trap};

/// What can happen to a plugin, in words of the shop.
#[derive(Debug, PartialEq)]
enum Outcome { Percent(u32), TooSlow, Broken(String) }

struct Rule { engine: Engine, module: Module }

impl Rule {
    fn new(text: &str) -> Result<Self> {
        let engine = Engine::new(Config::new().consume_fuel(true))?;
        let module = Module::new(&engine, text)?;
        Ok(Self { engine, module })
    }

    fn ask(&self, count: u32) -> Outcome {
        let call = || -> Result<u32> {
            let mut store = Store::new(&self.engine, ()); // a fresh launch: nothing is left from the last one
            store.set_fuel(10_000)?;
            let rule = Instance::new(&mut store, &self.module, &[])?;
            rule.get_typed_func::<u32, u32>(&mut store, "discount")?.call(&mut store, count)
        };
        match call() {
            Ok(percent @ 0..=100) => Outcome::Percent(percent),
            Ok(percent) => Outcome::Broken(format!("{percent}%")),
            Err(e) => match e.downcast_ref::<Trap>() {
                Some(Trap::OutOfFuel) => Outcome::TooSlow,
                Some(trap) => Outcome::Broken(trap.to_string()),
                None => Outcome::Broken(e.to_string()),
            },
        }
    }
}

fn main() -> Result<()> {
    for body in ["local.get 0", "(loop br 0) unreachable", "unreachable", "i32.const 500"] {
        let rule = Rule::new(&format!(r#"(module (func (export "discount") (param i32) (result i32) {body}))"#))?;
        println!("{:?}", rule.ask(15));
    }
    let wrong = Rule::new("(module)")?;
    println!("{:?}", wrong.ask(1));
    Ok(())
}
```

```bash
cargo run -q --bin ex1
```

```text
Percent(15)
TooSlow
Broken("wasm trap: wasm `unreachable` instruction executed")
Broken("500%")
Broken("failed to find function export `discount`")
```

Пять плагинов — пять исходов. Скидка 500 % отсеяна тут же, как и плагин без нужной функции.


</details>

## 2. Сколько хранить

**Задача:** у магазина 300 клиентов с плагинами, 200 запросов в секунду. Что держать в памяти, что создавать, что на диске?

<details>
<summary>Подсказка</summary>


Три времени жизни: программа, плагин, запрос.


</details>

<details>
<summary>Решение</summary>

Один `Engine` и один `Linker`. `InstancePre` на плагин — в кэше с вытеснением, ключ — хеш файла. Скомпилированный код — на диске своего сервера через `Config::cache`. `Store` — на запрос, с пределами. Новый плагин сначала проверяют на пробных данных, потом заменяют в кэше.

</details>

## 3. Найти дыру

**Задача:** плагину дали функцию для чтения своих настроек. Что не так?

```rust
linker.func_wrap("shop", "read_setting", |mut c: Caller<'_, State>, ptr: u32, len: u32| -> Result<u32> {
    let name = read_string(&mut c, ptr, len)?;
    let text = std::fs::read_to_string(format!("settings/{}/{name}", c.data().client))?;
    Ok(text.trim().parse()?)
})?;
```

<details>
<summary>Подсказка</summary>


Что, если имя — `../other/secret`?


</details>

<details>
<summary>Решение</summary>

Хозяин сам открывает файл с полными правами, и песочница не помогает: имя ведёт в чужую папку. Лучше загрузить настройки клиента в `HashMap` до запуска и искать по ключу. Тогда путей нет совсем.

</details>
