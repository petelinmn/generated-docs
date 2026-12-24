---
title: "05 · Обработка ошибок: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-24
---

# 05 · Обработка ошибок: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Любая реальная программа сталкивается со сбоями: файла нет, число неверное, сеть недоступна. В [модуле 03](../03-structs-enums-and-patterns/basics.ru.md) отсутствие значения выражалось `Option`, а теперь нужен способ сообщить, почему операция не удалась. В Rust нет исключений: ошибка — обычное значение типа `Result`. К концу модуля читатель умеет:

- возвращать и разбирать `Result<T, E>`;
- пробрасывать ошибки оператором `?`;
- отличать ошибку, которую обрабатывают, от паники, которая сообщает о баге;
- описывать собственный тип ошибки и использовать `Box<dyn Error>`.

## Модель: два конверта

**`Result<T, E>`** — перечисление из двух вариантов: `Ok(значение)` и `Err(ошибка)`. Аналогия: ответ приходит в одном из двух конвертов — «готово» или «не вышло, потому что…», и пока конверт не вскрыт, к содержимому не добраться. Компилятор предупреждает, если результат проигнорирован. **Оператор `?`** — сокращение: если внутри `Err`, функция сразу возвращает его вызывающему, иначе даёт значение. **Паника (`panic!`)** — аварийная остановка потока для нарушенных предположений (баг в коде): `unwrap` на `None`, индекс за пределами, `assert!`. Ожидаемый сбой (нет файла, плохой ввод) — это `Result`, а не паника.

```mermaid
flowchart LR
  F["fn parse() -> Result&lt;u16, Error&gt;"] -->|"Ok(8080)"| OK["continue"]
  F -->|"Err(e)"| Q{"? operator"}
  Q -->|"return Err(e)"| CALLER["caller decides"]
  P["panic!"] -.->|"bug: unwinds the thread"| X["exit with non-zero"]
```

## Result

```rust
fn parse_age(text: &str) -> Result<u32, String> {
    match text.trim().parse::<u32>() {
        Ok(n) if n <= 150 => Ok(n),
        Ok(n) => Err(format!("{n} is too old")),
        Err(e) => Err(format!("{text:?}: {e}")),
    }
}

fn main() {
    for input in ["30", "200", "abc", ""] {
        match parse_age(input) {
            Ok(age) => println!("age {age}"),
            Err(msg) => println!("error: {msg}"),
        }
    }
}
```

```text
age 30
error: 200 is too old
error: "abc": invalid digit found in string
error: "": cannot parse integer from empty string
```

Если результат проигнорировать, компилятор предупредит:

```rust
use std::fs;

fn main() {
    fs::remove_file("no-such-file"); // the Result is silently lost
    println!("done");
}
```

```text
warning: unused `Result` that must be used
 --> main.rs:4:5
  |
4 |     fs::remove_file("no-such-file"); // the Result is silently lost
  |     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  |
  = note: this `Result` may be an `Err` variant, which should be handled
  = note: `#[warn(unused_must_use)]` (part of `#[warn(unused)]`) on by default
help: use `let _ = ...` to ignore the resulting value
  |
4 |     let _ = fs::remove_file("no-such-file"); // the Result is silently lost
  |     +++++++

warning: 1 warning emitted
done
```

## Оператор ?

```rust
use std::num::ParseIntError;

fn sum(a: &str, b: &str) -> Result<i64, ParseIntError> {
    let x: i64 = a.parse()?; // on Err: return it right away
    let y: i64 = b.parse()?;
    Ok(x + y)
}

fn main() {
    println!("{:?}", sum("2", "3"));
    println!("{:?}", sum("2", "x"));
}
```

```text
Ok(5)
Err(ParseIntError { kind: InvalidDigit })
```

## panic

```rust
fn average(values: &[u32]) -> u32 {
    assert!(!values.is_empty(), "average of an empty slice");
    values.iter().sum::<u32>() / values.len() as u32
}

fn main() {
    println!("{}", average(&[2, 4]));
    println!("{}", average(&[]));
}
```

```text
3

thread 'main' panicked at main.rs:2:5:
average of an empty slice
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

Паника раскручивает стек и завершает поток; в главном потоке — всю программу. Это не способ сообщить об ожидаемой ошибке.

## Result из main

```rust
use std::num::ParseIntError;

fn main() -> Result<(), ParseIntError> {
    let port: u16 = "http".parse()?;
    println!("{port}");
    Ok(())
}
```

```text
Error: ParseIntError { kind: InvalidDigit }
```

Ошибка печатается в формате `Debug`, а программа завершается с ненулевым кодом. Для пользователя лучше обработать ошибку и вывести понятный текст.

## Сценарий: собственный тип ошибки

`Result<T, String>` годится для примера, но вызывающий не может отличить виды ошибок. Настоящий код вводит перечисление ошибок, реализует для него `Display` и `Error`, а оператор `?` объединяет ошибки разных видов.

