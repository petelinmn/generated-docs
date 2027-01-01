---
title: "03 · Файлы и потоки: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 03-files-and-streams
part: 1
tags: [rust, cli, files, streams, io]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 03 · Файлы и потоки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Байты вместо строк

`String` обязана быть в UTF-8, файл — нет. Фильтр, который пропускает данные насквозь, работает с байтами и ничего не портит:

```rust
use std::io::{self, BufRead, Write};

fn main() -> io::Result<()> {
    let mut input = io::stdin().lock();
    let mut out = io::stdout().lock();
    let mut line = Vec::new();
    while input.read_until(b'\n', &mut line)? > 0 {
        if line.windows(3).any(|part| part == b"tea") {
            out.write_all(&line)?;
        }
        line.clear();
    }
    Ok(())
}
```

```text
$ printf 'tea \xe9\ncup\n' > old.txt
$ shop < old.txt | od -c | head -n 1
0000000   t   e   a     351  \n
```

Байт `\351` прошёл без изменений. Когда нужен именно текст:

```rust
use std::{fs, io};

fn main() -> io::Result<()> {
    let bytes = fs::read("old.txt")?;
    println!("{:?}", fs::read_to_string("old.txt").map_err(|e| e.kind()));
    println!("{:?}", String::from_utf8_lossy(&bytes));

    let text = fs::read_to_string("windows.csv")?;
    println!("{:?}", text.lines().next());
    println!("{:?}", text.trim_start_matches('\u{feff}').lines().next());
    Ok(())
}
```

```text
$ printf 'caf\xe9\n' > old.txt; printf '\xef\xbb\xbfname,price\r\ntea,250\r\n' > windows.csv
$ shop
Err(InvalidData)
"caf�\n"
Some("\u{feff}name,price")
Some("name,price")
```

- Неверный UTF-8 — ошибка `InvalidData`; `from_utf8_lossy` заменяет битое знаком `�` — годится для показа, но не для записи обратно.
- `lines()` убирает и `\n`, и `\r\n`.
- Метка BOM из Windows остаётся частью первого поля: заголовок `name` «не находится». Другие кодировки переводит крейт `encoding_rs`.

## Чтение с конца: seek

```rust
use std::{
    fs::File,
    io::{self, Read, Seek, SeekFrom},
};

fn tail(file: &mut File, lines: usize) -> io::Result<Vec<u8>> {
    let mut position = file.seek(SeekFrom::End(0))?;
    let mut found = Vec::new();
    let mut block = [0u8; 4096];

    while position > 0 && found.iter().filter(|b| **b == b'\n').count() <= lines {
        let size = position.min(block.len() as u64) as usize;
        position -= size as u64;
        file.seek(SeekFrom::Start(position))?;
        file.read_exact(&mut block[..size])?;
        found.splice(0..0, block[..size].iter().copied());
    }

    let starts: Vec<usize> = std::iter::once(0)
        .chain(found.iter().enumerate().filter(|(_, b)| **b == b'\n').map(|(i, _)| i + 1))
        .filter(|start| *start < found.len())
        .collect();
    let from = starts.len().saturating_sub(lines);
    Ok(found[starts.get(from).copied().unwrap_or(0)..].to_vec())
}

fn main() -> io::Result<()> {
    let text = tail(&mut File::open("big.txt")?, 2)?;
    print!("{}", String::from_utf8_lossy(&text));
    Ok(())
}
```

```text
$ seq 1 1000000 > big.txt
$ shop
999999
1000000
```

Последние строки файла найдены чтением одного блока. С трубой так нельзя: `seek` у неё нет, поэтому `tail` в конвейере читает всё.

## Отображение в память

```rust
use std::{fs::File, io, time::Instant};

fn main() -> io::Result<()> {
    let file = File::open("big.txt")?;
    // SAFETY: nobody changes the file while the program runs.
    let map = unsafe { memmap2::Mmap::map(&file)? };
    let start = Instant::now();
    let lines = memchr::memchr_iter(b'\n', &map).count();
    eprintln!("{:?}", start.elapsed());
    println!("{lines} lines");
    Ok(())
}
```

```text
$ seq 1 1000000 > big.txt
$ shop 2> /dev/null
1000000 lines
```

