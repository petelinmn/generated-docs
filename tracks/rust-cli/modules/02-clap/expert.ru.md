---
title: "02 · Разбор аргументов с clap: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 02-clap
part: 1
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# 02 · Разбор аргументов с clap: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Builder: то же без макросов

```rust
use clap::{Arg, ArgAction, Command, value_parser};

fn cli() -> Command {
    Command::new("shop")
        .about("Show prices")
        .arg(Arg::new("product").required(true))
        .arg(
            Arg::new("count")
                .short('c')
                .long("count")
                .value_parser(value_parser!(u32))
                .default_value("1"),
        )
        .arg(Arg::new("quiet").short('q').action(ArgAction::SetTrue))
}

fn main() {
    let matches = cli().get_matches();
    let product = matches.get_one::<String>("product").expect("required");
    let count = *matches.get_one::<u32>("count").expect("has a default");
    println!("{product} {count} {}", matches.get_flag("quiet"));
}
```

```text
$ shop tea -qc2
tea 2 true
```

derive создаёт именно такой код. Builder нужен, когда набор опций известен только при запуске (дополнения, команды из файла). Цена — имена-строки: опечатка в `get_one` станет паникой. Подходы смешиваются: `Cli::command()` отдаёт `Command`, который можно дополнить.

## Тест описания и разбора

```rust
use clap::{CommandFactory, Parser, error::ErrorKind};

#[derive(Parser, Debug, PartialEq)]
#[command(name = "shop")]
struct Cli {
    product: String,
    #[arg(short, long, default_value_t = 1)]
    count: u32,
}

fn main() {
    println!("{:?}", Cli::parse());
}

#[test]
fn definition_is_valid() {
    Cli::command().debug_assert();
}

#[test]
fn parses() {
    let cli = Cli::try_parse_from(["shop", "tea", "-c3"]).unwrap();
    assert_eq!(cli, Cli { product: "tea".into(), count: 3 });
}

#[test]
fn rejects_a_wrong_count() {
    let error = Cli::try_parse_from(["shop", "tea", "-c", "x"]).unwrap_err();
    assert_eq!(error.kind(), ErrorKind::ValueValidation);
    assert_eq!(error.exit_code(), 2);
}
```

```text
running 3 tests
...
test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

`debug_assert` находит противоречия: повтор `-p`, ссылку на несуществующую опцию, значение по умолчанию неверного типа. Без теста они проявляются паникой при запуске отладочной сборки:

```text
$ shop -p 5 2>&1 | head -n 3

thread 'main' (743) panicked at ~/.cargo/registry/clap_builder-4.6.10\src\builder\debug_asserts.rs:125:17:
Command rcllab: Short option names must be unique for each argument, but '-p' is in use by both 'price' and 'product'
```

`try_parse_from` возвращает `Result` и не завершает процесс, первый элемент — имя программы.

## Справочник атрибутов

| Атрибут `#[arg(…)]` | Назначение |
|---|---|
| `short`, `long`, `alias`, `visible_alias` | имена |
| `default_value`, `default_value_t`, `default_values_t` | значение по умолчанию |
| `value_name`, `help`, `long_help`, `hide` | справка |
| `num_args`, `value_delimiter`, `value_terminator` | число значений |
| `last`, `trailing_var_arg`, `allow_hyphen_values` | аргументы для другой программы |
| `action` | `Set`, `Append`, `SetTrue`, `Count` |
| `value_parser`, `value_enum` | разбор |
| `value_hint` | подсказка для автодополнения |

| Атрибут `#[command(…)]` | Назначение |
|---|---|
| `name`, `version`, `about`, `author` | сведения |
| `subcommand`, `flatten` | на поле: вложение |
| `arg_required_else_help` | справка вместо ошибки при пустом вызове |
| `propagate_version`, `disable_help_subcommand` | поведение подкоманд |
| `after_help`, `next_help_heading` | примеры и разделы справки |
| `args_conflicts_with_subcommands` | опции или подкоманда |

## Подвохи значений

