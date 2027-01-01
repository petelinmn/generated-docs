---
title: "02 · Разбор аргументов с clap"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 02-clap
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# 02 · Разбор аргументов с clap

🌐 **Русский** · [English](overview.en.md)

> clap превращает структуру Rust в разбор командной строки: поля становятся аргументами, комментарии — справкой, типы — проверкой.

## Коротко

Модуль о крейте `clap`: как описать аргументы, флаги и подкоманды и получить готовые справку, версию и сообщения об ошибках.

## Ключевые идеи

- `#[derive(Parser)]` на структуре и вызов `Cli::parse()` — этого достаточно.
- Поле без атрибута — позиционный аргумент, с `#[arg(short, long)]` — опция.
- Тип поля решает: `bool` — флаг, `Option<T>` — необязательное, `Vec<T>` — несколько.
- Комментарий `///` попадает в справку.
- Подкоманды — перечисление с `#[derive(Subcommand)]`.

## Минимальный пример

```rust
use clap::Parser;

/// Show the price of a product
#[derive(Parser)]
struct Cli {
    /// Product name
    product: String,
    /// How many items to buy
    #[arg(short, long, default_value_t = 1)]
    count: u32,
}

fn main() {
    let cli = Cli::parse();
    println!("{} x {} = {}", cli.product, cli.count, cli.count * 250);
}
```

```text
$ shop tea --count 3
tea x 3 = 750
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| утилита с опциями и подкомандами | clap |
| один аргумент | `std::env::args` |
| важен размер файла и время сборки | `lexopt`, `pico-args` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | derive, флаги и значения, подкоманды, справка |
| [2. Продвинутая теория](advanced.ru.md) | проверка значений, перечисления, группы, общие опции, окружение |
| [3. Экспертная теория](expert.ru.md) | builder, разбор в тестах, справочник, совместимость, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 02-clap level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 02-clap level 6` |

## Связанные материалы

- [01 · Первая утилита](../01-first-tool/overview.ru.md)
- [Rust: макросы](../../../rust/modules/17-macros/overview.ru.md)
