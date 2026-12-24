---
title: "20 · Проектирование и идиомы: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 20 · Проектирование и идиомы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Предыдущие модули дали язык по частям: типы, ошибки, трейты, модули. Идиоматический код — это договорённости, по которым такие части складываются так, чтобы другие разработчики быстро читали интерфейс и не могли его неправильно использовать. К концу модуля читатель умеет:

- выбирать тип параметра: `&str`, `impl AsRef<Path>`, `impl Into<String>`;
- реализовывать стандартные преобразования `FromStr`, `From`, `Display`;
- строить объекты через builder и `Default`;
- защищать инварианты: приватные поля и проверяющий конструктор.

## Модель: интерфейс как договор

Хороший интерфейс отвечает на три вопроса. **Что принимает функция?** Самую общую заимствованную форму (`&str`, `&[T]`) или значение, которое она сохраняет (`impl Into<String>`). **Как создать значение?** Стандартными именами: `FromStr` для `parse`, `From` для `into`, `Default`, builder для многих параметров. **Что гарантирует тип?** Инвариант, который нельзя нарушить снаружи: поле приватно, а единственный способ получить значение — проверяющий конструктор. Тогда проверка выполняется один раз на границе, а внутри системы значение заведомо корректно («parse, don't validate»).

```mermaid
flowchart LR
  I["input: text / numbers"] -->|"FromStr / TryFrom / builder"| V["validated type (private field)"]
  V --> C["core logic: no repeated checks"]
  I -.->|"invalid"| E["error type: Display + Error"]
```

## Параметры функций

```rust
use std::path::Path;

// Borrow the most general form: &str accepts String, &[T] accepts Vec<T>.
fn initials(name: &str) -> String {
    name.split_whitespace()
        .filter_map(|w| w.chars().next())
        .collect()
}

fn extension(path: impl AsRef<Path>) -> Option<String> {
    let ext = path.as_ref().extension()?;
    Some(ext.to_string_lossy().into_owned())
}

struct User {
    name: String,
}

impl User {
    // The value is stored, so take ownership; the caller decides whether to clone.
    fn new(name: impl Into<String>) -> Self {
        User { name: name.into() }
    }
}

fn main() {
    let owned = String::from("Ada Lovelace");
    println!("{} {}", initials(&owned), initials("Alan Turing"));
    println!("{:?} {:?}", extension("a.txt"), extension(Path::new("b")));
    println!("{}", User::new(owned).name);
}
```

```text
AL AT
Some("txt") None
Ada Lovelace
```

Не берите `&String` и `&Vec<T>`: они уже, чем `&str` и `&[T]`, и ничего не дают.

## Стандартные преобразования

```rust
use std::fmt;
use std::str::FromStr;

#[derive(Debug)]
struct Version(u16, u16);

#[derive(Debug)]
struct BadVersion;

impl FromStr for Version {
    type Err = BadVersion;

    fn from_str(s: &str) -> Result<Self, BadVersion> {
        let (a, b) = s.split_once('.').ok_or(BadVersion)?;
        let number = |t: &str| t.parse().map_err(|_| BadVersion);
        Ok(Version(number(a)?, number(b)?))
    }
}

impl fmt::Display for Version {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{}.{}", self.0, self.1)
    }
}

impl From<(u16, u16)> for Version {
    fn from((a, b): (u16, u16)) -> Self {
        Version(a, b)
    }
}

fn main() {
    let parsed: Version = "1.5".parse().unwrap();
    let built: Version = (2, 0).into(); // `into` comes free with `From`
    println!("{parsed} {built} {}", built.to_string()); // `to_string` with `Display`
    println!("{:?}", "x.y".parse::<Version>());
    println!("{:?}", u8::try_from(300u32).is_err());
}
```

```text
1.5 2.0 2.0
Err(BadVersion)
true
```

## Builder

```rust
#[derive(Debug)]
struct Server {
    host: String,
    port: u16,
    workers: usize,
}

struct ServerBuilder {
    host: String,
    port: u16,
    workers: usize,
}

impl Server {
    // Required values go here, optional ones become methods.
    fn builder(host: impl Into<String>) -> ServerBuilder {
        ServerBuilder {
            host: host.into(),
            port: 80,
            workers: 4,
        }
    }
}

impl ServerBuilder {
    fn port(mut self, port: u16) -> Self {
        self.port = port;
        self
    }

    fn workers(mut self, workers: usize) -> Self {
        self.workers = workers;
        self
    }

    fn build(self) -> Result<Server, String> {
        if self.workers == 0 {
            return Err("workers must be positive".into());
        }
        Ok(Server {
            host: self.host,
            port: self.port,
            workers: self.workers,
        })
    }
}

fn main() {
    println!("{:?}", Server::builder("localhost").port(8000).build());
    println!("{:?}", Server::builder("localhost").workers(0).build());
}
```

```text
Ok(Server { host: "localhost", port: 8000, workers: 4 })
Err("workers must be positive")
```

## Default

```rust
#[derive(Debug, Default)]
struct Options {
    verbose: bool,
    retries: u32,
    tags: Vec<String>,
}

fn main() {
    // Enough for plain data with public fields and no invariants.
    let options = Options {
        retries: 3,
        ..Default::default()
    };
    println!("{options:?}");
}
```

```text
Options { verbose: false, retries: 3, tags: [] }
```

## Инварианты

```rust
mod domain {
    pub struct Percent(u8);

    impl Percent {
        pub fn new(value: u8) -> Option<Self> {
            (value <= 100).then_some(Percent(value))
        }
    }
}

fn main() {
    let _checked = domain::Percent::new(50);
    let _forged = domain::Percent(200);
}
```

```text
error[E0603]: tuple struct constructor `Percent` is private
  --> main.rs:13:27
   |
 2 |     pub struct Percent(u8);
   |                        -- a constructor is private if any of the fields is private
...
13 |     let _forged = domain::Percent(200);
   |                           ^^^^^^^ private tuple struct constructor
   |
note: the tuple struct constructor `Percent` is defined here
  --> main.rs:2:5
   |
 2 |     pub struct Percent(u8);
   |     ^^^^^^^^^^^^^^^^^^^^^^^
help: consider making the field publicly accessible
   |
 2 |     pub struct Percent(pub u8);
   |                        +++
```

Единственный путь к значению — конструктор с проверкой, поэтому остальной код может не проверять повторно.

## Сценарий: строка заказа, которую нельзя создать неверной

Сквозной пример собирает приёмы модуля: поле с инвариантом скрыто, преобразование из текста — через `FromStr`, объект — через builder, ошибки — один тип с `Display` и `Error`.

```rust
use std::fmt;
use std::str::FromStr;

mod domain {
    use super::*;

    // Private field: the only way to get a Quantity is the checking constructor.
    #[derive(Debug, Clone, Copy, PartialEq)]
    pub struct Quantity(u32);

    impl Quantity {
        pub fn get(self) -> u32 { self.0 }
    }

    #[derive(Debug, PartialEq)]
    pub enum OrderError {
        BadQuantity(String),
        EmptySku,
    }

    impl fmt::Display for OrderError {
        fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
            match self {
                OrderError::BadQuantity(s) => write!(f, "bad quantity: {s}"),
                OrderError::EmptySku => write!(f, "sku must not be empty"),
            }
        }
    }

    impl std::error::Error for OrderError {}

    impl FromStr for Quantity {
        type Err = OrderError;

        fn from_str(s: &str) -> Result<Self, OrderError> {
            match s.trim().parse::<u32>() {
                Ok(n) if (1..=100).contains(&n) => Ok(Quantity(n)),
                _ => Err(OrderError::BadQuantity(s.to_string())),
            }
        }
    }

    #[derive(Debug)]
    pub struct Line {
        pub sku: String,
        pub quantity: Quantity,
    }

    pub struct LineBuilder {
        sku: String,
        quantity: String,
    }

    impl Line {
        pub fn builder(sku: impl Into<String>) -> LineBuilder {
            LineBuilder { sku: sku.into(), quantity: "1".into() }
        }
    }

    impl LineBuilder {
        pub fn quantity(mut self, q: impl Into<String>) -> Self {
            self.quantity = q.into();
            self
        }

        pub fn build(self) -> Result<Line, OrderError> {
            if self.sku.is_empty() {
                return Err(OrderError::EmptySku);
            }
            Ok(Line { sku: self.sku, quantity: self.quantity.parse()? })
        }
    }
}

use domain::{Line, OrderError};

fn total_units(lines: &[Result<Line, OrderError>]) -> u32 {
    lines.iter().flatten().map(|l| l.quantity.get()).sum()
}

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let lines = vec![
        Line::builder("apple").quantity("3").build(),
        Line::builder("pear").build(),
        Line::builder("kiwi").quantity("500").build(),
        Line::builder("").build(),
    ];
    for line in &lines {
        match line {
            Ok(l) => println!("ok: {} x{}", l.sku, l.quantity.get()),
            Err(e) => println!("error: {e}"),
        }
    }
    println!("units: {}", total_units(&lines));

    let first = Line::builder("fig").quantity("2").build()?; // `?` converts into Box<dyn Error>
    println!("{first:?}");
    Ok(())
}
```

```text
ok: apple x3
ok: pear x1
error: bad quantity: 500
error: sku must not be empty
units: 4
Line { sku: "fig", quantity: Quantity(2) }
```

### Разбор

- Поле `Quantity` приватное и находится в модуле `domain`: снаружи значение получить можно только через `"3".parse()`, который проверяет диапазон 1–100. Остальной код не проверяет количество повторно.
- `build` использует `?` на `self.quantity.parse()`: `OrderError` возвращается как есть. В `main` `?` превращает его в `Box<dyn Error>` благодаря реализации `Error` ([модуль 05](../05-error-handling/basics.ru.md)).
- В выводе `kiwi` с количеством 500 и пустой `sku` дают разные ошибки, а `units: 4` складывает только корректные строки: `flatten` пропускает `Err`.
- Количество по умолчанию — `"1"`: необязательные значения вынесены в методы builder, обязательный `sku` — в аргумент `builder`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| параметр только читается | `&str`, `&[T]`, `impl AsRef<Path>` | `&String`, `&Vec<T>` |
| параметр сохраняется внутри | `impl Into<String>` или владеющий тип | заимствование, которое сразу клонируют |
| разбор из текста | `FromStr` (+ `parse`) | собственный метод с произвольным именем |
| много необязательных параметров | builder | конструктор с десятью аргументами |
| простые данные без инвариантов | `#[derive(Default)]` и `..Default::default()` | builder |
| значение с ограничением (процент, количество) | приватное поле + конструктор | публичное поле и проверки по всему коду |

Сравнение с аналогами: Те же задачи решают [идиомы Go](../../../golang/modules/19-design-and-idioms/overview.ru.md) (функциональные опции, конструкторы `New…`) и [архитектура C#](../../../csharp/modules/21-architecture/overview.ru.md). Общие принципы — в [внедрении зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md) и [проектировании для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md). Особенность Rust: инвариант защищает система видимости ([модуль 06](../06-modules-and-crates/basics.ru.md)), а типы заменяют проверки во время выполнения. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему сигнатура `fn initials(name: &str)` лучше, чем `fn initials(name: &String)`?
2. Что произойдёт в сценарии, если сделать поле `Quantity` публичным (`pub u32`)?
3. Как добавить в builder необязательное поле `note`, не меняя существующие вызовы?

<details>
<summary>Ответы</summary>

1. `&str` принимает и `&String`, и литерал, и срез; `&String` годится только для `String` и ничего не даёт взамен.
2. Любой код сможет создать `Quantity(500)` в обход проверки; инвариант 1–100 перестанет гарантироваться, и проверки придётся повторять.
3. Добавить поле со значением по умолчанию в `LineBuilder` и метод `note(...)`: существующие вызовы `builder(..).build()` продолжат работать, потому что обязательные значения остались в `builder`.

</details>

## Итоги

- Параметр для чтения — самая общая заимствованная форма (`&str`, `&[T]`); для сохранения — `impl Into<…>`.
- Стандартные трейты `FromStr`, `From`/`Into`, `Display`, `Default` дают знакомые имена и бесплатные методы (`parse`, `into`, `to_string`).
- Builder собирает объект с необязательными параметрами и проверяет итог в `build`.
- Инвариант защищают приватным полем и проверяющим конструктором: проверка один раз на границе.
- Один тип ошибки с `Display` и `Error` работает с `?` и `Box<dyn Error>`.

**Дальше:** что остаётся за пределами основ: продвинутые приёмы и тонкости каждой темы — в [продвинутой теории](advanced.ru.md) и в материалах [модуля 05](../05-error-handling/basics.ru.md), где ошибки разобраны подробнее.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [16 · Продвинутая система типов](../../modules/16-advanced-types/overview.ru.md)
- [Проектирование и идиомы в Go](../../../golang/modules/19-design-and-idioms/overview.ru.md)
- [Архитектура в C#](../../../csharp/modules/21-architecture/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [Rust API Guidelines](https://rust-lang.github.io/api-guidelines/checklist.html)
- [Cargo: SemVer compatibility](https://doc.rust-lang.org/cargo/reference/semver.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [std::convert](https://doc.rust-lang.org/std/convert/)
- [Clippy lints](https://rust-lang.github.io/rust-clippy/stable/index.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html)
