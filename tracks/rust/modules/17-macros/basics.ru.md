---
title: "17 · Макросы: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 17-macros
part: 3
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-24
---

# 17 · Макросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Обобщения из [модуля 08](../08-traits-and-generics/basics.ru.md) убирают повторение, пока различаются только типы. Если различаются форма кода, число аргументов или нужно породить объявления, обобщения бессильны. Для этого служат макросы (macros): код, который пишет код на этапе компиляции. Модуль описывает декларативные макросы `macro_rules!`. К концу модуля читатель умеет:

- писать макрос с несколькими вариантами (arms) и разбирать вызов;
- использовать повторения `$( … ),*` и нужные виды фрагментов;
- порождать структуры, перечисления и реализации из одного описания;
- читать ошибку «no rules expected» и знать про гигиену макросов.

## Модель: штамп с шаблоном

Макрос — штамп: в одной части шаблона описано, что искать в вызове (**образец**, matcher), в другой — какой код вставить (**подстановка**, transcriber). Компилятор сопоставляет вызов с вариантами сверху вниз и подставляет код **до** проверки типов, поэтому макрос способен делать то, что функция не может: принимать переменное число аргументов, создавать имена и типы. **Фрагмент (fragment)** — вид захватываемого куска кода: `expr` (выражение), `ident` (имя), `ty` (тип), `literal` (литерал) и другие. **Гигиена** — локальные имена внутри макроса не пересекаются с именами в месте вызова.

```mermaid
flowchart LR
  C["call: macro!(...)"] --> M["match arms top to bottom"]
  M -->|"first match"| T["transcribe code"]
  T --> K["compiler type-checks the result"]
  M -->|"no match"| E["error: no rules expected"]
```

## Правила и ветви

```rust
macro_rules! greet {
    () => {
        println!("hello")
    };
    ($name:expr) => {
        println!("hello, {}", $name)
    };
    (twice $name:expr) => {
        greet!($name);
        greet!($name);
    };
}

fn main() {
    greet!();
    greet!("Ann");
    greet!(twice "Bob");
}
```

```text
hello
hello, Ann
hello, Bob
hello, Bob
```

Ветви проверяются сверху вниз, срабатывает первая подошедшая. Восклицательный знак при вызове отличает макрос от функции.

## Повторения

```rust
use std::collections::BTreeMap;

macro_rules! map {
    ($($key:expr => $value:expr),* $(,)?) => {{
        let mut map = BTreeMap::new();
        $( map.insert($key, $value); )*
        map
    }};
}

fn main() {
    let ages = map! {
        "ann" => 30,
        "bob" => 25, // the trailing comma is accepted
    };
    println!("{ages:?}");
}
```

```text
{"ann": 30, "bob": 25}
```

`*` — ноль или больше, `+` — один или больше, `?` — ноль или один.

## Генерация элементов

```rust
macro_rules! ids {
    ($($name:ident),+) => {
        $(
            #[derive(Debug, Clone, Copy, PartialEq)]
            pub struct $name(pub u64);

            impl $name {
                pub const KIND: &'static str = stringify!($name);
            }
        )+
    };
}

ids!(UserId, OrderId);

fn main() {
    println!("{:?} {}", UserId(1), UserId::KIND);
    println!("{:?} {}", OrderId(2), OrderId::KIND);
}
```

```text
UserId(1) UserId
OrderId(2) OrderId
```

## Типы фрагментов

Спецификатор после двоеточия говорит, что должно стоять на этом месте. Несовпадение — ошибка компиляции:

```rust
macro_rules! square {
    ($x:literal) => {
        $x * $x
    };
}

fn main() {
    let n = 3;
    square!(n);
}
```

```text
error: no rules expected `n`
 --> main.rs:9:13
  |
1 | macro_rules! square {
  | ------------------- when calling this macro
...
9 |     square!(n);
  |             ^ no rules expected this token in macro call
  |
note: while trying to match meta-variable `$x:literal`
 --> main.rs:2:6
  |
2 |     ($x:literal) => {
  |      ^^^^^^^^^^
```

## Сценарий: статусы заказа из одного списка

Статусы заказа нужны сразу в трёх видах: перечисление, текст для API и разбор из текста. Если держать три копии списка, при добавлении статуса одну из них забудут. Макрос порождает все три из одного списка.