```rust
use std::fmt;
use std::num::ParseIntError;

#[derive(Debug)]
enum ConfigError {
    Missing(&'static str),
    BadNumber { key: &'static str, source: ParseIntError },
    OutOfRange(u32),
}

impl fmt::Display for ConfigError {
    fn fmt(&self, f: &mut fmt::Formatter) -> fmt::Result {
        match self {
            ConfigError::Missing(key) => write!(f, "missing key `{key}`"),
            ConfigError::BadNumber { key, source } => write!(f, "`{key}` is not a number: {source}"),
            ConfigError::OutOfRange(n) => write!(f, "{n} is outside 1..=65535"),
        }
    }
}

impl std::error::Error for ConfigError {
    fn source(&self) -> Option<&(dyn std::error::Error + 'static)> {
        match self {
            ConfigError::BadNumber { source, .. } => Some(source),
            _ => None,
        }
    }
}

fn parse_port(raw: Option<&str>) -> Result<u16, ConfigError> {
    let text = raw.ok_or(ConfigError::Missing("port"))?;
    let n: u32 = text
        .parse()
        .map_err(|source| ConfigError::BadNumber { key: "port", source })?;
    u16::try_from(n).ok().filter(|p| *p > 0).ok_or(ConfigError::OutOfRange(n))
}

// Box<dyn Error> accepts any error type through `?`.
fn run(raw: Option<&str>) -> Result<String, Box<dyn std::error::Error>> {
    let port = parse_port(raw)?;
    Ok(format!("listening on :{port}"))
}

fn main() {
    for raw in [Some("8080"), None, Some("http"), Some("70000")] {
        match run(raw) {
            Ok(msg) => println!("{msg}"),
            Err(e) => println!("error: {e} (cause: {:?})", e.source().map(|s| s.to_string())),
        }
    }
}
```

```text
listening on :8080
error: missing key `port` (cause: None)
error: `port` is not a number: invalid digit found in string (cause: Some("invalid digit found in string"))
error: 70000 is outside 1..=65535 (cause: None)
```

### Разбор

- `ConfigError` — перечисление: вызывающий разбирает его через `match`, а компилятор следит за полнотой. Вариант `BadNumber` хранит исходную `ParseIntError` в поле `source`.
- `Display` задаёт сообщение для человека, `Error::source` — ссылку на причину: последняя строка вывода печатает `cause: Some("invalid digit found in string")` только для `BadNumber`.
- `ok_or` превращает `Option` в `Result`, `map_err` оборачивает чужую ошибку в свою; оператор `?` возвращает `Err` из функции.
- `Box<dyn Error>` в `run` принимает через `?` любую ошибку, реализующую `Error`, и удобен в приложениях; в библиотеках предпочитают собственное перечисление, чтобы вызывающий мог его разобрать. Реализацию `Display` и `Error` обычно выводят крейтом `thiserror`, а контекст в приложениях добавляет `anyhow` (в среде проверки они не запускались: ⚠️ см. «Источники»).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| ожидаемый сбой (ввод, файл, сеть) | `Result<T, E>` | `panic!` |
| значение может отсутствовать без причины | `Option<T>` | `Result` |
| пробросить ошибку вызывающему | оператор `?` | вложенные `match` |
| библиотека с разбираемыми ошибками | собственное `enum` ошибок (`thiserror`) | `Box<dyn Error>` |
| приложение, где важен контекст | `anyhow::Result` или `Box<dyn Error>` | `String` в качестве ошибки |
| нарушен инвариант (баг) | `assert!`, `panic!` | `Result` |

Сравнение с аналогами: `Result` с `?` заменяет исключения [C#](../../../csharp/modules/08-exceptions/overview.ru.md): путь ошибки виден в сигнатуре, и пропустить обработку труднее. По сравнению с [Go](../../../golang/modules/05-errors/basics.ru.md) нет повторяющегося `if err != nil`: это делает `?`, а тип ошибки — перечисление, которое компилятор проверяет на полноту. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что вернёт `"x".parse::<i64>()` и как её результат использовать с `?`?
2. Что произойдёт при `fn main() -> Result<(), ParseIntError>`, если внутри `?` получил `Err`?
3. В чём разница между `unwrap()` на `None` и возвратом `Err`?

<details>
<summary>Ответы</summary>

1. `Err(ParseIntError { kind: InvalidDigit })`; `?` вернёт её из функции, если сигнатура позволяет (`Result<_, ParseIntError>` или тип, в который ошибка преобразуется через `From`).
2. Программа напечатает `Error: ParseIntError { kind: InvalidDigit }` в форме `Debug` и завершится с ненулевым кодом; для пользователей ошибку лучше обработать и вывести читаемое сообщение.
3. `unwrap()` на `None` вызывает панику — аварийное завершение потока, это уместно для багов; `Err` возвращается вызывающему, который решает, что делать: повторить, исправить или сообщить.

</details>

## Итоги

- `Result<T, E>` — `Ok` или `Err`; игнорировать результат компилятор не позволяет без предупреждения.
- `?` возвращает `Err` из функции и преобразует его через `From`; работает и для `Option`.
- Паника — для багов и нарушенных предположений, ожидаемые сбои — `Result`.
- `main` может возвращать `Result`: ошибка печатается в форме `Debug`, код выхода ненулевой.
- Собственная ошибка — перечисление с `Display` и `Error`; в приложениях удобен `Box<dyn Error>`.

**Дальше:** как разложить код по модулям и крейтам — видимость, `use`, зависимости — в [модуле 06](../06-modules-and-crates/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Структуры, перечисления, шаблоны](../../modules/03-structs-enums-and-patterns/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)

## Источники

- [The Book: error handling](https://doc.rust-lang.org/book/ch09-00-error-handling.html)
- [std::result](https://doc.rust-lang.org/std/result/)
- [std::error::Error](https://doc.rust-lang.org/std/error/trait.Error.html)
- [std::panic](https://doc.rust-lang.org/std/panic/)
- [thiserror](https://docs.rs/thiserror/2.0.21/thiserror/)
- [anyhow](https://docs.rs/anyhow/1.0.105/anyhow/)
