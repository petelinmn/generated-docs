---
title: "08 · Тестирование утилит: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование утилит: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Свойства вместо примеров

Примеры проверяют то, о чём автор подумал. **Тест свойства** (property-based test) придумывает входы сам:

```rust
use proptest::prelude::*;

fn quote(text: &str) -> String {
    format!("\"{}\"", text.replace('"', "\"\""))
}

fn unquote(text: &str) -> Option<String> {
    let inner = text.strip_prefix('"')?.strip_suffix('"')?;
    Some(inner.replace("\"\"", "\""))
}

proptest! {
    #[test]
    fn quoting_is_reversible(text in ".*") {
        prop_assert_eq!(unquote(&quote(&text)), Some(text));
    }

    #[test]
    fn never_panics(text in any::<String>()) {
        let _ = unquote(&text);
    }
}

fn main() {
    println!("{}", quote("a \"b\""));
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Крейт `proptest` по умолчанию пробует 256 случаев, а найдя ошибку, уменьшает пример до простейшего. Вот как он находит классическую ошибку с копейками: «1.5» — это 1.50, а не 1.05.

```rust
use proptest::prelude::*;

fn price(text: &str) -> u32 {
    let (whole, cents) = text.split_once('.').unwrap_or((text, "0"));
    whole.parse::<u32>().unwrap() * 100 + cents.parse::<u32>().unwrap()
}

proptest! {
    #![proptest_config(ProptestConfig { failure_persistence: None, ..ProptestConfig::default() })]
    #[test]
    fn prints_and_reads_back(cents in 0u32..1_000_000) {
        let text = format!("{}.{}", cents / 100, cents % 100);
        prop_assert_eq!(price(&text), cents);
    }

    #[test]
    fn one_digit_means_tens(tens in 0u32..10) {
        prop_assert_eq!(price(&format!("1.{tens}")), 100 + tens * 10);
    }
}

fn main() {
    println!("{}", price("1.5"));
}
```

```text
running 2 tests
one_digit_means_tens --- FAILED
.
failures:

---- one_digit_means_tens stdout ----

thread 'one_digit_means_tens' (10636) panicked at src/main.rs:8:1:
Test failed: assertion failed: `(left == right)` 
  left: `101`,
 right: `110` at src/main.rs:18.
minimal failing input: tens = 1
	successes: 0
	local rejects: 0
	global rejects: 0

note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace


failures:
    one_digit_means_tens

test result: FAILED. 1 passed; 1 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Первый тест при этом прошёл: печать и чтение ошибаются одинаково. Свойство «туда и обратно» не заменяет проверки конкретного значения.

Для разборщиков чужих данных следующий шаг — фаззинг (`cargo fuzz`): входы выбираются по покрытию кода, работает часами.

## Подмена внешней программы

Утилита вызывает `git`. Тест кладёт в начало `PATH` свою «программу», которая записывает аргументы:

```rust
#![cfg(unix)]
use std::{env, fs, os::unix::fs::PermissionsExt};

use assert_cmd::cargo::cargo_bin_cmd;

#[test]
fn calls_git_with_a_message() {
    let folder = tempfile::tempdir().unwrap();
    let git = folder.path().join("git");
    fs::write(&git, "#!/bin/sh\necho \"$@\" > \"$0.log\"\n").unwrap();
    fs::set_permissions(&git, fs::Permissions::from_mode(0o755)).unwrap();

    let path = format!("{}:{}", folder.path().display(), env::var("PATH").unwrap());
    cargo_bin_cmd!("fake").env("PATH", path).arg("save").assert().success();
    assert_eq!(fs::read_to_string(folder.path().join("git.log")).unwrap(), "commit -m catalog\n");
}
```

> ⚠️ Проверить: этот тест предназначен для Unix и здесь только показан: на машине, где проверялись примеры, тесты запускались в Windows.

Другой путь — переменная вроде `SHOP_GIT` или трейт вместо прямого вызова.

## Терминал в тестах

При запуске из теста stdout — труба, и `is_terminal()` ложно: цветной и интерактивный режим так не проверить.

| Что проверить | Чем |
|---|---|
| решение «нужен ли цвет» | чистая функция ([упражнение 2 модуля 06](../06-output/exercises.ru.md)) |
| сам цвет | `CLICOLOR_FORCE=1` или `--color=always` |
| вопрос «y/n», пароль | псевдотерминал: крейты `expectrl`, `portable-pty` |
| экран ratatui | `TestBackend` ([модуль 09](../09-tui/overview.ru.md)) |

## Справочник инструментов

| Инструмент | Для чего |
|---|---|
| `assert_cmd`, `predicates` | запуск и проверки |
| `assert_fs`, `tempfile` | файлы теста |
| `insta` | снимки |
| `trycmd`, `snapbox` | десятки примеров команд в `.toml` и `.md`, в том числе в README |
| `proptest`, `cargo fuzz` | случайные входы |
| `cargo nextest` | каждый тест — отдельный процесс, параллельно |
| `cargo llvm-cov` | покрытие, в том числе дочерних процессов |

## CI

Запускайте тесты в Linux, macOS и Windows: различаются пути, коды сигналов, разделители и блокировка открытых файлов. Минимальную версию Rust (`rust-version`) проверяйте отдельной задачей. Для `insta` переменная `CI` запрещает записывать новые снимки.

## Вопросы с собеседований

<details>
<summary>Как сделать утилиту проверяемой?</summary>


Логика в библиотеке, ввод и вывод — через трейты, время и окружение — параметрами.


</details>

<details>
<summary>Зачем запускать бинарный файл, если функции покрыты?</summary>


Разбор аргументов, коды возврата и разделение потоков живут в `main`.


</details>

<details>
<summary>Почему тесты мешают друг другу?</summary>


Общая папка, переменные окружения, порт: тесты одного файла идут в потоках одного процесса.


</details>

<details>
<summary>В чём риск снимков?</summary>


Их принимают не глядя; при каждом изменении вида ломаются десятки тестов.


</details>

<details>
<summary>Как проверить вывод с датой?</summary>


Подставить часы или заменить дату фильтром.


</details>

<details>
<summary>Что такое уменьшение примера (shrinking)?</summary>


Поиск простейшего входа, на котором тест всё ещё падает.


</details>

<details>
<summary>Почему «печать и чтение обратно» могло пропустить ошибку?</summary>


Обе функции ошибаются согласованно. Нужен хотя бы один пример с известным ответом.


</details>

<details>
<summary>Как проверить вызов внешней программы?</summary>


Своя программа в `PATH`, путь из переменной или трейт.


</details>

<details>
<summary>Почему цвет не виден в тестах?</summary>


Выход — труба. Включите принудительно.


</details>

<details>
<summary>Чем `nextest` отличается от `cargo test`?</summary>


Каждый тест — в своём процессе: лучше изоляция и параллельность; doc-тесты не запускает.


</details>

## Чек-лист code review

- На новую опцию есть запуск утилиты, на логику — тест функции.
- Проверены код, stdout и stderr.
- Тест не зависит от домашней папки, времени, порядка и сети.
- Снимок небольшой, разница просмотрена.
- Ошибочный ввод проверен наравне с верным.
- У запусков есть тайм-аут.
- На исправленную ошибку написан тест.

## Связанные материалы

- [06 · Вывод](../06-output/overview.ru.md)
- [Rust: тестирование](../../../rust/modules/07-testing/overview.ru.md)

## Источники

- [proptest](https://proptest-rs.github.io/proptest/intro.html)
- [trycmd](https://docs.rs/trycmd/latest/trycmd/)
- [cargo-nextest](https://nexte.st/)
