---
title: "14 · Ввод-вывод и serde: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 14-io-and-serde
part: 2
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-24
---

# 14 · Ввод-вывод и serde: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Программа почти всегда читает данные снаружи: файлы, стандартный ввод, JSON от другой системы. Ошибки в [модуле 05](../05-error-handling/basics.ru.md) уже описаны как `Result`; здесь они приходят из операционной системы и из разбора текста. К концу модуля читатель умеет:

- читать и записывать файлы через `std::fs`;
- читать построчно из любого источника через `BufRead`;
- превращать JSON в структуры и обратно с `serde` и `serde_json`;
- читать ошибки разбора и работать с произвольным JSON через `Value`.

## Модель: переводчик между форматами

**Сериализация (serialization)** — превращение значения в текст или байты, **десериализация** — обратное. `serde` — переводчик с двумя сторонами: структуры данных реализуют `Serialize` и `Deserialize` (чаще всего через `#[derive]`), а формат (`serde_json` для JSON) знает, как писать и читать текст. Благодаря этому одна структура работает с разными форматами. Ввод-вывод описывают трейты `Read`, `Write` и `BufRead`: функция, принимающая `impl BufRead`, работает с файлом, сетью и байтами в тесте одинаково.

```mermaid
flowchart LR
  F["file / stdin / socket"] -->|"Read"| T["text"]
  T -->|"serde_json::from_str"| S["struct (Deserialize)"]
  S -->|"serde_json::to_string"| T2["text"]
  T2 -->|"Write"| F2["file / stdout"]
```

## Файлы

```rust
use std::fs;
use std::io;

fn main() -> io::Result<()> {
    fs::write("notes.txt", "alpha\nbeta\n")?;
    let text = fs::read_to_string("notes.txt")?;
    println!("{text:?}");
    println!("{} bytes", fs::metadata("notes.txt")?.len());
    fs::remove_file("notes.txt")?;

    let missing = fs::read_to_string("notes.txt").unwrap_err();
    println!("{:?}", missing.kind());
    Ok(())
}
```

```text
"alpha\nbeta\n"
11 bytes
NotFound
```

Ошибки возвращаются как `io::Result`. Сравнивайте `kind()`, а не текст: текст приходит от операционной системы.

## Построчное чтение

```rust
use std::io::{self, BufRead};

// Works with a file, stdin, a socket or a byte slice in a test.
fn total(reader: impl BufRead) -> io::Result<i64> {
    let mut sum = 0;
    for line in reader.lines() {
        let line = line?;
        sum += line.trim().parse::<i64>().unwrap_or(0);
    }
    Ok(sum)
}

fn main() -> io::Result<()> {
    println!("{}", total(&b"10\n20\nskip\n12\n"[..])?);
    Ok(())
}
```

```text
42
```

Из файла: `total(BufReader::new(File::open(path)?))`, из стандартного ввода: `total(std::io::stdin().lock())`.

## JSON и serde

```toml
[dependencies]
serde = { version = "1", features = ["derive"] }
serde_json = "1"
```

`src/main.rs`:

```rust
use serde::{Deserialize, Serialize};

#[derive(Debug, Serialize, Deserialize)]
struct User {
    id: u32,
    name: String,
    email: Option<String>,
}

fn main() -> serde_json::Result<()> {
    let user: User = serde_json::from_str(r#"{"id": 1, "name": "Ann", "extra": true}"#)?;
    println!("{user:?}");
    println!("{}", serde_json::to_string(&user)?);
    println!("{}", serde_json::to_string_pretty(&user)?);
    Ok(())
}
```

```console
$ cargo run -q
User { id: 1, name: "Ann", email: None }
{"id":1,"name":"Ann","email":null}
{
  "id": 1,
  "name": "Ann",
  "email": null
}
```

Неизвестное поле по умолчанию пропускается, отсутствующее `Option` становится `None`.

## Ошибки разбора

`src/main.rs`:

