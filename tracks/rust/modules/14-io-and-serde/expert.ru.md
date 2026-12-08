---
title: "14 · Ввод-вывод и serde: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 14-io-and-serde
part: 2
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-08
---

# 14 · Ввод-вывод и serde: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Проверка при разборе

`src/main.rs`:

```rust
use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, Serialize, Deserialize)]
#[serde(try_from = "String", into = "String")]
struct Email(String);

impl TryFrom<String> for Email {
    type Error = String;

    fn try_from(value: String) -> Result<Self, String> {
        if value.contains('@') {
            Ok(Email(value))
        } else {
            Err(format!("not an e-mail: {value}"))
        }
    }
}

impl From<Email> for String {
    fn from(email: Email) -> String {
        email.0
    }
}

fn main() {
    let good: Email = serde_json::from_str(r#""a@example.com""#).unwrap();
    println!("{}", serde_json::to_string(&good).unwrap());
    println!(
        "{}",
        serde_json::from_str::<Email>(r#""nope""#).unwrap_err()
    );
}
```

```console
$ cargo run -q
"a@example.com"
not an e-mail: nope
```

Значение типа `Email` нельзя получить из JSON, не пройдя проверку.

## Разбор без копирования

`src/main.rs`:

```rust
use serde::Deserialize;
use std::borrow::Cow;

#[derive(Debug, Deserialize)]
struct Fast<'a> {
    name: &'a str, // points into the input, no allocation
}

#[derive(Debug, Deserialize)]
struct Safe<'a> {
    #[serde(borrow)]
    name: Cow<'a, str>,
}

fn main() {
    println!(
        "{:?}",
        serde_json::from_str::<Fast>(r#"{"name": "Ann"}"#).map(|v| v.name)
    );

    let escaped = r#"{"name": "A\nB"}"#; // must be unescaped into new memory
    println!("{}", serde_json::from_str::<Fast>(escaped).unwrap_err());
    let safe: Safe = serde_json::from_str(escaped).unwrap();
    println!(
        "{:?} owned={}",
        safe.name,
        matches!(safe.name, Cow::Owned(_))
    );
}
```

```console
$ cargo run -q
Ok("Ann")
invalid type: string "A\nB", expected a borrowed string at line 1 column 15
"A\nB" owned=true
```

Заимствование возможно из `&str` и `&[u8]`, но не из `from_reader`: там нужны типы с владением (`DeserializeOwned`).

## flatten и крайние случаи

`src/main.rs`:

```rust
use serde::{Deserialize, Serialize};
use serde_json::Value;
use std::collections::BTreeMap;

#[derive(Debug, Serialize, Deserialize)]
struct Event {
    kind: String,
    #[serde(flatten)]
    rest: BTreeMap<String, Value>, // keeps fields this version does not know
}

fn main() -> serde_json::Result<()> {
    let event: Event = serde_json::from_str(r#"{"kind":"click","x":3,"y":4}"#)?;
    println!("{:?}", event.rest.keys().collect::<Vec<_>>());
    println!("{}", serde_json::to_string(&event)?);

    println!("{}", serde_json::to_string(&f64::NAN)?);
    println!("{}", serde_json::to_string(&u64::MAX)?);
    let stream = serde_json::Deserializer::from_str("1 2 3").into_iter::<u32>();
    println!("{:?}", stream.collect::<Result<Vec<_>, _>>()?);
    Ok(())
}
```

```console
$ cargo run -q
["x", "y"]
{"kind":"click","x":3,"y":4}
null
18446744073709551615
[1, 2, 3]
```

## Справочник по атрибутам

| Атрибут | Где | Действие |
|---|---|---|
| `rename`, `rename_all` | поле, тип | имя в данных |
| `alias` | поле, вариант | дополнительное имя при чтении |
| `default` | поле, тип | значение, если поля нет |
| `skip`, `skip_serializing`, `skip_deserializing` | поле | пропустить |
| `skip_serializing_if` | поле | пропустить по условию |
| `flatten` | поле | поднять поля на уровень выше |
| `deny_unknown_fields` | тип | ошибка на лишнее поле; не сочетается с `flatten` |
| `tag`, `content`, `untagged` | `enum` | представление варианта |
| `with`, `serialize_with`, `deserialize_with` | поле | своя функция |
| `try_from`, `from`, `into` | тип | через другой тип |
| `borrow` | поле | заимствовать из входа |
| `transparent` | тип с одним полем | как само поле |

Другие форматы дают отдельные крейты: `toml`, `csv`, `bincode` и прочие работают с теми же derive.

## Подвохи

- `BufWriter`, уничтоженный без `flush`, молча теряет ошибку записи.
- `File` не буферизован: каждый мелкий `write` — системный вызов.
- `lines()` убирает и `\n`, и `\r\n`, а ошибка может прийти на любой строке.
- `Path::exists` и последующее открытие — гонка; пробуйте открыть и обрабатывайте ошибку.
- Пути и аргументы не обязаны быть UTF-8: `to_str` возвращает `Option`.
- `untagged` пробует варианты по порядку, а ошибки малоинформативны.
- `from_reader` без буферизации медленный; часто быстрее прочитать всё и вызвать `from_slice`.
- Чтение недоверенного входа целиком не ограничено по памяти: используйте `take`.
- `fs::rename` не переносит файл между файловыми системами.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Почему сравнивать `kind()`, а не текст ошибки?</summary>

Текст зависит от системы.

→ [основы](basics.ru.md#файлы)

</details>

<details><summary>2. Зачем функция принимает `impl BufRead`?</summary>

Источник можно подменить, в том числе в тесте.

→ [основы](basics.ru.md#построчное-чтение)

</details>

<details><summary>3. Что с неизвестным полем по умолчанию?</summary>

Пропускается.

→ [основы](basics.ru.md#json-и-serde)

</details>

<details><summary>4. Чем `read` отличается от `read_exact`?</summary>

`read` может прочитать меньше.

→ [продвинутая](advanced.ru.md#read-write-seek)

</details>

<details><summary>5. Зачем `BufWriter`?</summary>

Меньше системных вызовов.

→ [продвинутая](advanced.ru.md#буферизация)

</details>

<details><summary>6. Что делает `push` с абсолютным путём?</summary>

Заменяет путь.

→ [продвинутая](advanced.ru.md#пути)

</details>

<details><summary>7. Является ли код возврата 3 ошибкой `Err`?</summary>

Нет.

→ [продвинутая](advanced.ru.md#дочерние-процессы)

</details>

<details><summary>8. Какое представление `enum` по умолчанию?</summary>

Внешне помеченное.

→ [продвинутая](advanced.ru.md#перечисления)

</details>

<details><summary>9. Как проверить значение при разборе?</summary>

`try_from`.

→ [эксперт](expert.ru.md#проверка-при-разборе)

</details>

<details><summary>10. Когда `&str` не разберётся?</summary>

Когда в строке есть экранирование.

→ [эксперт](expert.ru.md#разбор-без-копирования)

</details>

<details><summary>11. Во что сериализуется `NaN`?</summary>

В `null`.

→ [эксперт](expert.ru.md#flatten-и-крайние-случаи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