```rust
// Generates an enum, its text form and parsing from one list of names.
macro_rules! status_enum {
    ($name:ident { $($variant:ident => $text:literal),+ $(,)? }) => {
        #[derive(Debug, Clone, Copy, PartialEq)]
        enum $name {
            $($variant),+
        }

        impl $name {
            const ALL: &[$name] = &[$($name::$variant),+];

            fn as_str(self) -> &'static str {
                match self {
                    $($name::$variant => $text),+
                }
            }

            fn parse(text: &str) -> Option<$name> {
                match text {
                    $($text => Some($name::$variant),)+
                    _ => None,
                }
            }
        }
    };
}

status_enum!(OrderStatus {
    New => "new",
    Paid => "paid",
    Shipped => "shipped",
});

macro_rules! square {
    ($x:expr) => {{
        let x = $x; // the macro's own `x` does not clash with the caller's `x`
        x * x
    }};
}

fn main() {
    for status in OrderStatus::ALL {
        println!("{:?} <-> {}", status, status.as_str());
    }
    println!("{:?} {:?}", OrderStatus::parse("paid"), OrderStatus::parse("lost"));

    let x = 2;
    println!("{} {}", square!(x + 1), square!(3));
}
```

```text
New <-> new
Paid <-> paid
Shipped <-> shipped
Some(Paid) None
9 9
```

### Разбор

- `$name:ident` — имя, `$variant:ident` — идентификатор, `$text:literal` — литерал. Повторение `$( … ),+` разворачивается для каждой строки списка; в трёх местах одно и то же повторение даёт `enum`, `match` в `as_str` и `match` в `parse`.
- Добавление статуса — одна строка в вызове `status_enum!`: перечисление, текст и разбор обновляются вместе, а `ALL` перечисляет все варианты.
- `square!(x + 1)` печатает `9`, а не `5`: фрагмент `expr` разбирается как единое выражение, и скобки не нужны (в Си-макросе без скобок получилось бы `x + 1 * x + 1`). Внутренний `x` макроса не мешает внешнему `x`: это гигиена (hygiene) макросов.
- Макрос раскрывается при компиляции, поэтому ошибки в нём выглядят как ошибки обычного кода, а не как сбой во время выполнения.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| переменное число аргументов (`vec!`, `println!`) | `macro_rules!` | функция (в Rust нет перегрузки) |
| порождение однотипных объявлений из списка | `macro_rules!` | копирование вручную |
| повторение логики для разных типов | обобщения и трейты ([модуль 08](../08-traits-and-generics/basics.ru.md)) | макрос |
| `derive` для собственных типов, атрибуты | процедурный макрос (продвинутый уровень) | `macro_rules!` |
| простая функция в одну строку | функция | макрос (хуже читается и отлаживается) |

Сравнение с аналогами: Ближайшие аналоги: [генераторы исходного кода и рефлексия в C#](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md), [`go generate`](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md) и [декораторы Python](../../../python/modules/10-decorators-and-closures/overview.ru.md). Макросы Rust работают над деревом токенов до проверки типов и безопасны по гигиене, в отличие от текстовых макросов Си; плата — трудночитаемые сообщения об ошибках. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выведет `greet!(twice "Bob")` и почему сработал третий вариант, а не второй?
2. Что произойдёт, если вызвать `square!(n)` для варианта `($x:literal)` из раздела о фрагментах?
3. Как расширить сценарий, чтобы добавить статус `Cancelled` с текстом `"cancelled"`?

<details>
<summary>Ответы</summary>

1. Два раза `hello, Bob`: варианты проверяются сверху вниз, а второй (`$name:expr`) не подходит, потому что `twice` не начинает выражение вместе с `"Bob"`; сопоставляется третий.
2. Ошибка компиляции `no rules expected \`n\``: `n` — идентификатор, а не литерал; чтобы принять переменную, нужен фрагмент `expr`.
3. Добавить строку `Cancelled => "cancelled",` в вызов `status_enum!`; перечисление, `as_str`, `parse` и `ALL` обновятся автоматически.

</details>

## Итоги

- `macro_rules!` сопоставляет вызов с вариантами сверху вниз и подставляет код до проверки типов.
- Повторения `$( … ),*`, `+`, `?` разворачивают список в нужное число элементов.
- Виды фрагментов (`expr`, `ident`, `ty`, `literal`) задают, что допустимо в позиции; несовпадение — ошибка «no rules expected».
- Макрос порождает объявления: структуры, перечисления и `impl` из одного описания.
- Гигиена не даёт локальным именам макроса пересечься с именами вызывающего.

**Дальше:** как выйти за границы, которые безопасный Rust устанавливает, — `unsafe` и вызов кода на C — в [модуле 18](../18-unsafe-and-ffi/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [Рефлексия и source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Декораторы и замыкания в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Рефлексия, unsafe и кодогенерация в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)

## Источники

- [Reference: macros by example](https://doc.rust-lang.org/reference/macros-by-example.html)
- [Reference: procedural macros](https://doc.rust-lang.org/reference/procedural-macros.html)
- [The Book: macros](https://doc.rust-lang.org/book/ch20-05-macros.html)
- [syn](https://docs.rs/syn/3.0.10/syn/)
- [quote](https://docs.rs/quote/1.0.47/quote/)
- [proc_macro](https://doc.rust-lang.org/proc_macro/)
