---
title: "01 · Первая утилита: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Первая утилита: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [обработка ошибок в Rust](../../../rust/modules/05-error-handling/overview.ru.md), умение запускать команды в терминале · **Время:** ~1 ч

## О чём этот модуль

Менеджер магазина хочет узнавать цену из терминала, а ночной скрипт — собирать цены в файл. Одна и та же программа должна быть удобна обоим: человеку нужны понятные сообщения, скрипту — чистые данные и знак «получилось или нет». После модуля читатель умеет:

- читать аргументы командной строки;
- разделять результат и сообщения;
- возвращать код, по которому скрипт примет решение.

## Модель: окошко выдачи

Утилита похожа на окошко выдачи заказов. Через него передают записку — **аргументы**. Товар выдают в одно окно — **stdout**, стандартный вывод. Объявления «такого нет» звучат по громкой связи — **stderr**, поток ошибок: они не попадают в пакет с товаром. В конце загорается лампочка — **код возврата**: 0 — зелёная, любое другое число — красная.

```mermaid
flowchart LR
  A["аргументы<br/>tea lamp pot"] --> P["shop"]
  P -->|stdout| O["tea 250<br/>pot 400"]
  P -->|stderr| E["no product lamp"]
  P --> C["код 1"]
```

## Подготовка

```bash
cargo new shop
cd shop
cargo run -- tea          # everything after -- goes to the program
cargo build --release     # the finished file: target/release/shop
```

В примерах программа уже собрана и вызывается как `shop`.

## Аргументы

```rust
fn main() {
    for (index, argument) in std::env::args().enumerate() {
        println!("{index}: {argument:?}");
    }
}
```

```text
$ shop add tea --price 250
0: "shop"
1: "add"
2: "tea"
3: "--price"
4: "250"
$ shop add "green tea"
0: "shop"
1: "add"
2: "green tea"
$ shop add green tea
0: "shop"
1: "add"
2: "green"
3: "tea"
$ shop *.csv
0: "shop"
1: "*.csv"
```

- Нулевой аргумент — путь, которым вызвали программу. Обычно его пропускают: `.skip(1)`.
- На слова делит оболочка, а не программа. Кавычки объединяют слова и до программы не доходят.
- Шаблон `*.csv` тоже раскрывает оболочка: подходящих файлов нет, поэтому пришёл сам шаблон. В `cmd.exe` и PowerShell раскрытия нет.
- Все аргументы — строки: число придётся разобрать самому.

## Результат, сообщения, код

```rust
use std::process::ExitCode;

const CATALOG: [(&str, u32); 3] = [("tea", 250), ("cup", 90), ("pot", 400)];

fn find(name: &str) -> Option<u32> {
    CATALOG
        .iter()
        .find(|(product, _)| *product == name)
        .map(|(_, price)| *price)
}

fn main() -> ExitCode {
    let names: Vec<String> = std::env::args().skip(1).collect();
    if names.is_empty() {
        eprintln!("usage: shop <product>...");
        return ExitCode::from(2);
    }
    let mut code = ExitCode::SUCCESS;
    for name in &names {
        match find(name) {
            Some(price) => println!("{name} {price}"),
            None => {
                eprintln!("shop: no product {name:?}");
                code = ExitCode::from(1);
            }
        }
    }
    code
}
```

```text
$ shop tea cup
tea 250
cup 90
$ echo "code: $?"
code: 0
$ shop tea lamp pot
tea 250
shop: no product "lamp"
pot 400
$ echo "code: $?"
code: 1
```

Один товар не найден, но остальные выданы: программа сделала, что могла, и честно вернула 1. В терминале оба потока видны вперемешку, а разница проявляется в скрипте:

```text
$ shop tea lamp pot > prices.txt
shop: no product "lamp"
$ cat prices.txt
tea 250
pot 400
$ shop tea lamp pot 2> /dev/null | sort
pot 400
tea 250
$ shop lamp || echo "the product was not found"
shop: no product "lamp"
the product was not found
```

- `>` перенаправил только stdout: в файле одни цены, предупреждение осталось на экране.
- В конвейер `|` тоже попадает только stdout.
- `||` выполняет следующую команду, если код не 0.

Если бы сообщение печатал `println!`, строка «no product» оказалась бы среди цен и сломала сортировку.

