---
title: "05 · Конфигурация: продвинутая теория"
lang: ru
track: rust-cli
kind: module
doc: advanced
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# 05 · Конфигурация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Где лежит файл

```rust
use directories::ProjectDirs;

fn main() {
    let dirs = ProjectDirs::from("com", "Example", "shop").expect("no home folder");
    println!("config: {}", dirs.config_dir().display());
    println!("data:   {}", dirs.data_dir().display());
    println!("cache:  {}", dirs.cache_dir().display());
    println!("state:  {:?}", dirs.state_dir());
}
```

```text
$ shop
config: /home/ann/.config/shop
data:   /home/ann/.local/share/shop
cache:  /home/ann/.cache/shop
state:  Some("/home/ann/.local/state/shop")
$ XDG_CONFIG_HOME=/tmp/conf shop | head -n 1
config: /tmp/conf/shop
```

| | Linux | macOS | Windows |
|---|---|---|---|
| настройки | `$XDG_CONFIG_HOME` или `~/.config` | `~/Library/Application Support` | `%APPDATA%` (Roaming) |
| данные | `~/.local/share` | `~/Library/Application Support` | `%APPDATA%` |
| кэш | `~/.cache` | `~/Library/Caches` | `%LOCALAPPDATA%` |

Кэш можно удалить без потерь — не кладите туда данные. Многие утилиты на macOS всё же используют `~/.config`; главное — написать путь в справке и дать опцию `--config`.

Настройки проекта ищут вверх от текущей папки, как это делают git и cargo:

```rust
use std::{env, path::PathBuf};

fn find() -> Option<PathBuf> {
    let current = env::current_dir().ok()?;
    current.ancestors().map(|folder| folder.join("shop.toml")).find(|path| path.is_file())
}

fn main() {
    match find() {
        Some(path) => println!("{}", path.display()),
        None => println!("no shop.toml here or above"),
    }
}
```

```text
$ mkdir -p a/b/c; touch a/shop.toml
$ shop
no shop.toml here or above
$ cd a/b/c; shop
/home/ann/shop/a/shop.toml
```

Такой файл мог прийти с чужим репозиторием. Не разрешайте ему запускать команды без явного согласия пользователя.

## Строгая проверка

```rust
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[serde(deny_unknown_fields, rename_all = "kebab-case")]
#[allow(dead_code)]
struct Config {
    #[serde(default = "twenty")]
    row_limit: u32,
    #[serde(default)]
    mode: Mode,
}

#[derive(Debug, Default, Deserialize)]
#[serde(rename_all = "lowercase")]
enum Mode {
    #[default]
    Table,
    Json,
}

fn twenty() -> u32 {
    20
}

fn main() {
    for text in ["row-limit = 5", "mode = \"json\"", "row-limt = 5", "mode = \"xml\""] {
        match toml::from_str::<Config>(text) {
            Ok(config) => println!("{config:?}"),
            Err(error) => print!("{error}"),
        }
    }
}
```

```text
$ shop
Config { row_limit: 5, mode: Table }
Config { row_limit: 20, mode: Json }
TOML parse error at line 1, column 1
  |
1 | row-limt = 5
  | ^^^^^^^^
unknown field `row-limt`, expected `row-limit` or `mode`
TOML parse error at line 1, column 8
  |
1 | mode = "xml"
  |        ^^^^^
unknown variant `xml`, expected `table` or `json`
```

`deny_unknown_fields` ловит опечатки и подсказывает имена. Обратная сторона: старая версия программы откажется от файла с новыми ключами. Компромисс — предупреждение о неизвестных ключах (крейт `serde_ignored`).

## Слияние файлов

```rust
use serde::Deserialize;

#[derive(Debug, Default, Deserialize)]
struct Partial {
    currency: Option<String>,
    limit: Option<u32>,
    tags: Option<Vec<String>>,
}

impl Partial {
    /// Values of `self` win over values of `lower`.
    fn or(self, lower: Self) -> Self {
        Self {
            currency: self.currency.or(lower.currency),
            limit: self.limit.or(lower.limit),
            tags: self.tags.or(lower.tags),
        }
    }
}

fn main() -> Result<(), toml::de::Error> {
    let user: Partial = toml::from_str("currency = 'EUR'\ntags = ['new']")?;
    let project: Partial = toml::from_str("limit = 5\ntags = ['sale']")?;
    println!("{:?}", project.or(user));
    Ok(())
}
```

```text
$ shop
Partial { currency: Some("EUR"), limit: Some(5), tags: Some(["sale"]) }
```

Списки здесь заменяются целиком, не складываются. Это нужно решить и описать: «заменить» предсказуемо, «добавить» требует способа убрать значение.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `#[serde(default)]` на `u32` без функции | умолчание 0 | `default = "twenty"` или `Default` структуры |
| путь из файла считается от текущей папки | зависит от места запуска | от папки самого файла |
| `~` в значении | не раскрывается | раскрыть самому или отказать |
| непонятно, откуда взялось значение | часы поиска | команда `config show` с источником ([упражнение 3](exercises.ru.md)) |

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [Rust: ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)

## Источники

- [directories: ProjectDirs](https://docs.rs/directories/latest/directories/struct.ProjectDirs.html)
- [XDG Base Directory Specification](https://specifications.freedesktop.org/basedir-spec/latest/)
- [serde: container attributes](https://serde.rs/container-attrs.html)
