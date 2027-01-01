---
title: "08 · Интерфейсы ОС: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 08-os-interfaces
part: 2
tags: [rust, system-calls, mmap, file-io, sockets]
versions: "Rust 1.101, libc 0.2, Linux"
status: draft
updated: 2027-01-01
---

# 08 · Интерфейсы ОС: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Записать всё

Ядро вправе принять меньше, чем дали, и вправе прерваться из-за сигнала. Вот что делает `write_all`:

```rust
use std::{io, os::fd::{AsFd, AsRawFd}};

/// What write_all does inside.
fn write_all(fd: impl AsFd, mut bytes: &[u8]) -> io::Result<()> {
    while !bytes.is_empty() {
        // SAFETY: the pointer and the length describe a live slice.
        let written = unsafe { libc::write(fd.as_fd().as_raw_fd(), bytes.as_ptr().cast(), bytes.len()) };
        match written {
            -1 => {
                let error = io::Error::last_os_error();
                if error.kind() != io::ErrorKind::Interrupted { // a signal came: just repeat
                    return Err(error);
                }
            }
            0 => return Err(io::ErrorKind::WriteZero.into()),
            n => bytes = &bytes[n as usize..], // the kernel may take only a part
        }
    }
    Ok(())
}

fn main() -> io::Result<()> {
    write_all(io::stdout(), b"all the bytes\n")?;
    let full = std::fs::OpenOptions::new().write(true).open("/dev/full")?;
    println!("{}", write_all(full, b"x").unwrap_err());
    Ok(())
}
```

```text
all the bytes
No space left on device (os error 28)
```

`/dev/full` — файл, который всегда отвечает «места нет»: удобно для тестов. Ошибка 28 на самом деле приходит и позже, на `fsync`.

## Заменить файл целиком

`fs::write` сначала обрезает файл, потом пишет. Сбой между ними — пустой файл. Надёжно так:

```rust
use std::{
    fs::{self, File},
    io::{self, Write},
    path::Path,
};

/// After a crash there is either the old file or the new one, never a half.
fn replace(path: &Path, bytes: &[u8]) -> io::Result<()> {
    let temporary = path.with_extension("tmp");
    let mut file = File::create(&temporary)?;
    file.write_all(bytes)?;
    file.sync_all()?; // 1. the contents are on the disk
    fs::rename(&temporary, path)?; // 2. the name changes in one step
    File::open(path.parent().unwrap())?.sync_all() // 3. the change of the name is on the disk
}

fn main() -> io::Result<()> {
    let path = std::env::current_dir()?.join("prices.json");
    replace(&path, b"{\"sencha\": 450}")?;
    replace(&path, b"{\"sencha\": 500}")?;
    println!("{}", fs::read_to_string(&path)?);
    println!("no garbage: {}", !path.with_extension("tmp").exists());
    Ok(())
}
```

```text
{"sencha": 500}
no garbage: true
```

| Пропустили шаг | После сбоя питания |
|---|---|
| `sync_all` файла | имя новое, внутри пусто |
| `rename` | половина нового на месте старого |
| `sync_all` папки | может вернуться старый файл |

Временный файл обязан лежать **в той же файловой системе**: между разными `rename` откажет. Готовый crate — `tempfile` с методом `persist`.

## mmap: файл как память

```rust
use std::{fs::{self, File}, io};
use memmap2::Mmap;

fn main() -> io::Result<()> {
    let line = "sencha;5\n";
    fs::write("stock.csv", line.repeat(1_000_000))?;
    let file = File::open("stock.csv")?;

    // SAFETY: nobody changes or cuts the file while it is mapped: it is ours.
    let map = unsafe { Mmap::map(&file)? };
    println!("{} MB, the first line: {:?}", map.len() / 1_000_000, str::from_utf8(&map[..8]));

    let resident = || -> io::Result<usize> { // pages of the program that are really in memory
        let statm = fs::read_to_string("/proc/self/statm")?;
        Ok(statm.split(' ').nth(1).unwrap().parse::<usize>().unwrap() * 4096)
    };
    let before = resident()?;
    println!("total: {}", map.iter().filter(|b| **b == b'\n').count());
    println!("the pages came when they were read: {}", resident()? - before > 8_000_000);
    Ok(())
}
```

```text
9 MB, the first line: Ok("sencha;5")
total: 1000000
the pages came when they were read: true
```

Файл не читают целиком: ядро подставляет страницы при касании. Отсюда выгоды и цена:

| За | Против |
|---|---|
| нет копирования в свой буфер | `unsafe`: чужая запись меняет `&[u8]` под вами |
| несколько процессов делят страницы | файл укоротили → сигнал `SIGBUS`, процесс убит |
| удобно прыгать по большому файлу | ожидание диска прячется в обычном чтении памяти |

Для чтения подряд обычный `read` с буфером 64 КБ не медленнее.

## Читать из разных потоков

```rust
use std::{fs::{self, File}, io, os::unix::fs::FileExt, thread};

fn main() -> io::Result<()> {
    fs::write("records", "senchaoolongpuer  ")?;
    let file = File::open("records")?;
    thread::scope(|s| {
        let readers: Vec<_> = (0..3).map(|n| {
            let file = &file;
            s.spawn(move || {
                let mut name = [0; 6];
                file.read_exact_at(&mut name, n * 6).unwrap(); // does not move the common position
                String::from_utf8_lossy(&name).into_owned()
            })
        }).collect();
        for reader in readers {
            println!("{}", reader.join().unwrap());
        }
    });
    Ok(())
}
```

```text
sencha
oolong
puer
```

У открытого файла одна позиция на всех, поэтому `seek` и `read` из двух потоков перепутаются. `read_exact_at` (вызов `pread`) позицию не трогает.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `fsync` вернул ошибку, повторить | ядро уже отбросило страницы | считать данные потерянными, восстановиться из журнала |
| `File` закрыт в `Drop` | ошибка закрытия потеряна | явный `sync_all` |
| `BufWriter` без `flush` | ошибка последней порции пропала | `flush()?` |
| `mmap` файла, который пишут другие | UB или `SIGBUS` | копия или обычное чтение |

## Связанные материалы

- [Вызов C](../04-ffi/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Журнал и восстановление в базах данных](../../../databases-internals/modules/04-wal-and-recovery/overview.ru.md)
- [Асинхронность в Rust](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)

## Источники

- [memmap2: Mmap::map](https://docs.rs/memmap2/latest/memmap2/struct.Mmap.html#safety)
- [rename(2)](https://man7.org/linux/man-pages/man2/rename.2.html)
- [FileExt::read_exact_at](https://doc.rust-lang.org/std/os/unix/fs/trait.FileExt.html)
