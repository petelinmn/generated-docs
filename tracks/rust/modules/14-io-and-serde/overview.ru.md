---
title: "14 · Ввод-вывод и serde"
lang: ru
track: rust
kind: module
doc: overview
slug: 14-io-and-serde
part: 2
levels: [1, 2, 3, 4]
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-07
---

# 14 · Ввод-вывод и serde

🌐 **Русский** · [English](overview.en.md)

> Ввод-вывод в `std` построен на трейтах `Read`, `Write` и `BufRead`, а сериализацию в экосистеме делает крейт `serde`: типы описывают структуру данных, а формат подключается отдельно.

## Коротко

Файлы, потоки, пути, дочерние процессы и JSON проверены запуском на Rust 1.100.1, serde 1.0.229 и serde_json 1.0.157.

## Ключевые идеи

- Пишите функции от `impl Read` и `impl Write`, а не от путей.
- Для множества мелких операций нужен `BufReader` или `BufWriter`.
- Пути — это `Path`, а не строки.
- `#[derive(Serialize, Deserialize)]` описывает данные один раз для всех форматов.
- Разбор в типы проверяет структуру входа.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Прочитать небольшой файл целиком | `fs::read_to_string` |
| Обработать большой файл | `BufReader` и строки |
| Известная структура JSON | свои типы |
| Неизвестная структура | `serde_json::Value` |
| Запустить программу | `std::process::Command` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | файлы, строки, JSON |
| [2. Продвинутая теория](advanced.ru.md) | буферизация, пути, процессы, атрибуты serde |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 14-io-and-serde level 5` |
| 6. Тесты | пока не создан — `/learn rust 14-io-and-serde level 6` |

## Связанные материалы

- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [Файлы и потоки в C#](../../../csharp/modules/12b-files-and-streams/overview.ru.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.ru.md)
- [Ввод-вывод и кодирование в Go](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Файлы в Python](../../../python/modules/11-files-and-io/overview.ru.md)
- [Веб-сервисы на Rust](../15-web-services/overview.ru.md)
- [02 · Извлекатели и ответы (Rust web)](../../../rust-web/modules/02-extractors-and-responses/overview.ru.md)
- [07 · Сеть и ввод-вывод (Rust async)](../../../rust-async/modules/07-networking-and-io/overview.ru.md)
- [03 · Файлы и потоки (Rust CLI)](../../../rust-cli/modules/03-files-and-streams/overview.ru.md)