```rust
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[allow(dead_code)]
struct User {
    id: u32,
    name: String,
}

fn main() {
    for input in [
        r#"{"id": 1}"#,
        r#"{"id": "one", "name": "Ann"}"#,
        r#"{"id": -1, "name": "Ann"}"#,
        r#"{"id": 1, "name": "Ann",}"#,
    ] {
        let error = serde_json::from_str::<User>(input).unwrap_err();
        println!("{error}");
    }
}
```

```console
$ cargo run -q
missing field `name` at line 1 column 9
invalid type: string "one", expected u32 at line 1 column 12
invalid value: integer `-1`, expected u32 at line 1 column 9
trailing comma at line 1 column 25
```

## Value

`src/main.rs`:

```rust
use serde_json::{Value, json};

fn main() -> serde_json::Result<()> {
    let data: Value = serde_json::from_str(r#"{"tags": ["a", "b"], "n": 2}"#)?;
    println!("{} {}", data["tags"][0], data["missing"]["deeper"]);
    println!("{:?} {:?}", data["n"].as_u64(), data.get("zzz"));
    println!("{:?}", data.pointer("/tags/1").and_then(Value::as_str));

    let built = json!({ "ok": true, "count": data["tags"].as_array().map(Vec::len) });
    println!("{built}");
    Ok(())
}
```

```console
$ cargo run -q
"a" null
Some(2) None
Some("b")
{"count":2,"ok":true}
```

## Сценарий: загрузка файла настроек

Настройки лежат в JSON. Нужно подставить значения по умолчанию, переименовать поля под соглашение JSON, отвергнуть опечатки в ключах и вернуть единую ошибку для проблем с файлом и с форматом. Зависимости — как в разделе выше.

```rust
use serde::{Deserialize, Serialize};
use std::{fs, io};

#[derive(Debug, Serialize, Deserialize, PartialEq)]
#[serde(rename_all = "camelCase", deny_unknown_fields)]
struct Settings {
    server_name: String,
    #[serde(default = "default_port")]
    port: u16,
    #[serde(skip_serializing_if = "Option::is_none")]
    log_file: Option<String>,
    mode: Mode,
}

#[derive(Debug, Serialize, Deserialize, PartialEq)]
#[serde(rename_all = "lowercase")]
enum Mode {
    Dev,
    Prod,
}

fn default_port() -> u16 {
    8080
}

#[derive(Debug)]
#[allow(dead_code)]
enum LoadError {
    Io(io::Error),
    Json(serde_json::Error),
}

impl From<io::Error> for LoadError {
    fn from(e: io::Error) -> Self { LoadError::Io(e) }
}
impl From<serde_json::Error> for LoadError {
    fn from(e: serde_json::Error) -> Self { LoadError::Json(e) }
}

fn load(path: &str) -> Result<Settings, LoadError> {
    let text = fs::read_to_string(path)?;
    Ok(serde_json::from_str(&text)?)
}

fn main() -> Result<(), LoadError> {
    let path = "settings.json";
    fs::write(path, r#"{"serverName": "api", "mode": "dev"}"#)?;
    let settings = load(path)?;
    println!("{settings:?}");
    println!("{}", serde_json::to_string(&settings)?);

    fs::write(path, r#"{"serverName": "api", "mode": "test"}"#)?;
    println!("{:?}", load(path).unwrap_err());

    fs::write(path, r#"{"serverName": "api", "mode": "dev", "prot": 1}"#)?;
    println!("{:?}", load(path).unwrap_err());

    fs::remove_file(path)?;
    println!("{:?}", load(path).unwrap_err());
    Ok(())
}
```

```console
$ cargo run -q
Settings { server_name: "api", port: 8080, log_file: None, mode: Dev }
{"serverName":"api","port":8080,"mode":"dev"}
Json(Error("unknown variant `test`, expected `dev` or `prod`", line: 1, column: 36))
Json(Error("unknown field `prot`, expected one of `serverName`, `port`, `logFile`, `mode`", line: 1, column: 43))
Io(Os { code: 2, kind: NotFound, message: "No such file or directory" })
```

### Разбор

