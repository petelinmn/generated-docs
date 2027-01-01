---
title: "06 · Вывод: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 06-output
part: 2
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# 06 · Вывод: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [файлы и потоки](../03-files-and-streams/overview.ru.md), [stdout и stderr](../01-first-tool/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Список товаров печатается красивой таблицей с евро и цветом. Менеджер доволен, а скрипт, который вчера брал второй столбец, сломался. После модуля читатель умеет:

- узнавать, кто читает вывод;
- красить текст так, чтобы цвет не попал в файл;
- отдавать данные в JSON.

## Модель: витрина и склад

В витрине товар стоит красиво: подсветка, ценники, свободное место. На складе — коробки с кодами одинаковой формы, чтобы их брал погрузчик. Товар тот же. **Терминал** — витрина: выравнивание, цвет, округление. **Конвейер или файл** — склад: одна запись на строку, точные числа, никаких украшений. Кто за дверью, подсказывает `is_terminal()`.

```mermaid
flowchart LR
  D["данные"] --> Q{"stdout — терминал?"}
  Q -->|да| H["выравнивание, цвет, 2.50 EUR"]
  Q -->|нет| M["tea → табуляция → 250"]
  D -->|"--format json"| J["JSON: всегда одинаковый"]
```

## Кто читает

В примере из обзора первая команда запущена через `script`: она изображает терминал. Вторая ушла в `cat`, и программа напечатала поля через табуляцию и цену в центах. `{name:<10}` дополняет до десяти символов слева, `{:>8.2}` — справа, два знака после точки.

## Цвет

Цвет — это невидимые **управляющие последовательности** (escape sequences) внутри текста: терминал их исполняет, файл хранит как мусор. Крейт `anstream` заменяет `println!` на версию, которая убирает их, когда читает не терминал:

```rust
use std::io::Write;

use anstream::{eprintln, println};
use anstyle::{AnsiColor, Style};

const GOOD: Style = AnsiColor::Green.on_default();
const BAD: Style = AnsiColor::Red.on_default().bold();

fn main() {
    println!("{GOOD}in stock{GOOD:#} tea");
    eprintln!("{BAD}error:{BAD:#} no lamp");
    anstream::stdout().flush().unwrap();
}
```

```text
$ script -qc shop /dev/null | tr -d '\r' | cat -v
^[[32min stock^[[0m tea
^[[1m^[[31merror:^[[0m no lamp
$ shop | cat -v
error: no lamp
in stock tea
$ NO_COLOR=1 script -qc shop /dev/null | tr -d '\r' | cat -v
in stock tea
error: no lamp
$ CLICOLOR_FORCE=1 shop 2> /dev/null | cat -v
^[[32min stock^[[0m tea
```

`^[[32m` — «зелёный», `^[[0m` — «сброс»; `cat -v` сделал их видимыми. Переменная **`NO_COLOR`** с любым непустым значением отключает цвет — общее соглашение. `{GOOD:#}` — закрывающий код стиля.

Цвет дополняет слово, а не заменяет: «error:» понятно и без красного.

## Форматы для скриптов

Автоматического переключения мало: скрипту нужен формат, который не изменится никогда.

```rust
use std::io::{self, Write};

use clap::{Parser, ValueEnum};
use serde::Serialize;

#[derive(Serialize)]
struct Product {
    id: u32,
    name: &'static str,
    price_cents: u32,
}

#[derive(Clone, Copy, ValueEnum)]
enum Format {
    Table,
    Json,
    Jsonl,
}

#[derive(Parser)]
struct Cli {
    #[arg(long, value_enum, default_value_t = Format::Table)]
    format: Format,
}

fn main() -> anyhow::Result<()> {
    let products = [
        Product { id: 1, name: "tea", price_cents: 250 },
        Product { id: 2, name: "lamp", price_cents: 1999 },
    ];
    let mut out = io::BufWriter::new(io::stdout().lock());
    match Cli::parse().format {
        Format::Table => {
            writeln!(out, "{:>3}  {:<8}{:>8}", "ID", "NAME", "PRICE")?;
            for p in &products {
                writeln!(out, "{:>3}  {:<8}{:>8.2}", p.id, p.name, f64::from(p.price_cents) / 100.0)?;
            }
        }
        Format::Json => {
            serde_json::to_writer_pretty(&mut out, &products)?;
            writeln!(out)?;
        }
        Format::Jsonl => {
            for p in &products {
                serde_json::to_writer(&mut out, p)?;
                writeln!(out)?;
            }
        }
    }
    out.flush()?;
    Ok(())
}
```

