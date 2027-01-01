---
title: "04 · Ошибки для пользователя"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 04-errors
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# 04 · Ошибки для пользователя

🌐 **Русский** · [English](overview.en.md)

> Хорошее сообщение отвечает на три вопроса: что не получилось, почему и что делать.

## Коротко

Модуль о последнем, что видит пользователь при неудаче: сообщение и код возврата. Инструменты — `anyhow` для программы и `thiserror` для видов ошибок.

## Ключевые идеи

- Ошибка без контекста («No such file») бесполезна: назовите файл и действие.
- `anyhow::Result` принимает любую ошибку, `.with_context(…)` добавляет слой объяснения.
- `{error:#}` печатает всю цепочку причин в одну строку.
- Свои виды ошибок (`thiserror`) нужны, когда код решает по ним, что делать.
- Паника — ошибка программиста, а не пользователя.

## Минимальный пример

```rust
use anyhow::{Context, Result};

fn load(path: &str) -> Result<Vec<String>> {
    let text = std::fs::read_to_string(path)
        .with_context(|| format!("cannot read the catalog {path}"))?;
    serde_json::from_str(&text).with_context(|| format!("the catalog {path} is damaged"))
}

fn main() -> Result<()> {
    println!("{}", load("catalog.json")?.len());
    Ok(())
}
```

```text
$ shop
Error: cannot read the catalog catalog.json

Caused by:
    No such file or directory (os error 2)
$ echo "code: $?"
code: 1
$ echo '["tea",' > catalog.json
$ shop
Error: the catalog catalog.json is damaged

Caused by:
    EOF while parsing a value at line 2 column 0
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| утилита целиком | `anyhow` |
| библиотека, разные коды возврата | `thiserror` |
| ошибка в тексте файла пользователя | `miette`, `ariadne` |
| невозможное состояние | `panic!`, `expect` с объяснением |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что нужно пользователю, anyhow, контекст, цепочка причин |
| [2. Продвинутая теория](advanced.ru.md) | thiserror, коды возврата по видам ошибок, несколько ошибок сразу |
| [3. Экспертная теория](expert.ru.md) | устройство anyhow, backtrace, паники, места в файле, ревью, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 04-errors level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 04-errors level 6` |

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Rust: обработка ошибок](../../../rust/modules/05-error-handling/overview.ru.md)
