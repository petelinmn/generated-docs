---
title: "04 · Ошибки для пользователя: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 04-errors
part: 1
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# 04 · Ошибки для пользователя: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Как устроен anyhow::Error

Это один указатель на кучу, где лежат таблица функций, стек вызовов и сама ошибка; поэтому `Result<(), anyhow::Error>` занимает одно машинное слово. Преобразование работает для всего, что `Error + Send + Sync + 'static`. Сам `anyhow::Error` трейт `Error` **не** реализует: иначе `From<E: Error>` пересёкся бы с `From<T> for T`. Отсюда и сложности там, где требуется `impl Error`.

| Формат | Что печатает |
|---|---|
| `{}` | верхний слой |
| `{:#}` | слои через `: ` |
| `{:?}` | верхний слой, `Caused by`, стек вызовов |
| `{:#?}` | устройство как у `derive(Debug)` |

## Стек вызовов

```rust
use anyhow::{Result, anyhow};

fn find(name: &str) -> Result<u32> {
    Err(anyhow!("no product {name:?}"))
}

fn main() {
    let error = find("lamp").unwrap_err();
    println!("{error}");
    println!("{:?}", error.backtrace().status());
}
```

```text
$ shop
no product "lamp"
Disabled
$ RUST_BACKTRACE=1 shop
no product "lamp"
Captured
$ RUST_BACKTRACE=1 RUST_LIB_BACKTRACE=0 shop
no product "lamp"
Disabled
```

`anyhow` запоминает стек в момент создания ошибки, если включена `RUST_BACKTRACE`. `RUST_LIB_BACKTRACE=0` оставляет стек только паникам. Пользователю стек не показывают; имена функций есть, пока из файла не удалены символы (`strip`, [модуль 11](../11-distribution/overview.ru.md)).

## Паника с человеческим лицом

```rust
fn main() {
    std::panic::set_hook(Box::new(|info| {
        let place = info.location().map_or("?".to_string(), |l| format!("{}:{}", l.file(), l.line()));
        eprintln!("shop: internal error at {place}: this is a bug, please report it");
        eprintln!("details: {}", info.payload_as_str().unwrap_or("unknown"));
    }));
    let prices: Vec<u32> = Vec::new();
    println!("{}", prices[0]);
}
```

```text
$ shop
shop: internal error at src/main.rs:8: this is a bug, please report it
details: index out of bounds: the len is 0 but the index is 0
$ echo "code: $?"
code: 101
```

Обработчик меняет сообщение, но не код 101 и не саму раскрутку стека. Крейт `human-panic` сохраняет отчёт в файл. С `panic = "abort"` процесс завершится сигналом `SIGABRT`, и деструкторы не выполнятся.

## Ошибка с местом в тексте

Для файлов, которые пишет человек, покажите место:

```rust
use miette::{Diagnostic, NamedSource, SourceSpan};
use thiserror::Error;

#[derive(Debug, Error, Diagnostic)]
#[error("wrong price")]
#[diagnostic(help("the price is a whole number of cents"))]
struct PriceError {
    #[source_code]
    text: NamedSource<String>,
    #[label("expected a number")]
    place: SourceSpan,
}

fn main() -> miette::Result<()> {
    let text = "tea,250\nlamp,abc\n";
    let start = text.find("abc").unwrap();
    Err(PriceError {
        text: NamedSource::new("orders.csv", text.to_string()),
        place: (start, 3).into(),
    })?
}
```

```text
$ shop 2>&1 | cat
Error:   × wrong price
   ╭─[orders.csv:2:6]
 1 │ tea,250
 2 │ lamp,abc
   ·      ─┬─
   ·       ╰── expected a number
   ╰────
  help: the price is a whole number of cents
```

Крейт `miette` (возможность `fancy` рисует рамки и цвет) берёт текст, отрезок и подсказку. Отрезок измеряется в байтах.

## Пример code review

Изменение: «считать сумму заказов из файла».

```rust
use std::fs;

fn total(path: &str) -> u32 {
    let text = fs::read_to_string(path).unwrap();
    text.lines()
        .filter_map(|line| line.split_once(',')?.1.parse::<u32>().ok())
        .sum()
}

fn main() {
    let path = std::env::args().nth(1).expect("no path");
    println!("Error reading? total = {}", total(&path));
}
```

