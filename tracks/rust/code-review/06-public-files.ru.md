---
title: "06 · Раздача файлов"
lang: ru
track: rust
kind: code-review
doc: task
slug: 06-public-files
part: 2
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 06 · Раздача файлов 🟡

🌐 **Русский** · [English](06-public-files.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис отдаёт файлы из открытой папки; `name` приходит из URL. Требования:

- Читаются только файлы **внутри** `root`.
- Файл не больше 1 КиБ; больший — ошибка, и он не должен целиком попадать в память.
- Любая проблема — `Err`, без паники.

## Код

`public_files.rs`:

```rust
use std::fs;
use std::io;
use std::path::Path;

const LIMIT: usize = 1024;

pub fn read_public(root: &Path, name: &str) -> io::Result<String> {
    if name.starts_with("..") {
        return Err(io::Error::other("forbidden"));
    }
    let path = root.join(name);
    let content = fs::read(&path)?;
    if content.len() > LIMIT {
        return Err(io::Error::other("too large"));
    }
    Ok(String::from_utf8(content).unwrap())
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 3 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 8 · блокер · проверка не останавливает выход из папки**

`docs/../../secret.txt` не начинается с `..`. Разбирай путь на компоненты и принимай только `Component::Normal`, а после `canonicalize` проверь, что результат внутри `root` (символические ссылки).

**Комментарий к PR:** «Блокер: path traversal»

</details>

<details><summary>Проблема 2</summary>

**Строка 11 · блокер · абсолютный путь заменяет `root`**

`Path::join` с абсолютным аргументом отбрасывает левую часть: можно прочитать любой файл. Та же проверка компонентов это закрывает.

**Комментарий к PR:** «Блокер: `join` с абсолютным путём»

</details>

<details><summary>Проблема 3</summary>

**Строка 12 · важно · размер проверяется после чтения**

`fs::read` загрузит и гигабайтный файл целиком. Читай через `take(LIMIT + 1)`.

**Комментарий к PR:** «Ограничь чтение, а не проверяй после»

</details>

<details><summary>Проблема 4</summary>

**Строка 16 · блокер · `unwrap` на содержимом файла**

Любой не-UTF-8 файл вызывает panic по запросу извне. Верни ошибку через `map_err`.

**Комментарий к PR:** «Блокер: panic на бинарном файле»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 5.** Константа без пояснения в самом коде здесь не проблема: имя говорит, что это, а значение задано требованиями.

</details>

<details><summary>Замечания вне счёта</summary>

`io::Error::other` смешивает «запрещено», «слишком большой» и ошибки диска: HTTP-слою нужны разные коды. Между `canonicalize` и `open` файл можно подменить; для недоверенной папки нужны средства ОС.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/public_files.rs](code/src/fixed/public_files.rs), [code/tests/public_files.rs](code/tests/public_files.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test public_files
```

</details>

<details><summary>Связанные материалы</summary>

- [14 · Ввод-вывод и serde](../modules/14-io-and-serde/overview.ru.md)
- [15 · Веб-сервисы](../modules/15-web-services/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Path::join](https://doc.rust-lang.org/std/path/struct.Path.html#method.join)
- [Path::components](https://doc.rust-lang.org/std/path/struct.Path.html#method.components)
- [Read::take](https://doc.rust-lang.org/std/io/trait.Read.html#method.take)

</details>