## Подкоманды

```rust
use std::process::ExitCode;

fn main() -> ExitCode {
    let args: Vec<String> = std::env::args().skip(1).collect();
    let args: Vec<&str> = args.iter().map(String::as_str).collect();
    match args.as_slice() {
        ["total", count, price] => match (count.parse::<u32>(), price.parse::<u32>()) {
            (Ok(count), Ok(price)) => {
                println!("{}", count * price);
                ExitCode::SUCCESS
            }
            _ => {
                eprintln!("shop: the quantity and the price must be whole numbers");
                ExitCode::from(2)
            }
        },
        ["help"] | ["--help"] | ["-h"] => {
            println!("usage: shop total <count> <price>");
            ExitCode::SUCCESS
        }
        _ => {
            eprintln!("usage: shop total <count> <price>");
            ExitCode::from(2)
        }
    }
}
```

```text
$ shop total 3 250
750
$ shop total three 250
shop: the quantity and the price must be whole numbers
$ shop --help
usage: shop total <count> <price>
$ shop
usage: shop total <count> <price>
```

Срез строк удобно сопоставлять с образцом: `["total", count, price]` проверяет и имя команды, и число аргументов. Справка, которую попросили, — это результат, она идёт в stdout с кодом 0. Справка из-за неверного вызова идёт в stderr с кодом 2.

## Когда использовать

**Подходит:** утилита для коллег и серверов, где нежелательно ставить интерпретатор; обработка больших файлов; программа, которую запускают тысячи раз.

**Не подходит, лучше взять другое:**

- склейка нескольких готовых команд → [скрипт оболочки](../../../linux/overview.ru.md);
- короткий разбор данных на один раз → Python;
- десяток флагов → [clap](../02-clap/overview.ru.md) вместо ручного разбора.

| | Rust | Go | Python | Оболочка |
|---|---|---|---|---|
| Что отдать пользователю | один файл | один файл | интерпретатор и пакеты | текст |
| Запуск | миллисекунды | миллисекунды | десятки миллисекунд | миллисекунды |
| Скорость разработки | средняя | выше средней | высокая | высокая до ~50 строк |
| Ошибки типов | при сборке | при сборке | при запуске | при запуске |

## Попробуйте сами

<details>
<summary>Замените `eprintln!` на `println!` в программе с ценами и выполните `shop tea lamp > prices.txt`. Что попадёт в файл?</summary>


Обе строки. Скрипт, читающий файл, получит «цену» из текста ошибки.


</details>

<details>
<summary>Выполните `cargo run tea --help`. Кому достанется `--help`?</summary>


Вашей программе: после первого позиционного аргумента `cargo run` передаёт остальное ей. А `cargo run --help` покажет справку самого Cargo. Надёжный способ — отделить аргументы `--`.


</details>

<details>
<summary>Что вернёт программа, если `main` ничего не возвращает и завершился?</summary>


Код 0. При панике — 101.


</details>

## Ошибки новичка

- ❌ Печатать ошибки через `println!` → ✅ `eprintln!`.
- ❌ Всегда возвращать 0 → ✅ 1 при неудаче, 2 при неверном вызове.
- ❌ `args[1]` без проверки → ✅ `args().nth(1)` и ветка `None`.
- ❌ Украшать stdout словами «Готово!» → ✅ только данные; служебное — в stderr.

## Итоги

- Аргументы — строки, на которые оболочка разделила команду.
- stdout — для результата, stderr — для людей.
- Код возврата — ответ для скрипта.

**Дальше:** справка, флаги и проверка значений без ручного разбора — [модуль 02](../02-clap/overview.ru.md).

## Связанные материалы

- [Rust: основы и Cargo](../../../rust/modules/01-basics-and-cargo/overview.ru.md)
- [Rust: обработка ошибок](../../../rust/modules/05-error-handling/overview.ru.md)
- [Linux](../../../linux/overview.ru.md)

## Источники

- [std::env::args](https://doc.rust-lang.org/std/env/fn.args.html)
- [std::process::ExitCode](https://doc.rust-lang.org/std/process/struct.ExitCode.html)
- [Command Line Applications in Rust: Output for humans and machines](https://rust-cli.github.io/book/tutorial/output.html)
