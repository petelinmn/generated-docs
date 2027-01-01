---
title: "08 · Тестирование утилит"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 08-testing
part: 2
levels: [1, 2, 3, 4]
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование утилит

🌐 **Русский** · [English](overview.en.md)

> Утилиту проверяют как пользователь: запускают и смотрят на вывод и код. А логику — без запуска, обычными тестами.

## Коротко

Модуль о двух слоях проверок: быстрые тесты функций и тесты, которые запускают собранный бинарный файл.

## Ключевые идеи

- Логику выносят в `lib.rs`; функции принимают `BufRead` и `Write`, а не файлы.
- `assert_cmd` запускает утилиту и проверяет код, stdout и stderr.
- Каждый тест работает в своей временной папке.
- Большой вывод сверяют со снимком (`insta`).
- Время, номера и пути в снимках заменяют заглушками.

## Минимальный пример

```rust
use std::fs;

use assert_cmd::cargo::cargo_bin_cmd;
use predicates::prelude::*;

#[test]
fn reads_a_file() {
    let folder = tempfile::tempdir().unwrap();
    fs::write(folder.path().join("orders.csv"), "tea,2\ncup,3\n").unwrap();

    cargo_bin_cmd!("shop")
        .current_dir(&folder)
        .arg("orders.csv")
        .assert()
        .success()
        .stdout("total 5\n")
        .stderr("");
}

#[test]
fn reads_stdin() {
    cargo_bin_cmd!("shop").write_stdin("tea,2\n").assert().success().stdout("total 2\n");
}

#[test]
fn reports_a_missing_file() {
    cargo_bin_cmd!("shop")
        .arg("none.csv")
        .assert()
        .code(1)
        .stdout("")
        .stderr(predicate::str::starts_with("shop: cannot open none.csv: "));
}
```

## Когда использовать и когда нет

| Что проверяется | Вид теста |
|---|---|
| разбор, расчёты | тест функции |
| флаги, коды возврата, потоки | запуск бинарного файла |
| большой текст, справка | снимок |
| вид на экране, клавиши | псевдотерминал; экран ratatui — в памяти |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | библиотека и бинарный файл, запуск утилиты из теста |
| [2. Продвинутая теория](advanced.ru.md) | снимки вывода, временные папки, окружение, нестабильные значения |
| [3. Экспертная теория](expert.ru.md) | терминал в тестах, свойства, подмена программ, CI, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 08-testing level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 08-testing level 6` |

## Связанные материалы

- [06 · Вывод](../06-output/overview.ru.md)
- [Rust: тестирование](../../../rust/modules/07-testing/overview.ru.md)
