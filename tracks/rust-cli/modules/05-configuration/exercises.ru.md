---
title: "Упражнения: 05 · Конфигурация"
lang: ru
track: rust-cli
kind: module
doc: exercises
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Конфигурация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Настройки сервера

**Задача:** прочитайте `host` и `port` с умолчаниями; порт 99999 должен быть ошибкой.

<details>
<summary>Подсказка</summary>


Тип `u16` проверит диапазон сам.


</details>

<details>
<summary>Решение</summary>


```rust
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[serde(default)]
#[allow(dead_code)]
struct Server {
    host: String,
    port: u16,
}

impl Default for Server {
    fn default() -> Self {
        Self { host: "localhost".into(), port: 8080 }
    }
}

fn main() {
    println!("{:?}", toml::from_str::<Server>("port = 9000").unwrap());
    println!("{}", toml::from_str::<Server>("port = 99999").unwrap_err().message());
}
```

```text
$ shop
Server { host: "localhost", port: 9000 }
invalid value: integer `99999`, expected u16
```


</details>

## 2. Имена и логические значения

**Задача:** переведите ключ `report.row-limit` в имя переменной и разберите логическое значение из строки.

<details>
<summary>Подсказка</summary>


`__` — граница вложенности, `_` — замена дефиса.


</details>

<details>
<summary>Решение</summary>


```rust
fn env_key(path: &str) -> String {
    format!("SHOP_{}", path.replace('.', "__").replace('-', "_").to_uppercase())
}

fn parse_bool(text: &str) -> Result<bool, String> {
    match text.to_ascii_lowercase().as_str() {
        "1" | "true" | "yes" | "on" => Ok(true),
        "0" | "false" | "no" | "off" | "" => Ok(false),
        other => Err(format!("expected true or false, got {other:?}")),
    }
}

fn main() {
    println!("{}", env_key("report.row-limit"));
    println!("{:?} {:?} {:?}", parse_bool("Yes"), parse_bool("0"), parse_bool("maybe"));
}
```

```text
$ shop
SHOP_REPORT__ROW_LIMIT
Ok(true) Ok(false) Err("expected true or false, got \"maybe\"")
```


</details>

## 3. config show

**Задача:** покажите каждую настройку вместе с источником.

<details>
<summary>Подсказка</summary>


Проверяйте слои по порядку и запоминайте имя того, который ответил.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{env, fs};

fn main() -> anyhow::Result<()> {
    let file: toml::Table = fs::read_to_string("shop.toml").unwrap_or_default().parse()?;
    for (key, default) in [("limit", "20"), ("currency", "USD")] {
        let name = format!("SHOP_{}", key.to_uppercase());
        let (value, source) = if let Ok(value) = env::var(&name) {
            (value, name)
        } else if let Some(value) = file.get(key) {
            (value.to_string(), "shop.toml".to_string())
        } else {
            (default.to_string(), "default".to_string())
        };
        println!("{key} = {value}\t({source})");
    }
    Ok(())
}
```

```text
$ echo 'currency = "EUR"' > shop.toml
$ SHOP_LIMIT=5 shop
limit = 5	(SHOP_LIMIT)
currency = "EUR"	(shop.toml)
```


</details>

## 4. config init

**Задача:** создайте файл с закомментированными умолчаниями, но не трогайте существующий.

<details>
<summary>Подсказка</summary>


`create_new(true)` и `ErrorKind::AlreadyExists`.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{
    fs,
    io::{self, ErrorKind, Write},
    path::Path,
};

const TEMPLATE: &str = "# Rows in the report\n#limit = 20\n\n# Currency of prices\n#currency = \"USD\"\n";

fn init(path: &Path) -> io::Result<()> {
    if let Some(folder) = path.parent() {
        fs::create_dir_all(folder)?;
    }
    fs::File::options().write(true).create_new(true).open(path)?.write_all(TEMPLATE.as_bytes())
}

fn main() {
    match init(Path::new("config/shop.toml")) {
        Ok(()) => println!("created config/shop.toml"),
        Err(error) if error.kind() == ErrorKind::AlreadyExists => println!("already exists, not changed"),
        Err(error) => eprintln!("shop: {error}"),
    }
}
```

```text
$ shop
created config/shop.toml
$ shop
already exists, not changed
$ head -n 2 config/shop.toml
# Rows in the report
#limit = 20
```


</details>
