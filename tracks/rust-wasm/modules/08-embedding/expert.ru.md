---
title: "08 · Встраивание в приложение: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 08 · Встраивание в приложение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Быстрый запуск

`src/bin/speed.rs`:

```rust
use std::time::Instant;
use wasmtime::{Engine, InstancePre, Linker, Module, Result, Store};

fn main() -> Result<()> {
    let engine = Engine::default();
    let bytes = std::fs::read("rule.wasm")?;

    let start = Instant::now();
    let module = Module::new(&engine, &bytes)?;
    let compile = start.elapsed();

    let ready = module.serialize()?; // machine code: keep it in a file
    let start = Instant::now();
    // SAFETY: the bytes were made by this very version of Wasmtime and nobody changed them.
    let module = unsafe { Module::deserialize(&engine, &ready)? };
    let load = start.elapsed();

    let mut linker = Linker::new(&engine);
    linker.func_wrap("shop", "stock", |_: u32| 500_u32)?;
    let pre: InstancePre<()> = linker.instantiate_pre(&module)?; // imports are found once
    let start = Instant::now();
    for _ in 0..1000 {
        let mut store = Store::new(&engine, ());
        pre.instantiate(&mut store)?;
    }
    let launch = start.elapsed() / 1000;

    println!("loading ready code is at least 5 times faster than compiling: {}", load * 5 < compile);
    println!("a new instance takes under 200 microseconds: {}", launch.as_micros() < 200);
    Ok(())
}
```

```bash
cargo run -q --release --bin speed
```

```text
loading ready code is at least 5 times faster than compiling: true
a new instance takes under 200 microseconds: true
```

- **Компиляция** — самая дорогая часть. `serialize` сохраняет машинный код, `Config::cache` делает это автоматически.
- **`deserialize` — `unsafe`**: подделанный файл выполнит что угодно. Читайте только то, что сами записали.
- **`InstancePre`** связывает импорты один раз.
- Для тысяч запусков в секунду есть `PoolingAllocationConfig`: места под память готовят заранее.

Поэтому «новый экземпляр на запрос» реален: он стоит микросекунды, а не миллисекунды.

## Ловушка и память гостя

`src/bin/trap.rs`:

```rust
use wasmtime::{Engine, Instance, Module, Result, Store};

fn main() -> Result<()> {
    let engine = Engine::default();
    let module = Module::new(&engine, r#"(module
        (memory (export "memory") 1)
        (func $inner (param i32) (result i32) local.get 0 i32.load)
        (func (export "read") (param i32) (result i32) local.get 0 call $inner))"#)?;
    let mut store = Store::new(&engine, ());
    let instance = Instance::new(&mut store, &module, &[])?;
    let read = instance.get_typed_func::<u32, i32>(&mut store, "read")?;
    println!("{}", read.call(&mut store, 0)?);
    println!("{:?}", read.call(&mut store, 70_000).unwrap_err());

    // The pointer from the module is only a number: the host checks it.
    let memory = instance.get_memory(&mut store, "memory").unwrap();
    println!("{:?}", memory.data(&store).get(65_530..65_540));
    Ok(())
}
```

```bash
cargo run -q --bin trap
```

```text
0
error while executing at wasm backtrace:
    0:     0x34 - <unknown>!inner
    1:     0x3c - <unknown>!<wasm function 1>

Caused by:
    0: memory fault at wasm address 0x11170 in linear memory of size 0x10000
    1: wasm trap: out of bounds memory access

None
```

- В следе есть имена функций и смещения в файле. Для строк Rust нужны отладочные данные.
- Указатель, пришедший от гостя, — просто число. `memory.data(&store)` даёт срез на время, пока гость не работает, а `get` не паникует при неверных границах.
- Складывая `ptr + len`, помните о переполнении: `ptr.checked_add(len)`.

## Справочник

| Тип | Сколько | Потоки |
|---|---|---|
| `Engine` | один | `Send + Sync`, дешёвый `clone` |
| `Module`, `Component` | на плагин | `Send + Sync` |
| `Linker`, `InstancePre` | на набор функций | общий |
| `Store<T>` | на запуск | один поток за раз |

Другие среды: **Wasmer** (несколько компиляторов), **wasmi** (интерпретатор, работает и без `std`), **WAMR** (микроконтроллеры), **Extism** (готовые плагины для многих языков поверх Wasmtime).

## Безопасность

Песочница держится на правильности среды: следите за обновлениями Wasmtime. Вредный плагин может ещё:

- считать долго — пределы;
- измерять время и угадывать чужие данные — для взаимно недоверяющих клиентов берут разные процессы;
- вернуть неверный ответ — проверка;
- писать гигабайты в журнал — предел вывода;
- напасть через ваши функции: каждая — дверь.

## Подвохи

- **`set_epoch_deadline`** без `increment_epoch` не сработает никогда.
- **Забытый `set_fuel`** при `consume_fuel(true)`: топлива ноль, ловушка на первой команде.
- **После ловушки** экземпляр можно вызвать снова, но его память в середине работы. Возьмите новый `Store`.
- **Компоненты** после ловушки отказывают в повторном входе сами.
- **Паника в функции хозяина** проходит сквозь гостя и роняет запрос: возвращайте `Result`.

## Вопросы с собеседований

<details>
<summary>Чем `Module` отличается от `Instance`?</summary>


Скомпилированный код против кода с памятью.


</details>

<details>
<summary>Зачем `Store`?</summary>


Владеет всем, что создано за запуск, и состоянием хозяина.


</details>

<details>
<summary>Как гость вызывает хозяина?</summary>


Через импорты, которые дал `Linker`.


</details>

<details>
<summary>epoch или топливо?</summary>


Время дёшево против точного повторимого счёта.


</details>

<details>
<summary>Как ограничить память?</summary>


`StoreLimits` через `limiter`.


</details>

<details>
<summary>Почему `deserialize` — `unsafe`?</summary>


Машинный код из файла выполняется без проверки.


</details>

<details>
<summary>Что делать после ловушки?</summary>


Выбросить `Store`, вернуть ошибку.


</details>

<details>
<summary>Можно ли делить `Store` между потоками?</summary>


Передавать можно, пользоваться одновременно — нет.


</details>

<details>
<summary>Достаточно ли песочницы?</summary>


Нет: нужны пределы, проверка ответов и обновления.


</details>

<details>
<summary>Чем WebAssembly лучше `.so`?</summary>


Сбой и чужой код не трогают процесс.


</details>

## Чек-лист code review

- `Engine` и `Module` создаются один раз.
- Есть пределы времени, памяти и вывода.
- Ответ гостя проверен.
- Функции хозяина не принимают путей и адресов.
- `deserialize` читает только свои файлы.
- Сбой плагина записан и не виден как ошибка магазина.

## Связанные материалы

- [Компонентная модель](../07-component-model/overview.ru.md)
- [WASI](../06-wasi/overview.ru.md)
- [Веб на Rust](../../../rust-web/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Wasmtime: security](https://docs.wasmtime.dev/security.html)
- [Fast instantiation](https://docs.wasmtime.dev/examples-fast-instantiation.html)
- [Pre-compiling](https://docs.wasmtime.dev/examples-pre-compiling-wasm.html)