Замечания:

1. **Критично.** `filter_map(… .ok())` молча выбрасывает строки с ошибкой: сумма неверна, и никто не узнает.
2. **Важно.** `unwrap()` на чтении файла: паника и код 101 вместо сообщения.
3. **Важно.** `sum()` для `u32` при переполнении паникует в отладочной сборке и даёт неверное число в обычной.
4. **Важно.** К результату приклеен текст `Error reading? total =`: вывод нельзя передать дальше.
5. **Мелочь.** `expect("no path")` — это тоже паника; нужна подсказка об использовании.

Исправлено:

```rust
use std::{fs, process::ExitCode};

use anyhow::{Context, Result};

fn total(text: &str) -> Result<u32> {
    let mut total = 0u32;
    for (index, line) in text.lines().enumerate() {
        let number = index + 1;
        let (_, price) = line.split_once(',').with_context(|| format!("line {number}: no comma"))?;
        let price: u32 = price.parse().with_context(|| format!("line {number}: price {price:?}"))?;
        total = total.checked_add(price).context("the total is too large")?;
    }
    Ok(total)
}

fn run() -> Result<()> {
    let path = std::env::args().nth(1).context("specify a file: shop FILE")?;
    let text = fs::read_to_string(&path).with_context(|| format!("cannot read {path}"))?;
    println!("{}", total(&text).with_context(|| path)?);
    Ok(())
}

fn main() -> ExitCode {
    run().map_or_else(
        |error| {
            eprintln!("shop: {error:#}");
            ExitCode::FAILURE
        },
        |()| ExitCode::SUCCESS,
    )
}
```

```text
$ printf 'tea,250\nlamp,abc\n' > o.csv
$ shop o.csv
shop: o.csv: line 2: price "abc": invalid digit found in string
```

## Вопросы с собеседований

<details>
<summary>`anyhow` или `thiserror`?</summary>


`anyhow` — где ошибку покажут человеку, `thiserror` — где код разбирает виды. Часто вместе: библиотека на `thiserror`, `main` на `anyhow`.


</details>

<details>
<summary>Чем `context` отличается от `map_err`?</summary>


`context` сохраняет исходную ошибку как причину; `map_err` заменяет её тем, что вернёт функция.


</details>

<details>
<summary>Зачем `with_context`, если есть `context`?</summary>


Строка строится лениво: успешный путь не тратит время на `format!`.


</details>

<details>
<summary>Что такое `source()`?</summary>


Метод трейта `Error`, возвращает причину; по нему строится цепочка.


</details>

<details>
<summary>Почему `{}` не показывает причину?</summary>


По соглашению `Display` описывает только свой слой, причину отдаёт `source`. Если сделать и то и другое, она напечатается дважды.


</details>

<details>
<summary>Когда уместен `expect`?</summary>


Когда неудача невозможна по логике программы; текст объясняет, почему.


</details>

<details>
<summary>Какой код у паники?</summary>


101; при `panic = "abort"` — сигнал.


</details>

<details>
<summary>Как отличить «файл не найден» от прочих ошибок?</summary>


`io::Error::kind()`, через `downcast_ref` по цепочке.


</details>

<details>
<summary>Почему `anyhow::Error` не реализует `Error`?</summary>


Из-за пересечения реализаций `From`.


</details>

<details>
<summary>Что делать с ошибкой в деструкторе?</summary>


`Drop` не возвращает `Result`: дайте явный метод (`close`, `flush`) и вызывайте его.


</details>

## Чек-лист code review

- В сообщении есть объект и действие.
- Ошибка не проглочена: нет `.ok()`, `let _ =` и `unwrap_or_default` без причины.
- `unwrap`/`expect` только для невозможного.
- Печать — один раз, в stderr, код ненулевой.
- Решения принимаются по виду, а не по тексту.
- Стек и `Debug` не показаны пользователю.
- В сообщении нет секретов.

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Rust: обработка ошибок](../../../rust/modules/05-error-handling/overview.ru.md)

## Источники

- [anyhow: Error](https://docs.rs/anyhow/latest/anyhow/struct.Error.html)
- [std: panic::set_hook](https://doc.rust-lang.org/std/panic/fn.set_hook.html)
- [miette](https://docs.rs/miette/latest/miette/)
