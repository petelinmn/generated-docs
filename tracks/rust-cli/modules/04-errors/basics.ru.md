---
title: "04 · Ошибки для пользователя: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 04-errors
part: 1
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# 04 · Ошибки для пользователя: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [файлы и потоки](../03-files-and-streams/overview.ru.md), [ошибки в Rust](../../../rust/modules/05-error-handling/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Утилита читает файлы и аргументы, и всё это отказывает. `?` из [прошлого модуля](../03-files-and-streams/overview.ru.md) честно передаёт ошибку наверх — и пользователь видит такое:

```rust
fn main() -> Result<(), Box<dyn std::error::Error>> {
    let text = std::fs::read_to_string("catalog.json")?;
    let products: Vec<String> = serde_json::from_str(&text)?;
    println!("{}", products.len());
    Ok(())
}
```

```text
$ shop
Error: Os { code: 2, kind: NotFound, message: "No such file or directory" }
```

Какой файл? Что с этим делать? После модуля читатель умеет:

- добавлять к ошибке контекст;
- печатать цепочку причин;
- отличать ошибку пользователя от ошибки программы.

## Модель: записки курьеру

Посылка не доехала. Курьер пишет: «дверь заперта». Склад добавляет: «не доставлен заказ 7 на Садовую, 5». Менеджер: «клиент не получил чайник». Каждый слой знает своё и **прикладывает записку**, не выбрасывая чужую. Вместе они дают и суть, и первопричину. В Rust записка — это **контекст**, а стопка записок — **цепочка причин** (`source`).

```mermaid
flowchart TD
  A["main: печатает цепочку"] --> B["load: каталог catalog.json не прочитан"]
  B --> C["std::fs: No such file or directory"]
```

## anyhow: контекст к любой ошибке

Крейт `anyhow` (`cargo add anyhow`) даёт тип `anyhow::Error`, в который `?` превращает любую ошибку. Программа из обзора:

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

- Верхняя строка — что не получилось, на языке задачи.
- `Caused by` — причины до самой первой.
- `with_context` принимает замыкание: строка строится, только если ошибка случилась.

## Одна строка и свои ошибки

Возврат `Err` из `main` печатает подробный вид. Для утилиты привычнее одна строка с именем программы:

```rust
use std::process::ExitCode;

use anyhow::{Context, Result, bail, ensure};

fn price(text: &str) -> Result<u32> {
    let price: u32 = text.parse().with_context(|| format!("wrong price {text:?}"))?;
    ensure!(price > 0, "the price must be positive");
    if price > 1_000_000 {
        bail!("the price {price} is too high: check the currency");
    }
    Ok(price)
}

fn run() -> Result<()> {
    let text = std::env::args().nth(1).context("specify a price, for example: shop 250")?;
    println!("price: {}", price(&text)?);
    Ok(())
}

fn main() -> ExitCode {
    match run() {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("shop: {error:#}");
            ExitCode::FAILURE
        }
    }
}
```

```text
$ shop
shop: specify a price, for example: shop 250
$ shop abc
shop: wrong price "abc": invalid digit found in string
$ shop 0
shop: the price must be positive
$ shop 2500000
shop: the price 2500000 is too high: check the currency
$ shop 250
price: 250
```

- `{error:#}` — цепочка через двоеточие; просто `{error}` показал бы только верхний слой.
- `bail!` — сразу вернуть ошибку, `ensure!` — вернуть, если условие ложно.
- `.context(…)` работает и на `Option`: `None` становится ошибкой.
- Сообщения начинаются с маленькой буквы и без точки: они склеиваются.

## Что писать в сообщении

| Плохо | Хорошо |
|---|---|
| `error` | `cannot read the catalog catalog.json: Permission denied` |
| `invalid input` | `wrong price "abc": expected a number` |
| `limit exceeded` | `the price 2500000 is too high: check the currency` |

Назовите объект (файл, строку, значение), действие и, если он известен, выход.

## Паника — для своих ошибок

`unwrap()` на файле, которого нет, — это сообщение `called Result::unwrap() on an Err value` и код 101. Пользователь решит, что программа сломана, и будет прав. Паника уместна там, где неудача означает ошибку в самой программе; тогда `expect("…")` объясняет, почему это невозможно.

## Когда использовать

**Подходит** `anyhow`: любая утилита, где ошибка в итоге будет показана человеку.

**Не подходит, лучше взять другое:**

- вызывающий код выбирает действие по виду ошибки → `thiserror` ([продвинутая теория](advanced.ru.md));
- публичная библиотека → свои типы: `anyhow` в её сигнатуре навязывает выбор;
- отсутствие — обычный ответ («товара нет») → `Option`.

| | `anyhow` | `thiserror` | `Box<dyn Error>` |
|---|---|---|---|
| Кому | программе | библиотеке | маленькому скрипту |
| Контекст | `.context` | поля вариантов | нет |
| Разбор по видам | `downcast_ref` | `match` | `downcast_ref` |
| Печать цепочки | готова | пишете сами | нет |

## Попробуйте сами

<details>
<summary>Замените `{error:#}` на `{error}`. Что потеряется?</summary>


Причина: останется `wrong price "abc"` без `invalid digit found in string`.


</details>

<details>
<summary>Уберите `with_context` у чтения файла. Что увидит пользователь?</summary>


`No such file or directory (os error 2)` без имени файла: стандартная библиотека путь в ошибку не кладёт.


</details>

<details>
<summary>Что будет, если вызвать `shop -- -5` с проверкой цены в `u32`?</summary>


`wrong price "-5": invalid digit found in string`: беззнаковый тип минус не понимает. Сообщение верное, но можно лучше: разобрать `i64` и сказать «цена не может быть отрицательной».


</details>

## Ошибки новичка

- ❌ `unwrap()` на файлах и вводе → ✅ `?` с контекстом.
- ❌ Контекст повторяет причину: `failed: No such file: No such file` → ✅ каждый слой добавляет своё.
- ❌ Ошибка в stdout → ✅ `eprintln!`.
- ❌ Напечатать ошибку и вернуть 0 → ✅ ненулевой код.

## Итоги

- Сообщение: что, с чем, почему, что делать.
- `anyhow` собирает цепочку, `{:#}` её печатает.
- Паника — не способ сообщить об ошибке ввода.

**Дальше:** путь к каталогу приходится писать в каждой команде. Настройки — в [модуле 05](../05-configuration/overview.ru.md).

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Rust: обработка ошибок](../../../rust/modules/05-error-handling/overview.ru.md)

## Источники

- [anyhow](https://docs.rs/anyhow/latest/anyhow/)
- [Command Line Applications in Rust: Nicer error reporting](https://rust-cli.github.io/book/tutorial/errors.html)
- [The Rust Programming Language: To panic! or Not](https://doc.rust-lang.org/book/ch09-03-to-panic-or-not-to-panic.html)