```rust
use clap::Parser;

#[derive(Parser, Debug)]
struct Cli {
    /// Change of the price, may be negative
    #[arg(long, allow_negative_numbers = true)]
    change: Option<i32>,
    #[arg(long)]
    strict: Option<i32>,
    /// Tags through a comma
    #[arg(long, value_delimiter = ',')]
    tags: Vec<String>,
    /// Color: always when given without a value
    #[arg(long, num_args = 0..=1, default_missing_value = "always", require_equals = true)]
    color: Option<String>,
    /// Command to run
    #[arg(last = true)]
    command: Vec<String>,
}

fn main() {
    println!("{:?}", Cli::parse());
}
```

```text
$ shop --change -5 --tags new,sale --color
Cli { change: Some(-5), strict: None, tags: ["new", "sale"], color: Some("always"), command: [] }
$ shop --color=never -- ls -la
Cli { change: None, strict: None, tags: [], color: Some("never"), command: ["ls", "-la"] }
$ shop --strict -5
error: unexpected argument '-5' found

  tip: to pass '-5' as a value, use '-- -5'

Usage: shop [OPTIONS] [-- <COMMAND>...]

For more information, try '--help'.
```

- Отрицательное число похоже на флаг: нужен `allow_negative_numbers`.
- `--color` без значения разрешает `num_args = 0..=1`; без `require_equals` он поглотил бы следующий аргумент.
- `last = true` собирает всё после `--`: так пишут обёртки вроде `cargo run`.
- `Vec<T>` у опции без `value_delimiter` требует повторения: `--tags a --tags b`. С `num_args = 1..` опция забирает все слова подряд, включая позиционные.

## Совместимость

Командная строка — публичный интерфейс. Добавить опцию безопасно, переименовать или сделать обязательной — нет. Старое имя оставляют через `alias` и предупреждают в stderr. Сообщения clap меняются между версиями: скриптам следует опираться на код, а снимки справки в тестах обновлять осознанно.

## Вопросы с собеседований

<details>
<summary>Как сделать аргумент необязательным?</summary>


`Option<T>` или значение по умолчанию.


</details>

<details>
<summary>Чем `default_value` отличается от `default_value_t`?</summary>


Первый — строка, которая проходит разбор; второй — значение типа, нужен `Display`.


</details>

<details>
<summary>Как запретить две опции вместе?</summary>


`conflicts_with` или группа с `multiple = false`.


</details>

<details>
<summary>`parse` или `try_parse`?</summary>


`parse` сам печатает ошибку и завершает процесс; `try_parse` возвращает `Result` — для тестов и своих сообщений.


</details>

<details>
<summary>Как повторно использовать набор опций в нескольких командах?</summary>


Структура с `#[derive(Args)]` и `#[command(flatten)]`.


</details>

<details>
<summary>Почему ошибка в описании аргументов не видна при компиляции?</summary>


Макрос проверяет форму, а связи имён проверяются при построении `Command`. Отсюда тест с `debug_assert`.


</details>

<details>
<summary>Как передать аргументы дочерней программе?</summary>


`#[arg(last = true)]` и вызов с `--`, или `trailing_var_arg` с `allow_hyphen_values`.


</details>

<details>
<summary>Где проверять, что файл существует?</summary>


При открытии: проверка заранее ничего не гарантирует.


</details>

<details>
<summary>Как поддержать переменные окружения?</summary>


`#[arg(env = "NAME")]`; аргумент важнее переменной.


</details>

<details>
<summary>Что выбрать для маленького бинарного файла?</summary>


`lexopt` или `pico-args`: без справки и макросов, зато почти без зависимостей.


</details>

## Чек-лист code review

- Есть тест `debug_assert`.
- Ограниченные наборы — `ValueEnum`.
- У каждой опции есть описание, у команды — пример.
- Короткие имена следуют соглашениям.
- Секреты не показаны в справке.
- Переименование сохранило старое имя.
- Разобранная структура не уходит в глубину кода целиком.

## Связанные материалы

- [01 · Первая утилита](../01-first-tool/overview.ru.md)
- [Rust: макросы](../../../rust/modules/17-macros/overview.ru.md)

## Источники

- [clap: Derive Reference](https://docs.rs/clap/latest/clap/_derive/index.html)
- [clap: Arg](https://docs.rs/clap/latest/clap/struct.Arg.html)
- [clap: Command](https://docs.rs/clap/latest/clap/struct.Command.html)
