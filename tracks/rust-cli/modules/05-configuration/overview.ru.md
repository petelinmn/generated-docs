---
title: "05 · Конфигурация"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 05-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# 05 · Конфигурация

🌐 **Русский** · [English](overview.en.md)

> Настройки складываются слоями: умолчания, файл, окружение, аргументы. Чем ближе к команде, тем важнее.

## Коротко

Модуль о том, что не хочется писать в каждой команде: файл конфигурации, переменные окружения, приоритеты и место файла в разных ОС.

## Ключевые идеи

- Файл TOML читается в структуру через `serde`.
- Без файла программа работает: у всего есть значение по умолчанию.
- Порядок: аргумент → переменная → файл → умолчание.
- Место файла выбирает ОС: крейт `directories`.
- Опечатка в ключе должна быть ошибкой, а не тишиной.

## Минимальный пример

```rust
use std::{env, fs, io::ErrorKind};

use anyhow::{Context, Result};
use clap::Parser;
use serde::Deserialize;

#[derive(Parser)]
struct Cli {
    /// Rows in the report
    #[arg(long)]
    limit: Option<u32>,
}

#[derive(Deserialize, Default)]
struct FileConfig {
    limit: Option<u32>,
}

fn from_file(path: &str) -> Result<FileConfig> {
    match fs::read_to_string(path) {
        Ok(text) => toml::from_str(&text).with_context(|| format!("wrong configuration {path}")),
        Err(error) if error.kind() == ErrorKind::NotFound => Ok(FileConfig::default()),
        Err(error) => Err(error).with_context(|| format!("cannot read {path}")),
    }
}

fn from_env(name: &str) -> Result<Option<u32>> {
    let Ok(text) = env::var(name) else { return Ok(None) };
    text.parse().map(Some).with_context(|| format!("{name}={text:?} is not a number"))
}

fn main() -> Result<()> {
    let cli = Cli::parse();
    let limit = cli
        .limit
        .or(from_env("SHOP_LIMIT")?)
        .or(from_file("shop.toml")?.limit)
        .unwrap_or(20);
    println!("limit {limit}");
    Ok(())
}
```

```text
$ shop
limit 20
$ echo 'limit = 50' > shop.toml; shop
limit 50
$ SHOP_LIMIT=70 shop
limit 70
$ SHOP_LIMIT=70 shop --limit 5
limit 5
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| меняется каждый раз | аргумент |
| своё у пользователя или проекта | файл |
| CI, контейнер, секрет | переменная окружения |
| никто не меняет | константа |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | файл TOML, значения по умолчанию, порядок слоёв |
| [2. Продвинутая теория](advanced.ru.md) | каталоги ОС, строгая проверка, слияние, команда config |
| [3. Экспертная теория](expert.ru.md) | figment, правка файла с комментариями, секреты, версии, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 05-configuration level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 05-configuration level 6` |

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [Rust: ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
