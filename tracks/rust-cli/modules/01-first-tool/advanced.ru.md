---
title: "01 · Первая утилита: продвинутая теория"
lang: ru
track: rust-cli
kind: module
doc: advanced
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Первая утилита: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Что может вернуть `main`

```rust
use std::num::ParseIntError;

fn main() -> Result<(), ParseIntError> {
    let count: u32 = std::env::args().nth(1).unwrap_or_default().parse()?;
    println!("{}", count * 250);
    Ok(())
}
```

```text
$ shop 2
500
$ shop two
Error: ParseIntError { kind: InvalidDigit }
$ echo "code: $?"
code: 1
```

При `Err` печатается отладочный вид ошибки (`{:?}`), код всегда 1. Это удобно для черновика, но `ParseIntError { kind: InvalidDigit }` пользователю ничего не скажет: нет ни имени аргумента, ни его значения. Понятные сообщения — тема [модуля 04](../04-errors/overview.ru.md).

```rust
fn main() {
    let count: u32 = std::env::args().nth(1).unwrap().parse().unwrap();
    println!("{}", count * 250);
}
```

```text
$ shop two

thread 'main' (507) panicked at src/main.rs:2:63:
called `Result::unwrap()` on an `Err` value: ParseIntError { kind: InvalidDigit }
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
$ echo "code: $?"
code: 101
```

Паника — ещё хуже: пользователь видит номер строки исходника и код 101. Для ожидаемых ошибок ввода она не годится.

| Завершение | Код |
|---|---|
| `main` закончился, `ExitCode::SUCCESS`, `Ok(())` | 0 |
| `ExitCode::FAILURE`, `Err(…)` | 1 |
| `ExitCode::from(n)` | n, от 0 до 255 |
| паника | 101 |
| `std::process::exit(n)` | n, деструкторы не выполняются |
| завершён сигналом N (Linux) | оболочка показывает 128 + N |

## Имена файлов — не всегда текст

В Linux имя файла — любые байты. `args()` паникует, если аргумент не UTF-8; `args_os()` отдаёт `OsString` без потерь.

```rust
use std::ffi::OsString;
use std::path::PathBuf;

fn main() {
    let args: Vec<OsString> = std::env::args_os().skip(1).collect();
    for path in args.iter().map(PathBuf::from) {
        println!("{} exists: {}", path.display(), path.exists());
    }
}
```

```text
$ touch $'caf\xe9.csv'
$ shop caf*
caf�.csv exists: true
```

Та же команда с программой, которая вызывает `std::env::args()`:

```text
$ touch $'caf\xe9.csv'
$ shop caf* 2>&1 | tail -n 2
called `Result::unwrap()` on an `Err` value: "caf\xE9.csv"
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

Для путей берите `args_os` и `PathBuf`; метод `display()` заменит неверные байты только при печати.

## Человек или конвейер

```rust
use std::io::{IsTerminal, stdout};

fn main() {
    if stdout().is_terminal() {
        println!("\x1b[32mtea\x1b[0m   250");
    } else {
        println!("tea\t250");
    }
}
```

```text
$ shop | cat -A
tea^I250$
$ script -qc shop /dev/null | cat -A
^[[32mtea^[[0m   250^M$
```

`cat -A` показал невидимое: в первом случае вывод шёл в конвейер и цвета нет, во втором программа работала в настоящем терминале (его создаёт `script`). Так же поступают `ls` и `grep`. Менять по этому признаку можно оформление, но не смысл данных.

## Закрытый конвейер

```rust
fn main() {
    for number in 0..100_000 {
        println!("order {number}");
    }
}
```

```text
$ shop | head -n 2
order 0
order 1

thread 'main' (550) panicked at /rustc/…/library/std/src/io/stdio.rs:1162:9:
failed printing to stdout: Broken pipe (os error 32)
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

`head` взял две строки и закрыл трубу. Следующая запись вернула ошибку `BrokenPipe`, а `println!` в ответ паникует. Правильно — писать через `writeln!` и обработать ошибку:

```rust
use std::io::{self, ErrorKind, Write};
use std::process::ExitCode;

fn print_orders() -> io::Result<()> {
    let mut out = io::BufWriter::new(io::stdout().lock());
    for number in 0..100_000 {
        writeln!(out, "order {number}")?;
    }
    out.flush()
}

fn main() -> ExitCode {
    match print_orders() {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) if error.kind() == ErrorKind::BrokenPipe => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("shop: {error}");
            ExitCode::FAILURE
        }
    }
}
```

```text
$ shop | head -n 2
order 0
order 1
$ shop > /dev/full
shop: No space left on device (os error 28)
$ echo "code: $?"
code: 1
```

Закрытая труба — не неудача. Зато переполненный диск (`/dev/full` его изображает) теперь замечен, и код равен 1.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `println!` в большом цикле | медленно и паника при `head` | `BufWriter` с блокировкой stdout |
| `process::exit` в глубине кода | не записан буфер, не удалён временный файл | вернуть ошибку до `main` |
| код больше 255 | старшие биты потеряются | свои коды от 1 до 125 |
| цвет в файле | мусор `\x1b[32m` | проверять `is_terminal` |

## Связанные материалы

- [Rust: основы и Cargo](../../../rust/modules/01-basics-and-cargo/overview.ru.md)
- [Rust: обработка ошибок](../../../rust/modules/05-error-handling/overview.ru.md)
- [Linux](../../../linux/overview.ru.md)

## Источники

- [std::process::Termination](https://doc.rust-lang.org/std/process/trait.Termination.html)
- [std::env::args_os](https://doc.rust-lang.org/std/env/fn.args_os.html)
- [std::io::IsTerminal](https://doc.rust-lang.org/std/io/trait.IsTerminal.html)
