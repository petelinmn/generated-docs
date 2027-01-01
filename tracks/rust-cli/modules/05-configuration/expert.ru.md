---
title: "05 · Конфигурация: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# 05 · Конфигурация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## figment: слои готовым крейтом

```rust
use figment::{
    Figment,
    providers::{Env, Format, Serialized, Toml},
};
use serde::{Deserialize, Serialize};

#[derive(Debug, Serialize, Deserialize)]
struct Config {
    currency: String,
    report: Report,
}

#[derive(Debug, Serialize, Deserialize)]
struct Report {
    limit: u32,
}

fn main() {
    let defaults = Config { currency: "USD".into(), report: Report { limit: 20 } };
    let figment = Figment::from(Serialized::defaults(defaults))
        .merge(Toml::file("shop.toml"))
        .merge(Env::prefixed("SHOP_").split("__"));

    match figment.extract::<Config>() {
        Ok(config) => {
            println!("{config:?}");
            let source = figment.find_metadata("report.limit").map(|m| m.name.to_string());
            println!("limit from: {}", source.unwrap_or_default());
        }
        Err(error) => eprintln!("shop: {error}"),
    }
}
```

```text
$ printf 'currency = "EUR"\n[report]\nlimit = 50\n' > shop.toml
$ shop
Config { currency: "EUR", report: Report { limit: 50 } }
limit from: TOML file
$ SHOP_REPORT__LIMIT=7 shop
Config { currency: "EUR", report: Report { limit: 7 } }
limit from: `SHOP_` environment variable(s)
$ SHOP_REPORT__LIMIT=many shop
shop: invalid type: found string "many", expected u32 for key "report" > "limit"
  from `SHOP_` environment variable(s) (profile "default", key "REPORT.LIMIT")
```

Слои описаны списком, вложенность в переменных задаёт `__`, а каждое значение помнит источник — и в `find_metadata`, и в тексте ошибки. Похожий крейт — `config`. Для трёх настроек хватает `Option::or` без зависимостей.

| | вручную | figment | config |
|---|---|---|---|
| Зависимости | `toml` | больше | больше |
| Источник значения | пишете сами | есть | в ошибках |
| Вложенные переменные | вручную | `split("__")` | `separator("__")` |

## Правка файла с сохранением комментариев

Команда `shop config set limit 70` не должна стирать то, что написал человек. `toml::to_string` комментарии потеряет, `toml_edit` — нет:

```rust
use std::fs;

use anyhow::{Context, Result};
use toml_edit::{DocumentMut, value};

fn main() -> Result<()> {
    let mut document: DocumentMut = fs::read_to_string("shop.toml")?.parse().context("shop.toml")?;
    document["report"]["limit"] = value(70);
    fs::write("shop.toml", document.to_string())?;
    Ok(())
}
```

```text
$ printf '# Prices are in this currency\ncurrency = "EUR"   # not USD!\n\n[report]\nlimit = 50\n' > shop.toml
$ shop; cat shop.toml
# Prices are in this currency
currency = "EUR"   # not USD!

[report]
limit = 70
```

## Секреты

```rust
use secrecy::{ExposeSecret, SecretString};
use serde::Deserialize;

#[derive(Debug, Deserialize)]
struct Config {
    user: String,
    token: SecretString,
}

fn main() -> Result<(), toml::de::Error> {
    let config: Config = toml::from_str("user = 'ann'\ntoken = 'abc-123'")?;
    println!("{config:?}");
    println!("{} {}", config.user, config.token.expose_secret().len());
    Ok(())
}
```

```text
$ shop
Config { user: "ann", token: SecretBox<str>([REDACTED]) }
ann 7
```

`SecretString` (крейт `secrecy`, возможность `serde`) не печатается через `Debug` и стирает память при освобождении. Порядок предпочтения: хранилище ОС (крейт `keyring`) → файл с правами 600 → переменная окружения. Аргумент для секрета не годится: его видно в `ps` и в истории оболочки.

## Версии формата

