---
title: "01 · Первая утилита"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 01-first-tool
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Первая утилита

🌐 **Русский** · [English](overview.en.md)

> Консольная утилита получает аргументы, пишет результат в stdout, сообщения — в stderr и заканчивается кодом возврата. Этого хватает, чтобы встроиться в любой скрипт.

## Коротко

Модуль о договоре между программой и оболочкой: как прочитать аргументы, куда писать и как сообщить об успехе или неудаче.

## Ключевые идеи

- `std::env::args()` даёт строки; первая — имя самой программы.
- Результат — в stdout (`println!`), всё остальное — в stderr (`eprintln!`).
- Код 0 — успех, 1 — неудача, 2 — неправильный вызов.
- `main` может вернуть `ExitCode` или `Result`.
- Паника — признак ошибки в программе, а не способ общаться с пользователем.

## Минимальный пример

```rust
use std::process::ExitCode;

fn main() -> ExitCode {
    let Some(name) = std::env::args().nth(1) else {
        eprintln!("usage: shop <product>");
        return ExitCode::from(2);
    };
    println!("looking for {name}");
    ExitCode::SUCCESS
}
```

```text
$ shop tea
looking for tea
$ shop
usage: shop <product>
$ echo "exit code: $?"
exit code: 2
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| утилита для других людей, скорость, один файл без зависимостей | Rust |
| пять команд подряд | скрипт оболочки |
| разовая обработка данных | Python |
| больше двух-трёх аргументов | Rust с [clap](../02-clap/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | аргументы, stdout и stderr, код возврата |
| [2. Продвинутая теория](advanced.ru.md) | `ExitCode`, нетекстовые аргументы, терминал или конвейер |
| [3. Экспертная теория](expert.ru.md) | соглашения командной строки, свой разбор, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 01-first-tool level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 01-first-tool level 6` |

## Связанные материалы

- [Rust: основы и Cargo](../../../rust/modules/01-basics-and-cargo/overview.ru.md)
- [Rust: обработка ошибок](../../../rust/modules/05-error-handling/overview.ru.md)
- [Linux](../../../linux/overview.ru.md)
