---
title: "01 · Основы и Cargo: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 01 · Основы и Cargo: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Rust — компилируемый язык со статической типизацией, который проверяет безопасность работы с памятью на этапе компиляции, без сборщика мусора. Модуль открывает трек: он показывает, как создать проект командой `cargo`, как объявлять переменные и типы и как компилятор помогает искать ошибки. Знакомство с другим языком, например [Go](../../../golang/modules/01-basics-and-toolchain/basics.ru.md) или [C#](../../../csharp/modules/01-dotnet-platform/overview.ru.md), помогает, но не обязательно. К концу модуля читатель умеет:

- создавать пакет и запускать, собирать и проверять его через `cargo`;
- объявлять переменные (`let`, `let mut`, константы) и понимать затенение;
- выбирать числовые типы и преобразовывать их без потери данных;
- писать функции-выражения, циклы и `match`.

## Модель: строгий редактор с хорошими подсказками

В Rust компилятор — строгий редактор: он не пропускает программу, в которой может быть гонка данных, использование освобождённой памяти или необработанный вариант. Аналогия: корректор, который возвращает текст, пока в нём есть ошибка, но каждый раз пишет, что именно исправить и как. Для этого язык вводит правила: переменная по умолчанию **неизменяемая** (`let`), изменяемая помечается `mut`; типы не смешиваются неявно; почти всё является **выражением** и возвращает значение. **Cargo** — инструмент сборки и менеджер пакетов: `Cargo.toml` описывает пакет и зависимости, `src/main.rs` — код.

```mermaid
flowchart LR
  T["Cargo.toml: package, dependencies"] --> C["cargo build / run / check / test"]
  S["src/main.rs"] --> C
  C -->|"rustc: types, borrows, exhaustiveness"| B["target/debug or target/release"]
  C -->|"error[E0384] + help"| S
```

## Cargo

`cargo new learn` создаёт пакет: `Cargo.toml` с описанием и `src/main.rs` с кодом.

`src/main.rs`:

```rust
fn main() {
    println!("Hello, Rust!");
}
```

```console
$ cargo run -q
Hello, Rust!
$ cargo build
    Finished `dev` profile [unoptimized + debuginfo] target(s) in 0.02s
$ cargo build --release
    Finished `release` profile [optimized] target(s) in 0.31s
```

| Команда | Действие |
|---|---|
| `cargo run` | собрать и запустить |
| `cargo build` | собрать в `target/debug` |
| `cargo build --release` | оптимизированная сборка в `target/release` |
| `cargo check` | только проверить, быстрее сборки |
| `cargo test` | запустить тесты |

## Переменные

```rust
const MAX_RETRIES: u32 = 3;

fn main() {
    let count = 1; // immutable
    let mut total = 10;
    total += count;

    let input = "42";
    let input: i32 = input.parse().expect("not a number"); // shadowing: a new variable
    println!("{total} {input} {MAX_RETRIES}");
}
```

```text
11 42 3
```

```rust
fn main() {
    let x = 1;
    println!("{x}");
    x = 2;
    println!("{x}");
}
```

```text
error[E0384]: cannot assign twice to immutable variable `x`
 --> main.rs:4:5
  |
2 |     let x = 1;
  |         - first assignment to `x`
3 |     println!("{x}");
4 |     x = 2;
  |     ^^^^^ cannot assign twice to immutable variable
  |
help: consider making this binding mutable
  |
2 |     let mut x = 1;
  |         +++
```

Затенение (shadowing) создаёт новую переменную, возможно другого типа, а `mut` меняет значение той же.

## Типы

```rust
fn main() {
    let small: u8 = 255;
    let big = 1_000_000_i64;
    let ratio = 0.5; // f64 by default
    let letter = 'é'; // a Unicode scalar value, 4 bytes
    let pair: (i32, &str) = (7, "seven");
    let (number, name) = pair;
    let days = [1, 2, 3]; // a fixed-size array

    println!(
        "{small} {big} {ratio} {letter} {number} {name} {days:?} {}",
        days.len()
    );
    println!("{} {} {}", i32::MIN, i32::MAX, size_of::<char>());
}
```

```text
255 1000000 0.5 é 7 seven [1, 2, 3] 3
-2147483648 2147483647 4
```

Смешивать числовые типы нельзя:

```rust
fn main() {
    let a: i32 = 1;
    let b: i64 = 2;
    println!("{}", a + b);
}
```

```text
error[E0308]: mismatched types
 --> main.rs:4:24
  |
4 |     println!("{}", a + b);
  |                        ^ expected `i32`, found `i64`
```

```rust
fn main() {
    let a: i32 = 300;
    println!("{}", i64::from(a)); // lossless
    println!("{}", a as u8); // truncates
    println!("{:?}", u8::try_from(a)); // checked
    println!("{} {}", -1.9_f64 as i32, 1e20_f64 as i32);
}
```

```text
300
44
Err(TryFromIntError(PosOverflow))
-1 2147483647
```

`From` — только преобразования без потерь, `TryFrom` возвращает ошибку, `as` молча обрезает (а для вещественных в целые — насыщает до границ).

## Функции и выражения

```rust
fn square(x: i32) -> i32 {
    x * x // no semicolon: this is the return value
}

fn main() {
    let size = if square(5) > 20 { "big" } else { "small" };
    let block = {
        let a = 2;
        a * 10
    };
    println!("{size} {block}");
}
```