```rust
use anyhow::{Result, bail};
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[allow(dead_code)]
struct Config {
    limit: u32,
}

fn load(text: &str) -> Result<Config> {
    let mut table: toml::Table = text.parse()?;
    let version = table.get("version").and_then(toml::Value::as_integer).unwrap_or(1);
    match version {
        1 => {
            if let Some(old) = table.remove("rows") {
                eprintln!("warning: `rows` is now called `limit`");
                table.insert("limit".into(), old);
            }
        }
        2 => {}
        other => bail!("configuration version {other} is newer than this program"),
    }
    Ok(table.try_into()?)
}

fn main() {
    for text in ["rows = 5", "version = 2\nlimit = 7", "version = 3"] {
        println!("{:?}", load(text).map_err(|e| e.to_string()));
    }
}
```

```text
$ shop
warning: `rows` is now called `limit`
Ok(Config { limit: 5 })
Ok(Config { limit: 7 })
Err("configuration version 3 is newer than this program")
```

Сначала файл читается как таблица, старые ключи переводятся в новые, потом проверяется структура. Для простого переименования хватает `#[serde(alias = "rows")]`.

## Справочник serde для настроек

| Атрибут | Действие |
|---|---|
| `default`, `default = "f"` | недостающее поле |
| `rename_all = "kebab-case"` | вид ключей |
| `alias = "old"` | второе имя |
| `deny_unknown_fields` | запрет лишнего; не сочетается с `flatten` |
| `with = "humantime_serde"` | длительности вида `30s` |
| `try_from = "Raw"` | проверка связей между полями |
| `skip` | поле только для программы |

## Подвохи

- В TOML всё после `[report]` принадлежит секции: общий ключ, дописанный в конец файла, окажется внутри неё.
- Переменные окружения — строки: «false» не равно `false`, пока не разобрано ([упражнение 2](exercises.ru.md)).
- `env::set_var` в edition 2024 — `unsafe`: менять окружение при нескольких потоках опасно. Тестируйте функцию, которая принимает значения, а не само окружение.
- Числа с ведущим нулём в TOML запрещены, даты — отдельный тип.

## Вопросы с собеседований

<details>
<summary>Какой порядок источников и почему?</summary>


Аргумент, переменная, файл проекта, файл пользователя, умолчание: от самого близкого к запуску к самому общему.


</details>

<details>
<summary>Почему поля в clap делают `Option`, а умолчание задают отдельно?</summary>


Иначе не отличить «не указано» от «указано умолчание», и файл никогда не сработает.


</details>

<details>
<summary>Файла нет — это ошибка?</summary>


Если путь не указан — нет; если задан через `--config` — да.


</details>

<details>
<summary>Где хранить настройки на Linux?</summary>


В `$XDG_CONFIG_HOME/<программа>`, по умолчанию `~/.config/<программа>`.


</details>

<details>
<summary>Чем опасен `deny_unknown_fields`?</summary>


Ломает совместимость вперёд: старая программа не прочтёт файл новой.


</details>

<details>
<summary>Как изменить файл и не потерять комментарии?</summary>


`toml_edit`.


</details>

<details>
<summary>Почему секрет не передают аргументом?</summary>


Он виден в списке процессов и истории команд.


</details>

<details>
<summary>Как тестировать код, который читает окружение?</summary>


Передавать функцию или словарь вместо `env::var`; либо запускать процесс с нужным окружением.


</details>

<details>
<summary>Как обнаружить, откуда взялось значение?</summary>


Хранить источник вместе со значением, показать командой `config show`.


</details>

<details>
<summary>Как переименовать ключ?</summary>


`alias` или перевод версии с предупреждением.


</details>

## Чек-лист code review

- Программа работает без файла.
- Порядок слоёв описан и проверен тестом.
- Опечатка в ключе видна.
- Ошибка называет файл и строку.
- Секреты не печатаются и не попадают в файл проекта.
- Относительные пути считаются от файла.
- `Config` собирается в одном месте.

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [Rust: ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)

## Источники

- [figment](https://docs.rs/figment/latest/figment/)
- [toml_edit](https://docs.rs/toml_edit/latest/toml_edit/)
- [secrecy](https://docs.rs/secrecy/latest/secrecy/)
- [std: env::set_var](https://doc.rust-lang.org/std/env/fn.set_var.html)
