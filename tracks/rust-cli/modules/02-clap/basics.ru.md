---
title: "02 · Разбор аргументов с clap: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 02-clap
part: 1
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# 02 · Разбор аргументов с clap: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [первая утилита](../01-first-tool/overview.ru.md), структуры и перечисления Rust · **Время:** ~1 ч

## О чём этот модуль

Ручной разбор из [прошлого модуля](../01-first-tool/overview.ru.md) разросся до сорока строк, а справки всё ещё нет. Каждая новая опция — это разбор, проверка, сообщение и строка документации, и однажды они разойдутся. После модуля читатель умеет:

- описывать аргументы структурой;
- делать флаги, значения по умолчанию и списки;
- разделять утилиту на подкоманды.

## Модель: анкета

Анкета с графами «имя», «возраст (число)», «согласен ☐» сама объясняет, что писать, и не даёт принять неверно заполненный лист. **clap** — такой же бланк: структура перечисляет графы, типы задают, что в них допустимо, комментарии — пояснения мелким шрифтом. Программа получает уже заполненную и проверенную структуру.

```mermaid
flowchart LR
  S["struct Cli"] --> C["clap"]
  A["аргументы"] --> C
  C -->|верно| V["значение Cli"]
  C -->|неверно| E["сообщение в stderr, код 2"]
  C -->|"--help"| H["справка в stdout, код 0"]
```

Библиотека подключается так: `cargo add clap --features derive`.

## Первая анкета

Программа из обзора: `product` — позиционный аргумент, `count` — опция с коротким и длинным именем.

```text
$ shop tea
tea x 1 = 250
$ shop tea -c 3
tea x 3 = 750
$ shop tea --count=3
tea x 3 = 750
$ shop --help
Show the price of a product

Usage: shop [OPTIONS] <PRODUCT>

Arguments:
  <PRODUCT>  Product name

Options:
  -c, --count <COUNT>  How many items to buy [default: 1]
  -h, --help           Print help
```

Справку никто не писал: она собрана из комментариев, имён и типов. Ошибки тоже готовы:

```text
$ shop
error: the following required arguments were not provided:
  <PRODUCT>

Usage: shop <PRODUCT>

For more information, try '--help'.
$ echo "code: $?"
code: 2
$ shop tea --count many
error: invalid value 'many' for '--count <COUNT>': invalid digit found in string

For more information, try '--help'.
$ shop tea --cuont 3
error: unexpected argument '--cuont' found

  tip: a similar argument exists: '--count'

Usage: shop --count <COUNT> <PRODUCT>

For more information, try '--help'.
```

- Обязательность следует из типа: `String` без значения по умолчанию нужен всегда.
- «many» не превратилось в `u32` — clap назвал и опцию, и причину.
- На опечатку есть подсказка.
- Код 2 и stderr — по соглашению.

## Тип решает

```rust
use std::path::PathBuf;

use clap::Parser;

/// Import products from CSV files
#[derive(Parser, Debug)]
#[command(version)]
struct Cli {
    /// Files to read
    #[arg(required = true)]
    files: Vec<PathBuf>,
    /// Where to write the report
    #[arg(short, long, value_name = "FILE")]
    output: Option<PathBuf>,
    /// Only show what would be done
    #[arg(short = 'n', long)]
    dry_run: bool,
    /// More details; repeat for even more
    #[arg(short, long, action = clap::ArgAction::Count)]
    verbose: u8,
}

fn main() {
    println!("{:#?}", Cli::parse());
}
```

```text
$ shop a.csv b.csv -vvn -o report.txt
Cli {
    files: [
        "a.csv",
        "b.csv",
    ],
    output: Some(
        "report.txt",
    ),
    dry_run: true,
    verbose: 2,
}
```

| Тип поля | Поведение |
|---|---|
| `String`, `u32`, `PathBuf` | обязательное значение |
| `Option<T>` | можно не указывать |
| `Vec<T>` | ноль или больше значений |
| `bool` | флаг без значения |
| `u8` с `ArgAction::Count` | сколько раз указан |

Подходит любой тип, который умеет разбираться из строки (`FromStr`). Имя `dry_run` превратилось в `--dry-run`. `-vvn` — склейка трёх флагов. `#[command(version)]` добавил `--version` с номером из `Cargo.toml`.