```text
big 20
```

Точка с запятой превращает выражение в оператор без значения:

```rust
fn square(x: i32) -> i32 {
    x * x;
}

fn main() {
    println!("{}", square(2));
}
```

```text
error[E0308]: mismatched types
 --> main.rs:1:22
  |
1 | fn square(x: i32) -> i32 {
  |    ------            ^^^ expected `i32`, found `()`
  |    |
  |    implicitly returns `()` as its body has no tail or `return` expression
2 |     x * x;
  |          - help: remove this semicolon to return this value
```

## Циклы

```rust
fn main() {
    for i in 0..3 {
        print!("{i} ");
    }
    for i in (1..=3).rev() {
        print!("{i} ");
    }
    println!();

    let mut n = 0;
    let first = loop {
        n += 7;
        if n % 5 == 0 {
            break n; // loop can produce a value
        }
    };
    println!("{first}");

    'outer: for a in 1..10 {
        for b in 1..10 {
            if a * b == 12 {
                println!("{a} * {b}");
                break 'outer;
            }
        }
    }

    let mut left = 3;
    while left > 0 {
        left -= 1;
    }
    println!("{left}");
}
```

```text
0 1 2 3 2 1 
35
2 * 6
0
```

## match

```rust
fn describe(n: i32) -> &'static str {
    match n {
        0 => "zero",
        1 | 2 => "small",
        3..=9 => "medium",
        x if x < 0 => "negative",
        _ => "large",
    }
}

fn main() {
    for n in [0, 2, 5, -4, 100] {
        print!("{} ", describe(n));
    }
    println!();
}
```

```text
zero small medium negative large 
```

Ветви проверяются сверху вниз. Если убрать `_`, программа не скомпилируется: случаи покрыты не все.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| системные программы, где нужна скорость и контроль над памятью | Rust | [Python](../../../python/overview.ru.md) (медленнее) |
| сервисы и утилиты с одним бинарником и без сборщика мусора | Rust или [Go](../../../golang/overview.ru.md) | интерпретируемый язык с зависимостями |
| быстрый прототип, скрипт | [Python](../../../python/overview.ru.md) | Rust (строгая проверка замедляет первую версию) |
| гарантия отсутствия гонок и висячих ссылок в коде | Rust (проверка на этапе компиляции) | C++ без дисциплины |
| команда, которой нужен простой язык с быстрым обучением | [Go](../../../golang/overview.ru.md) | Rust (круче порог входа) |

Сравнение с аналогами: Rust даёт тот же уровень скорости, что и C++, но проверяет память компилятором; [Go](../../../golang/modules/01-basics-and-toolchain/basics.ru.md) проще и использует сборщик мусора; [C#](../../../csharp/modules/01-dotnet-platform/overview.ru.md) работает на виртуальной машине. Цена Rust — более долгое обучение и более медленная компиляция. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выведет `let x = 5; let x = x * 2; { let x = "inner"; println!("{x}"); } println!("{x}");`?
2. Что произойдёт при `let a: u8 = "255".parse().unwrap(); a + 1` в режиме отладки и в `--release`?
3. Чем `i32::from(a)`, `u8::try_from(a)` и `a as u8` отличаются при `a: i32 = 300`?

<details>
<summary>Ответы</summary>

1. `inner` и затем `10`: внутренний блок затеняет `x` только внутри себя, а внешний `x` после второго `let` равен 10 (затенение создаёт новую переменную).
2. В отладке — паника `attempt to add with overflow`, в `--release` проверки нет и результат оборачивается в `0`; для явного поведения есть `wrapping_add`, `checked_add` (вернёт `None`) и `saturating_add`.
3. `i32::from` — без потерь (для `From` доступны только расширения), `u8::try_from(300)` — `Err(TryFromIntError(PosOverflow))`, а `300 as u8` молча усекается до `44`.

</details>

## Итоги

- `cargo new`, `run`, `build`, `check`, `test` — основной рабочий цикл; `cargo check` быстрее полной сборки.
- Переменные неизменяемы по умолчанию; `mut` разрешает изменение, а повторный `let` создаёт новую переменную (затенение), в том числе другого типа.
- Числовые типы не смешиваются: `From` — без потерь, `TryFrom` — с проверкой, `as` — молча усекает и насыщает.
- Блок и `if` — выражения, значение блока — последнее выражение без точки с запятой.
- `match` обязан покрывать все случаи; ветви проверяются сверху вниз, а `loop` может возвращать значение через `break`.

**Дальше:** как Rust управляет памятью без сборщика мусора — владение и заимствование — в [модуле 02](../02-ownership-and-borrowing/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Основы Go](../../../golang/modules/01-basics-and-toolchain/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [The Book: common programming concepts](https://doc.rust-lang.org/book/ch03-00-common-programming-concepts.html)
- [Reference: numeric types](https://doc.rust-lang.org/reference/types/numeric.html)
- [Reference: type cast expressions](https://doc.rust-lang.org/reference/expressions/operator-expr.html#type-cast-expressions)
- [std::fmt](https://doc.rust-lang.org/std/fmt/)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Edition Guide](https://doc.rust-lang.org/edition-guide/)