Файл выглядит как срез `&[u8]`, страницы подгружаются при обращении. `unsafe` здесь по делу: если другой процесс укоротит файл, программа получит сигнал `SIGBUS`, а изменение содержимого нарушит правила ссылок. Для одного прохода подряд `BufReader` обычно не хуже; выигрыш — в произвольном доступе.

## Справочник: какой тип взять

| Нужно | Инструмент |
|---|---|
| только часть потока | `reader.take(n)` |
| сцепить потоки | `a.chain(b)` |
| скопировать поток | `io::copy`: на Linux умеет передавать данные внутри ядра |
| читать и одновременно сохранять копию | свой `Read`, который пишет в оба места |
| поток из памяти в тестах | `&[u8]` как `Read`, `Cursor`, `Vec<u8>` как `Write` |
| открыть только новый файл | `File::options().write(true).create_new(true)` |
| дописывать | `append(true)`: позиция всегда в конце |
| узнать, терминал ли это | `IsTerminal` |

## Подвохи

```rust
use std::{
    fs::File,
    io::{BufWriter, Write},
};

fn main() -> std::io::Result<()> {
    let mut lost = BufWriter::new(File::create("/dev/full")?);
    writeln!(lost, "report")?;
    drop(lost); // the error of the last write is ignored here
    println!("everything is fine?");

    let mut checked = BufWriter::new(File::create("/dev/full")?);
    writeln!(checked, "report")?;
    println!("{:?}", checked.flush().map_err(|e| e.kind()));
    drop(checked.into_parts());
    Ok(())
}
```

```text
$ shop
everything is fine?
Err(StorageFull)
```

`/dev/full` изображает полный диск. Без `flush` ошибка исчезла, и программа сообщила об успехе.

- `read` вправе вернуть меньше, чем просили, — это не конец файла; конец — только 0. Нужны все байты — `read_exact` или `read_to_end`.
- Файл при уничтожении закрывается, но данные могут ещё быть в памяти ядра: гарантию даёт `sync_all`.
- `stdin().lines()` и отдельный `BufReader` над stdin вместе теряют данные: у каждого свой буфер.
- Порядок `read_dir` не определён: сортируйте.

## Вопросы с собеседований

<details>
<summary>Зачем `BufReader`, если есть `Read`?</summary>


Каждый `read` файла — системный вызов. Буфер делает один вызов на тысячи байтов и умеет искать конец строки.


</details>

<details>
<summary>Как обработать файл больше памяти?</summary>


Построчно или блоками, храня только итоги; сортировку — внешнюю, частями.


</details>

<details>
<summary>Как заменить файл безопасно?</summary>


Временный файл в той же папке, `sync_all`, переименование.


</details>

<details>
<summary>Почему переименование между дисками не работает?</summary>


Это перестановка записи в одной файловой системе; между системами нужны копирование и удаление, а они не атомарны.


</details>

<details>
<summary>Что вернёт `read` в конце файла?</summary>


`Ok(0)`.


</details>

<details>
<summary>Чем `lines()` хуже `read_line`?</summary>


Создаёт новую строку каждый раз; на миллионах строк это заметно.


</details>

<details>
<summary>Почему опасно отображать файл в память?</summary>


Файл могут изменить или укоротить: неопределённое поведение или `SIGBUS`.


</details>

<details>
<summary>Как тестировать функцию, которая читает файл?</summary>


Принимать `impl BufRead`, в тесте передать `&b"…"[..]`.


</details>

<details>
<summary>Чем `exists()` плох перед созданием?</summary>


Гонка: другой процесс создаст файл после проверки. `create_new` проверяет и создаёт одним действием.


</details>

<details>
<summary>Что такое совещательная блокировка?</summary>


ОС не мешает писать тем, кто блокировку не спрашивает; защита действует по договорённости.


</details>

## Чек-лист code review

- Размер входа не ограничен — чтение потоковое.
- Есть `flush` и проверка его ошибки.
- Замена файла — через переименование, права сохранены.
- Нет `exists` перед действием.
- Битый UTF-8 не роняет программу без объяснения.
- Ошибки обхода показаны, код возврата их отражает.
- Функции принимают `Read`/`BufRead`/`Write`, а не пути.

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [Rust: ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)

## Источники

- [std: Read](https://doc.rust-lang.org/std/io/trait.Read.html)
- [std: Seek](https://doc.rust-lang.org/std/io/trait.Seek.html)
- [memmap2: Mmap](https://docs.rs/memmap2/latest/memmap2/struct.Mmap.html)