## Подкоманды

Когда действий несколько, у каждого свои аргументы. Их описывает перечисление:

```rust
use clap::{Parser, Subcommand};

/// Manage the shop catalog
#[derive(Parser)]
struct Cli {
    #[command(subcommand)]
    command: Command,
}

#[derive(Subcommand)]
enum Command {
    /// Add a product
    Add {
        name: String,
        #[arg(long)]
        price: u32,
    },
    /// Show products
    List {
        /// Only cheaper than this price
        #[arg(long)]
        cheaper: Option<u32>,
    },
}

fn main() {
    match Cli::parse().command {
        Command::Add { name, price } => println!("added {name} for {price}"),
        Command::List { cheaper: Some(limit) } => println!("products below {limit}"),
        Command::List { cheaper: None } => println!("all products"),
    }
}
```

```text
$ shop add tea --price 250
added tea for 250
$ shop list --cheaper 100
products below 100
$ shop list
all products
$ shop help
Manage the shop catalog

Usage: shop <COMMAND>

Commands:
  add   Add a product
  list  Show products
  help  Print this message or the help of the given subcommand(s)

Options:
  -h, --help  Print help
$ shop add --help
Add a product

Usage: shop add --price <PRICE> <NAME>

Arguments:
  <NAME>  

Options:
      --price <PRICE>  
  -h, --help           Print help
```

Компилятор проследит, что `match` разобрал все команды. У каждой своя справка.

## Когда использовать

**Подходит:** любая утилита, которую будут запускать другие люди; подкоманды; проверка значений.

**Не подходит, лучше взять другое:**

- единственный аргумент в личном скрипте → [`std::env::args`](../01-first-tool/overview.ru.md);
- крошечный бинарный файл → `lexopt`: clap добавляет сотни килобайт и несколько секунд сборки;
- настройки, которые не меняются от запуска к запуску → [файл конфигурации](../05-configuration/overview.ru.md).

| | clap | lexopt, pico-args | вручную |
|---|---|---|---|
| Справка и подсказки | готовы | пишете сами | пишете сами |
| Проверка типов | по типу поля | частично | вручную |
| Размер и сборка | заметны | малы | нет |
| Подкоманды | есть | вручную | вручную |

## Попробуйте сами

<details>
<summary>Поменяйте `count: u32` на `count: Option<u32>` и уберите значение по умолчанию. Что изменится в справке и в коде?</summary>


Исчезнет `[default: 1]`, а в коде придётся решить, что делать с `None`. Значение по умолчанию лучше задавать в анкете: его видит пользователь.


</details>

<details>
<summary>Запустите `shop --help` и `shop -h` для структуры, где комментарий к полю состоит из двух абзацев. В чём разница?</summary>


`-h` показывает первый абзац, `--help` — весь текст.


</details>

<details>
<summary>Добавьте поле `price: u32` с `#[arg(short)]` рядом с `product` с `#[arg(short)]`. Что будет?</summary>


Оба хотят `-p`. Ошибка появится при запуске отладочной сборки; её ловят тестом из [экспертного файла](expert.ru.md).


</details>

## Ошибки новичка

- ❌ `count: String` и ручной `parse` → ✅ сразу `u32`.
- ❌ `#[arg(long)] force: Option<bool>` → ✅ `bool`: иначе придётся писать `--force true`.
- ❌ Обычный комментарий `//` вместо `///` → ✅ в справку попадает только `///`.
- ❌ Читать аргументы по всему коду → ✅ разобрать один раз в `main` и передать значения.

## Итоги

- Структура описывает командную строку, clap строит разбор, справку и ошибки.
- Тип поля задаёт обязательность и проверку.
- Подкоманды — перечисление.

**Дальше:** аргумент указал на файл — как прочитать его, не загружая целиком, в [модуле 03](../03-files-and-streams/overview.ru.md).

## Связанные материалы

- [01 · Первая утилита](../01-first-tool/overview.ru.md)
- [Rust: макросы](../../../rust/modules/17-macros/overview.ru.md)

## Источники

- [clap: Derive Tutorial](https://docs.rs/clap/latest/clap/_derive/_tutorial/index.html)
- [clap: Derive Reference](https://docs.rs/clap/latest/clap/_derive/index.html)