- `rename_all = "camelCase"` связывает поле `server_name` с ключом `serverName`; `rename_all = "lowercase"` для перечисления даёт значения `dev` и `prod`.
- Порта в файле нет, поэтому `default = "default_port"` подставляет `8080`. `skip_serializing_if` не пишет `logFile`, пока значение `None`: в выведенной строке этого поля нет.
- Неизвестный вариант `"test"` и опечатка `"prot"` отвергаются с понятным сообщением: второе работает благодаря `deny_unknown_fields` (без него опечатка молча игнорировалась бы).
- `LoadError` с двумя реализациями `From` позволяет оператору `?` работать и с `io::Error`, и с `serde_json::Error` ([модуль 05](../05-error-handling/basics.ru.md)). Отсутствующий файл даёт `Io(... NotFound ...)`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| маленький файл целиком | `fs::read_to_string` | чтение по строкам |
| большой файл или поток | `BufReader` + `lines()` | загрузка в память целиком |
| известная схема JSON | структура с `#[derive(Deserialize)]` | `Value` (нет проверки типов) |
| произвольный или неизвестный JSON | `serde_json::Value` | структура с десятками `Option` |
| конфигурация с настройками по умолчанию | `#[serde(default)]` + `deny_unknown_fields` | ручной разбор ключей |

Сравнение с аналогами: Аналоги: [System.Text.Json в C#](../../../csharp/modules/12c-system-text-json/overview.ru.md), [`encoding/json` в Go](../../../golang/modules/11-io-and-encoding/overview.ru.md) и `json` в [Python](../../../python/modules/11-files-and-io/overview.ru.md). Главное отличие `serde`: разбор в тип проверяется при компиляции и во время выполнения, а код сериализации порождается на этапе компиляции без рефлексии. Файлы в C# — в [материале о потоках](../../../csharp/modules/12b-files-and-streams/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что случится в сценарии, если убрать `deny_unknown_fields`, а в файле будет ключ `prot`?
2. Как не записывать `port` в JSON, если он равен значению по умолчанию?
3. Почему функция `total(reader: impl BufRead)` удобнее, чем `total(path: &str)`?

<details>
<summary>Ответы</summary>

1. Ключ будет молча проигнорирован, а `port` получит значение по умолчанию `8080`: опечатка не будет замечена.
2. Добавить к полю `#[serde(skip_serializing_if = "is_default_port")]` и функцию `fn is_default_port(p: &u16) -> bool { *p == 8080 }`. Сейчас у порта такого атрибута нет, поэтому `"port":8080` присутствует в выводе.
3. Её можно проверить на байтах в тесте и использовать для файла, сети и `stdin` без изменений.

</details>

## Итоги

- `fs::read_to_string`/`fs::write` покрывают простые случаи; ошибки сравнивают по `kind()`.
- `BufRead::lines()` читает построчно; функция с `impl BufRead` работает с любым источником.
- `#[derive(Serialize, Deserialize)]` и `serde_json` превращают JSON в структуры и обратно; недостающий `Option` становится `None`.
- Атрибуты `rename_all`, `default`, `skip_serializing_if`, `deny_unknown_fields` настраивают формат без ручного кода.
- Для неизвестной структуры JSON есть `Value`; ошибки разбора содержат строку и столбец.

**Дальше:** как собрать из этих кусков сетевой сервис — маршруты, состояние и обработчики — в [модуле 15](../15-web-services/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [Файлы и потоки в C#](../../../csharp/modules/12b-files-and-streams/overview.ru.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.ru.md)
- [Ввод-вывод и кодирование в Go](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Файлы в Python](../../../python/modules/11-files-and-io/overview.ru.md)

## Источники

- [std::io](https://doc.rust-lang.org/std/io/)
- [std::fs](https://doc.rust-lang.org/std/fs/)
- [std::process::Command](https://doc.rust-lang.org/std/process/struct.Command.html)
- [Serde: attributes](https://serde.rs/attributes.html)
- [Serde: enum representations](https://serde.rs/enum-representations.html)
- [serde_json](https://docs.rs/serde_json/latest/serde_json/)
