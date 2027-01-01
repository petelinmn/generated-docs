---
title: "03 · Файлы и потоки: продвинутая теория"
lang: ru
track: rust-cli
kind: module
doc: advanced
slug: 03-files-and-streams
part: 1
tags: [rust, cli, files, streams, io]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 03 · Файлы и потоки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Большие объёмы

```rust
use std::{
    fs::File,
    io::{self, BufRead, BufReader},
};

fn peak_kb() -> u64 {
    let status = std::fs::read_to_string("/proc/self/status").unwrap();
    let line = status.lines().find(|l| l.starts_with("VmHWM")).unwrap();
    line.split_whitespace().nth(1).unwrap().parse().unwrap()
}

fn main() -> io::Result<()> {
    let whole = std::env::args().nth(1).as_deref() == Some("whole");
    let mut sum = 0u64;
    if whole {
        for line in std::fs::read_to_string("big.csv")?.lines() {
            sum += line.len() as u64;
        }
    } else {
        let mut reader = BufReader::new(File::open("big.csv")?);
        let mut line = String::new();
        while reader.read_line(&mut line)? > 0 {
            sum += line.trim_end().len() as u64;
            line.clear();
        }
    }
    println!("{sum} characters, peak memory {} kB", peak_kb());
    Ok(())
}
```

```text
$ seq 1 10000000 > big.csv
$ ls -lh big.csv | cut -d' ' -f5
76M
$ shop whole
68888897 characters, peak memory 77280 kB
$ shop
68888897 characters, peak memory 320 kB
```

Память потокового чтения не зависит от размера файла. `read_line` **дописывает** в строку, поэтому нужен `clear()`; зато одна и та же строка служит всем, и выделений памяти почти нет.

## Замена файла

Если программа оборвётся посреди `fs::write`, останется половина каталога. Надёжная замена — записать рядом временный файл и переименовать:

```rust
use std::{fs, io, io::Write, path::Path};

use tempfile::NamedTempFile;

fn replace(path: &Path, text: &str) -> io::Result<()> {
    let folder = path.parent().filter(|p| !p.as_os_str().is_empty()).unwrap_or(Path::new("."));
    let mut file = NamedTempFile::new_in(folder)?;
    if let Ok(old) = fs::metadata(path) {
        file.as_file().set_permissions(old.permissions())?;
    }
    file.write_all(text.as_bytes())?;
    file.as_file().sync_all()?;
    file.persist(path)?;
    Ok(())
}

fn main() -> io::Result<()> {
    replace(Path::new("catalog.json"), "[]\n")?;
    print!("{}", fs::read_to_string("catalog.json")?);
    Ok(())
}
```

```text
$ echo "old" > catalog.json; chmod 640 catalog.json
$ shop
[]
$ stat -c %a catalog.json; ls
640
catalog.json
```

- Папка та же: переименование между дисками невозможно.
- `sync_all` просит диск сохранить данные до переименования.
- Читатель увидит либо старое содержимое, либо новое.
- Временный файл закрыт от других (600), поэтому права скопированы явно. Символическая ссылка будет заменена обычным файлом: разверните её `fs::canonicalize`.

## Обход папок

```rust
use walkdir::WalkDir;

fn main() {
    let walk = WalkDir::new("data").sort_by_file_name().into_iter();
    let visible = walk.filter_entry(|e| !e.file_name().to_string_lossy().starts_with('.'));

    for entry in visible {
        match entry {
            Ok(e) if e.path().extension().is_some_and(|x| x == "csv") => {
                println!("{} {}", e.path().display(), e.metadata().map_or(0, |m| m.len()));
            }
            Ok(_) => {}
            Err(error) => {
                let cause = error.io_error().map(ToString::to_string).unwrap_or_default();
                eprintln!("shop: {error}: {cause}");
            }
        }
    }
}
```

```text
$ mkdir -p data/2026 data/.cache data/secret; echo 1 > data/2026/may.csv
$ echo 2 > data/.cache/x.csv; echo 3 > data/a.csv; chmod 000 data/secret
$ shop
data/2026/may.csv 2
data/a.csv 2
shop: data/secret: i/o error for operation: Permission denied (os error 13)
```

`filter_entry` не заходит в отброшенные папки. Ошибка доступа — элемент обхода, а не конец работы. По ссылкам `walkdir` не ходит, если не включить `follow_links`. Крейт `ignore` вдобавок учитывает `.gitignore` и обходит параллельно — [модуль 10](../10-performance/overview.ru.md).

## Несколько экземпляров сразу

Чтение, изменение и запись — три шага, и второй запуск утилиты вклинится между ними. `File::lock` ставит блокировку на время жизни файла:

```rust
use std::{
    fs::File,
    io::{self, Read, Seek, SeekFrom, Write},
};

fn main() -> io::Result<()> {
    let mut file = File::options().read(true).write(true).create(true).truncate(false).open("counter")?;
    file.lock()?; // waits for other processes

    let mut text = String::new();
    file.read_to_string(&mut text)?;
    let next = text.trim().parse::<u64>().unwrap_or(0) + 1;

    file.set_len(0)?;
    file.seek(SeekFrom::Start(0))?;
    writeln!(file, "{next}")
}
```

```text
$ for i in $(seq 50); do shop & done; wait; cat counter
50
```

Блокировка совещательная: она действует между программами, которые сами её спрашивают. При замене через переименование блокируйте отдельный файл (`catalog.lock`): старый файл после замены уже не тот.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `if path.exists()` перед открытием | между проверкой и открытием всё изменится | открыть и разобрать ошибку; `create_new(true)` |
| запись поверх исходного файла | половина данных при сбое | временный файл и переименование |
| пути склеены `format!("{a}/{b}")` | разделители, не-UTF-8 | `Path::join` |
| `collect` всех строк ради суммы | память | итератор |

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [Rust: ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)

## Источники

- [std: File::lock](https://doc.rust-lang.org/std/fs/struct.File.html#method.lock)
- [tempfile: NamedTempFile](https://docs.rs/tempfile/latest/tempfile/struct.NamedTempFile.html)
- [walkdir](https://docs.rs/walkdir/latest/walkdir/)
