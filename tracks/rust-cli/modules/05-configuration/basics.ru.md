---
title: "05 · Конфигурация: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# 05 · Конфигурация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [аргументы с clap](../02-clap/overview.ru.md), [ошибки](../04-errors/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Каталог магазина всегда лежит в одном месте, валюта всегда евро, но каждая команда требует `--catalog … --currency EUR`. После модуля читатель умеет:

- читать файл настроек в структуру;
- задавать значения по умолчанию;
- складывать файл, окружение и аргументы в правильном порядке.

## Модель: стопка прозрачных листов

На нижнем листе напечатаны заводские значения. Сверху кладут прозрачный лист пользователя: где он что-то написал, видно его, где пусто — просвечивает нижний. Следующий лист — переменные окружения, самый верхний — аргументы команды. Программа смотрит на стопку сверху и видит по одному значению для каждой настройки.

```mermaid
flowchart TD
  A["аргумент --limit 5"] --> E["переменная SHOP_LIMIT"] --> F["файл shop.toml"] --> D["умолчание 20"]
  A -.->|"важнее"| R["итог: 5"]
```

Порядок объясняется просто: аргумент набран только что, файл написан давно.

## Файл в структуру

**TOML** — формат для настроек: пары «ключ = значение», секции в скобках, комментарии `#`. Его понимает крейт `toml`, а превращает в структуру `serde` ([ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)):

```toml
catalog = "data/catalog.json"
currency = "EUR"

[report]
limit = 50
```

```rust
use std::path::PathBuf;

use anyhow::{Context, Result};
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[serde(default)]
struct Config {
    catalog: PathBuf,
    currency: String,
    report: Report,
}

#[derive(Debug, Deserialize)]
#[serde(default)]
struct Report {
    limit: u32,
    color: bool,
}

impl Default for Config {
    fn default() -> Self {
        Self { catalog: "catalog.json".into(), currency: "USD".into(), report: Report::default() }
    }
}

impl Default for Report {
    fn default() -> Self {
        Self { limit: 20, color: true }
    }
}

fn load(path: &str) -> Result<Config> {
    let text = std::fs::read_to_string(path).with_context(|| format!("cannot read {path}"))?;
    toml::from_str(&text).with_context(|| format!("wrong configuration {path}"))
}

fn main() -> Result<()> {
    println!("{:#?}", load("shop.toml")?);
    Ok(())
}
```

```text
$ shop
Config {
    catalog: "data/catalog.json",
    currency: "EUR",
    report: Report {
        limit: 50,
        color: true,
    },
}
$ echo 'currency = 5' > shop.toml
$ shop
Error: wrong configuration shop.toml

Caused by:
    TOML parse error at line 1, column 12
      |
    1 | currency = 5
      |            ^
    invalid type: integer `5`, expected a string
```

- `#[serde(default)]` на структуре берёт недостающее из `Default`: `color` в файле нет, но он есть в результате.
- Вложенная структура — секция `[report]`.
- Ошибка называет строку, столбец и ожидаемый тип; контекст добавляет имя файла.

## Слои

Программа из обзора собирает одно значение из четырёх мест. Поля здесь — `Option`: «не указано» нужно отличать от «указано 20». Поэтому у опции clap **нет** `default_value`: с ним верхний лист был бы заполнен всегда.

- Отсутствие файла — не ошибка, а пустой лист.
- Файл есть, но сломан — ошибка: молча взять умолчания значило бы скрыть опечатку.
- Неверная переменная — тоже ошибка.

Для пары «аргумент и переменная» хватает `env` в clap ([модуль 02](../02-clap/overview.ru.md)).

## Когда использовать

**Подходит** файл: больше трёх устойчивых настроек, настройки проекта в репозитории, вложенные данные.

**Не подходит, лучше взять другое:**

- значение меняется от запуска к запуску → аргумент;
- секрет → переменная окружения или хранилище ОС, но не файл в репозитории;
- данные программы (каталог, история) → отдельный файл данных: пользователь не правит его руками.

| Формат | Комментарии | Подходит |
|---|---|---|
| TOML | есть | настройки, привычен в Rust |
| YAML | есть | глубокая вложенность; отступы и неявные типы подводят |
| JSON | нет | данные для программ |
| INI | есть | простейшие пары, стандарта нет |

## Попробуйте сами

<details>
<summary>Добавьте `default_value_t = 20` к опции `--limit`. Почему файл перестал действовать?</summary>


clap всегда отдаёт число, и до нижних слоёв очередь не доходит.


</details>

<details>
<summary>Напишите в файле `limt = 50`. Что произойдёт?</summary>


Ничего: неизвестный ключ пропущен. Как сделать его ошибкой — в [продвинутой теории](advanced.ru.md).


</details>

<details>
<summary>Запустите `SHOP_LIMIT= shop`. Что будет?</summary>


Переменная есть, но пустая: `"" is not a number`. Часто пустую считают отсутствующей — решите и опишите.


</details>

## Ошибки новичка

- ❌ Требовать файл для запуска → ✅ умолчания для всего.
- ❌ Искать `shop.toml` рядом с исполняемым файлом → ✅ текущая папка и каталог настроек ОС.
- ❌ Молча игнорировать сломанный файл → ✅ ошибка с местом.
- ❌ Читать переменные окружения по всему коду → ✅ собрать `Config` один раз в `main`.

## Итоги

- Настройки — слои; верхний — аргумент.
- `serde` и `Default` дают структуру из неполного файла.
- Отсутствующий файл — норма, сломанный — ошибка.

**Дальше:** отчёт читают и люди, и скрипты. Как угодить обоим — в [модуле 06](../06-output/overview.ru.md).

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [Rust: ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)

## Источники

- [toml](https://docs.rs/toml/latest/toml/)
- [serde: field default](https://serde.rs/attr-default.html)
- [clig.dev: Configuration](https://clig.dev/#configuration)
