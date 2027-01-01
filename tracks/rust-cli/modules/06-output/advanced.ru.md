---
title: "06 · Вывод: продвинутая теория"
lang: ru
track: rust-cli
kind: module
doc: advanced
slug: 06-output
part: 2
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# 06 · Вывод: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Прогресс

```rust
use std::{thread, time::Duration};

use indicatif::{ProgressBar, ProgressStyle};

fn main() {
    let bar = ProgressBar::new(50).with_style(
        ProgressStyle::with_template("{msg} [{bar:20}] {pos}/{len} {eta}").unwrap().progress_chars("=> "),
    );
    bar.set_message("importing");
    for id in 1..=50 {
        if id == 20 {
            bar.println("warning: order 20 has no address");
        }
        thread::sleep(Duration::from_millis(5));
        bar.inc(1);
    }
    bar.finish_and_clear();
    println!("imported 50 orders");
}
```

```text
$ shop 2> progress.txt
imported 50 orders
$ wc -c < progress.txt
0
```

Полоса рисуется в stderr и только на терминале: в файл не попало ни байта, вместе с ней пропало и предупреждение через `bar.println`. Если сообщение важно и без терминала, печатайте его через `bar.suspend(|| eprintln!(…))`. Обновление ограничено примерно двадцатью кадрами в секунду, поэтому `inc` можно звать часто. Если объём неизвестен, берут `ProgressBar::new_spinner()`.

## Ширина текста

```rust
use unicode_width::UnicodeWidthStr;

fn pad(text: &str, width: usize) -> String {
    format!("{text}{}", " ".repeat(width.saturating_sub(text.width())))
}

fn main() {
    for name in ["tea", "чай", "お茶", "cafe\u{301}"] {
        println!("bytes {:>2}, chars {}, columns {}", name.len(), name.chars().count(), name.width());
    }
    for name in ["tea", "お茶"] {
        println!("|{name:<6}| |{}|", pad(name, 6));
    }
}
```

```text
$ shop
bytes  3, chars 3, columns 3
bytes  6, chars 3, columns 3
bytes  6, chars 2, columns 4
bytes  6, chars 5, columns 4
|tea   | |tea   |
|お茶    | |お茶  |
```

Форматирование Rust дополняет по числу `char`, а терминал выводит столбцы. Иероглиф занимает два, знак ударения — ноль. Крейт `unicode-width` считает столбцы.

## Таблица, которая помещается

```rust
use comfy_table::{CellAlignment, ContentArrangement, Table, presets::UTF8_HORIZONTAL_ONLY};

fn main() {
    let mut table = Table::new();
    table
        .load_style(UTF8_HORIZONTAL_ONLY)
        .set_content_arrangement(ContentArrangement::Dynamic)
        .set_width(44)
        .set_header(["product", "price", "description"])
        .add_row(["tea", "2.50", "black tea from the south of India, 100 g"])
        .add_row(["お茶", "12.00", "green"]);
    table.column_mut(1).unwrap().set_cell_alignment(CellAlignment::Right);
    println!("{table}");
}
```

```text
$ shop
────────────────────────────────────────────
 product   price   description              
════════════════════════════════════════════
 tea        2.50   black tea from the south 
                   of India, 100 g          
────────────────────────────────────────────
 お茶      12.00   green                    
────────────────────────────────────────────
```

`comfy-table` переносит текст внутри ячеек и узнаёт ширину терминала. Для скриптов таблицу не используют.

## Постраничный вывод

```rust
use std::{
    env,
    io::{self, IsTerminal, Write},
    process::{Command, Stdio},
};

fn show(text: &str) -> io::Result<()> {
    if !io::stdout().is_terminal() {
        return io::stdout().write_all(text.as_bytes());
    }
    let pager = env::var("PAGER").unwrap_or_else(|_| "less".to_string());
    let mut child = match Command::new(&pager).env("LESS", "FRX").stdin(Stdio::piped()).spawn() {
        Ok(child) => child,
        Err(_) => return io::stdout().write_all(text.as_bytes()),
    };
    let result = child.stdin.take().expect("piped").write_all(text.as_bytes());
    child.wait()?;
    match result {
        Err(error) if error.kind() == io::ErrorKind::BrokenPipe => Ok(()),
        other => other,
    }
}

fn main() -> io::Result<()> {
    let report: String = (1..=100).map(|id| format!("order {id}\n")).collect();
    show(&report)
}
```

```text
$ shop | tail -n 1
order 100
$ PAGER="wc" script -qc shop /dev/null | tr -d '\r'
    100     200     892
```

Так ведёт себя git: длинный результат открывается в `less`. `LESS=FRX` — не открывать, если всё помещается (`F`), показать цвет (`R`), не чистить экран (`X`). Если `PAGER` не запустился, печатаем напрямую. Выход из `less` до конца закрывает канал — это не ошибка.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| полоса прогресса в stdout | мусор в данных | stderr |
| `println!` при живой полосе | рваный экран | `bar.println`, `suspend` |
| вывод меняется от ширины терминала в скрипте | случайные поломки | фиксированный формат без терминала |
| только цвет отличает ошибку | не виден части людей | слово или знак |

## Связанные материалы

- [01 · Первая утилита](../01-first-tool/overview.ru.md)
- [09 · Интерфейс в терминале](../09-tui/overview.ru.md)

## Источники

- [indicatif](https://docs.rs/indicatif/latest/indicatif/)
- [unicode-width](https://docs.rs/unicode-width/latest/unicode_width/)
- [comfy-table](https://docs.rs/comfy-table/latest/comfy_table/)
