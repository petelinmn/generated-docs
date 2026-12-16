---
title: "05 · Экспорт в поток"
lang: ru
track: rust
kind: code-review
doc: task
slug: 05-export-lines
part: 2
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 05 · Экспорт в поток 🟡

🌐 **Русский** · [English](05-export-lines.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Записи выгружаются в поток, который даёт вызывающий (файл или сокет), обёрнутый в буфер. Требования:

- Каждая запись — строка `id,comment\n`; комментарий может содержать запятые и кавычки (правила CSV).
- Записываются все байты.
- **Любая** ошибка записи доходит до вызывающего: по `Ok` он удаляет исходные записи.
- Возвращается число записанных записей.

## Код

`export_lines.rs`:

```rust
use std::io::{BufWriter, Write};

pub fn export<W: Write>(out: W, records: &[(u32, String)]) -> std::io::Result<usize> {
    let mut writer = BufWriter::new(out);
    let mut count = 0;
    for (id, comment) in records {
        let line = format!("{id},{comment}\n");
        let _ = writer.write(line.as_bytes());
        count += 1;
    }
    Ok(count)
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 3 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · важно · комментарий не экранируется**

Запятая или перевод строки в комментарии создают лишние колонки и строки. Заключай такие значения в кавычки и удваивай внутренние (или возьми крейт `csv`).

**Комментарий к PR:** «CSV без экранирования ломает файл»

</details>

<details><summary>Проблема 2</summary>

**Строка 8 · блокер · ошибка записи выброшена**

`let _ =` глушит предупреждение `unused_must_use` и саму ошибку. Вызывающий получит `Ok` и удалит данные. Используй `?`.

**Комментарий к PR:** «Блокер: ошибка записи не должна теряться»

</details>

<details><summary>Проблема 3</summary>

**Строка 8 · блокер · `write` может записать только часть**

Контракт `Write::write` разрешает принять меньше байт, чем передано. Нужны `write_all` или `writeln!`.

**Комментарий к PR:** «Блокер: `write_all` вместо `write`»

</details>

<details><summary>Проблема 4</summary>

**Строка 11 · блокер · нет `flush` перед `Ok`**

Остаток буфера пишется при уничтожении `BufWriter`, и ошибки там игнорируются. Вызови `flush()?` до возврата.

**Комментарий к PR:** «Блокер: без `flush` сбой незаметен»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** Принимать `W` по значению не значит отбирать у вызывающего файл: `&mut W` тоже реализует `Write`, и его можно передать.

</details>

<details><summary>Замечания вне счёта</summary>

Для сокета или файла после `flush` данные ещё могут быть только в буферах ОС; если важна долговечность, вызывающему нужен `File::sync_all`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/export_lines.rs](code/src/fixed/export_lines.rs), [code/tests/export_lines.rs](code/tests/export_lines.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test export_lines
```

</details>

<details><summary>Связанные материалы</summary>

- [14 · Ввод-вывод и serde](../modules/14-io-and-serde/overview.ru.md)
- [05 · Обработка ошибок](../modules/05-error-handling/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Write::write](https://doc.rust-lang.org/std/io/trait.Write.html#tymethod.write)
- [BufWriter](https://doc.rust-lang.org/std/io/struct.BufWriter.html)

</details>