```text
$ shop
 ID  NAME       PRICE
  1  tea         2.50
  2  lamp       19.99
$ shop --format json
[
  {
    "id": 1,
    "name": "tea",
    "price_cents": 250
  },
  {
    "id": 2,
    "name": "lamp",
    "price_cents": 1999
  }
]
$ shop --format jsonl | grep lamp
{"id":2,"name":"lamp","price_cents":1999}
```

- **JSON** — один документ; его разбирают `jq` и любой язык.
- **JSON Lines** — объект на строку: можно обрабатывать по мере поступления и фильтровать `grep`.
- Деньги — целыми центами, имя поля говорит о единицах.

Поля, которые однажды напечатаны, нельзя переименовать: их уже читают.

## Когда использовать

**Подходит:** любая утилита с результатом из нескольких полей.

**Не подходит, лучше взять другое:**

- одно значение → просто напечатать его строкой;
- экран, который обновляется и реагирует на клавиши → [ratatui](../09-tui/overview.ru.md);
- журнал службы → крейт `tracing` с собственным форматом.

| Формат | Человек | `grep`, `awk` | `jq`, программы | По частям |
|---|---|---|---|---|
| таблица | удобно | хрупко | нет | зависит от ширины |
| TSV | сносно | удобно | можно | да |
| JSON | сносно | неудобно | удобно | нет |
| JSON Lines | плохо | можно | удобно | да |

## Попробуйте сами

<details>
<summary>Запустите `shop | less` с цветом через `anstream`. Почему он пропал и как вернуть?</summary>


`less` — не терминал для программы. `CLICOLOR_FORCE=1 shop | less -R` заставит красить и показывать.


</details>

<details>
<summary>Замените `price_cents` на число `2.5`. Чем это хуже?</summary>


Дробные числа двоичные: при сложении появится `0.30000000000000004`. Центы точны.


</details>

<details>
<summary>Напечатайте `{:<8}` для слова «お茶». Ровная ли таблица?</summary>


Нет: символ занимает два столбца, а считается за один. См. [продвинутую теорию](advanced.ru.md).


</details>

## Ошибки новичка

- ❌ Управляющие коды прямо в `println!` → ✅ `anstream`: в файле их не будет.
- ❌ `Done!` в stdout после данных → ✅ stderr.
- ❌ `println!("{:?}", products)` как формат для скриптов → ✅ JSON: вид `Debug` не обещан.
- ❌ Ошибка в JSON-режиме смешана с данными → ✅ stderr и код возврата.

## Итоги

- Экран получает красоту, конвейер — устойчивые данные.
- Цвет убирается сам, `NO_COLOR` соблюдается.
- Формат для скриптов — обещание.

**Дальше:** утилита запускает другие программы и слышит `Ctrl+C` — [модуль 07](../07-processes-and-signals/overview.ru.md).

## Связанные материалы

- [01 · Первая утилита](../01-first-tool/overview.ru.md)
- [09 · Интерфейс в терминале](../09-tui/overview.ru.md)

## Источники

- [std: IsTerminal](https://doc.rust-lang.org/std/io/trait.IsTerminal.html)
- [anstream](https://docs.rs/anstream/latest/anstream/)
- [NO_COLOR](https://no-color.org/)
- [JSON Lines](https://jsonlines.org/)
