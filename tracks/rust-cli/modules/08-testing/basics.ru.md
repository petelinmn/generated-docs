---
title: "08 · Тестирование утилит: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование утилит: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [тесты в Rust](../../../rust/modules/07-testing/overview.ru.md), [файлы и потоки](../03-files-and-streams/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Утилита выросла: флаги, настройки, коды возврата. Проверять руками долго, а сломать чужой скрипт легко: достаточно строки «Done!» в stdout. После модуля читатель умеет:

- разделять логику и запуск;
- проверять функцию чтения без файлов;
- запускать настоящую утилиту из теста.

## Модель: двигатель на стенде и машина на дороге

Двигатель проверяют на стенде: подают топливо из канистры и меряют обороты — быстро и точно. Но машина — это ещё и педали, приборы и руль, поэтому её выводят на трек. Тесты функций — стенд, запуск бинарного файла — трек. Стендовых проверок много, заездов — несколько.

```mermaid
flowchart TD
  T1["тесты функций: много, миллисекунды"] --> L["src/lib.rs: логика"]
  T2["tests/cli.rs: несколько, запуск процесса"] --> M["src/main.rs: аргументы, коды"]
  M --> L
```

## Двигатель: lib.rs

```toml
[package]
name = "shop"
version = "0.1.0"
edition = "2024"

[dependencies]
anyhow = "1"

[dev-dependencies]
assert_cmd = "2"
predicates = "3"
tempfile = "3"
insta = "1"
```

```rust
use std::io::{BufRead, Write};

use anyhow::{Context, Result};

/// Reads `name,count` lines and writes the total.
pub fn total(input: impl BufRead, mut output: impl Write) -> Result<()> {
    let mut total = 0u64;
    for (index, line) in input.lines().enumerate() {
        let line = line?;
        let (_, count) = line.split_once(',').with_context(|| format!("line {}: no comma", index + 1))?;
        total += count.trim().parse::<u64>().with_context(|| format!("line {}: {count:?}", index + 1))?;
    }
    writeln!(output, "total {total}")?;
    Ok(())
}

#[cfg(test)]
mod tests {
    use super::*;

    fn run(text: &str) -> Result<String> {
        let mut output = Vec::new();
        total(text.as_bytes(), &mut output)?;
        Ok(String::from_utf8(output)?)
    }

    #[test]
    fn adds_counts() {
        assert_eq!(run("tea,2\ncup,3\n").unwrap(), "total 5\n");
    }

    #[test]
    fn names_the_wrong_line() {
        let error = run("tea,2\ncup;3\n").unwrap_err();
        assert_eq!(error.to_string(), "line 2: no comma");
    }
}
```

Функция не знает о файлах: принимает всё, что читается строками, и пишет во всё, куда можно писать. В тесте вход — срез байтов, выход — `Vec<u8>`. `main.rs` остаётся тонким:

```rust
use std::{
    fs::File,
    io::{self, BufReader},
    process::ExitCode,
};

use anyhow::{Context, Result};

fn run() -> Result<()> {
    match std::env::args().nth(1).as_deref() {
        None | Some("-") => shop::total(io::stdin().lock(), io::stdout()),
        Some(path) => {
            let file = File::open(path).with_context(|| format!("cannot open {path}"))?;
            shop::total(BufReader::new(file), io::stdout()).with_context(|| path.to_string())
        }
    }
}

fn main() -> ExitCode {
    match run() {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("shop: {error:#}");
            ExitCode::FAILURE
        }
    }
}
```

## Машина: tests/cli.rs

Файл в папке `tests/` — отдельная программа, которой доступен собранный бинарный файл. Тесты показаны в обзоре:

- `cargo_bin_cmd!("shop")` находит свежую сборку утилиты;
- `current_dir` — временная папка: тесты не мешают друг другу и репозиторию;
- проверяются все три выхода: код, stdout и stderr. Пустой stderr — тоже требование;
- у ошибки проверено начало: остаток зависит от ОС.

```bash
cargo test --lib --test cli
```

```text
running 2 tests
test tests::adds_counts ... ok
test tests::names_the_wrong_line ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

running 3 tests
test reads_stdin ... ok
test reports_a_missing_file ... ok
test reads_a_file ... ok

test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

```text
running 2 tests
test tests::adds_counts ... ok
test tests::names_the_wrong_line ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

running 3 tests
test reads_stdin ... ok
test reports_a_missing_file ... ok
test reads_a_file ... ok

test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Когда ожидание не совпало, видно всё, что нужно для разбора:

```text
---- wrong_expectation stdout ----

thread 'wrong_expectation' (3836) panicked at tests\wrong.rs:5:70:
Unexpected stdout, failed diff original var
├── original: total 3
├── diff: 
│   --- 	orig
│   +++ 	var
│   @@ -1 +1 @@
│   -total 3
│   +total 2
└── var as str: total 2

command=`"target/debug/shop.exe"`
stdin=`"tea,2\n"`
code=0
stdout="total 2\n"
stderr=""

note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

## Когда использовать

**Запуск бинарного файла подходит** для того, что видит пользователь: флаги, коды, потоки, порядок настроек.

**Не подходит, лучше взять другое:**

- двадцать вариантов разбора строки → таблица в тесте функции: в сотни раз быстрее;
- точный вид таблицы на 50 строк → снимок ([продвинутая теория](advanced.ru.md));
- экран с клавишами → [модуль 09](../09-tui/overview.ru.md).

| | Тест функции | Запуск утилиты | Ручная проверка |
|---|---|---|---|
| Время | микросекунды | миллисекунды | минуты |
| Видит разбор аргументов | нет | да | да |
| Точность места ошибки | высокая | низкая | низкая |
| Повторяемость | да | да, если окружение своё | нет |

## Попробуйте сами

<details>
<summary>Добавьте `println!("Done!")` в конец `main`. Какие тесты это заметят?</summary>


Тесты из `cli.rs` со сравнением stdout; тесты функции останутся зелёными.


</details>

<details>
<summary>Уберите `.stderr("")` и добавьте предупреждение `eprintln!`. Что изменится?</summary>


Тест пройдёт: лишнее сообщение никто не заметит. Поэтому пустоту проверяют явно.


</details>

<details>
<summary>Что будет, если `total` станет принимать `&Path`?</summary>


Каждому тесту понадобится файл на диске: медленнее, больше кода, и чтение stdin нечем проверить.


</details>

## Ошибки новичка

- ❌ Вся логика в `main.rs` → ✅ `lib.rs`: `main` из тестов не вызвать.
- ❌ Тесты пишут в папку проекта → ✅ `tempfile::tempdir()`.
- ❌ Проверяется только успех → ✅ и код ошибки, и текст в stderr.
- ❌ `target/debug/shop` в тесте → ✅ `cargo_bin_cmd!`: путь зависит от настроек сборки.

## Итоги

- Логика — в библиотеке, через `BufRead` и `Write`.
- Несколько запусков утилиты закрепляют обещания пользователю.
- У каждого теста своя папка.

**Дальше:** экран, который живёт и отвечает на клавиши, — [модуль 09](../09-tui/overview.ru.md).

## Связанные материалы

- [06 · Вывод](../06-output/overview.ru.md)
- [Rust: тестирование](../../../rust/modules/07-testing/overview.ru.md)

## Источники

- [assert_cmd](https://docs.rs/assert_cmd/latest/assert_cmd/)
- [Command Line Applications in Rust: Testing](https://rust-cli.github.io/book/tutorial/testing.html)
- [predicates](https://docs.rs/predicates/latest/predicates/)
