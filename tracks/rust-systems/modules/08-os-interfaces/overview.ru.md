---
title: "08 · Интерфейсы ОС"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 08-os-interfaces
part: 2
levels: [1, 2, 3, 4]
tags: [rust, system-calls, mmap, file-io, sockets]
versions: "Rust 1.101, libc 0.2, Linux"
status: draft
updated: 2027-01-01
---

# 08 · Интерфейсы ОС

🌐 **Русский** · [English](overview.en.md)

> `File`, `TcpStream`, `thread` — обёртки над десятком вызовов ядра. Знать их нужно, чтобы понимать, что случится при сбое.

## Коротко

Модуль показывает, что под стандартной библиотекой: системные вызовы, дескрипторы, `mmap`, `fsync` и `epoll`. Примеры — для Linux.

## Ключевые идеи

- Системный вызов — просьба к ядру, ответ — число, ошибка — в `errno`.
- **Дескриптор** — номер открытого файла; `OwnedFd` закрывает его сам.
- `write` кладёт в память ядра, на диск — `fsync`.
- Заменить файл надёжно: временный файл, `fsync`, `rename`.
- Один поток ждёт тысячи соединений через `epoll`.

## Минимальный пример

```rust
use std::{io, ffi::CString};

fn open(path: &str) -> io::Result<i32> {
    let path = CString::new(path)?;
    // SAFETY: the path ends with a zero and lives until the end of the call.
    let fd = unsafe { libc::open(path.as_ptr(), libc::O_RDONLY | libc::O_CLOEXEC) };
    if fd == -1 { Err(io::Error::last_os_error()) } else { Ok(fd) } // read errno at once
}

fn main() -> io::Result<()> {
    let fd = open("/etc/hostname")?;
    println!("the descriptor is a small number: {}", fd < 10);

    let mut buffer = [0_u8; 256];
    // SAFETY: the kernel writes no more than buffer.len() bytes.
    let read = unsafe { libc::read(fd, buffer.as_mut_ptr().cast(), buffer.len()) };
    println!("read something: {}", read > 0);
    unsafe { libc::close(fd) };

    let error = open("/no/such/file").unwrap_err();
    println!("{error} | {:?}", error.kind());
    Ok(())
}
```

```text
the descriptor is a small number: true
read something: true
No such file or directory (os error 2) | NotFound
```

## Когда применять и когда нет

| Нужно | Средство |
|---|---|
| обычные файлы и сеть | `std` |
| чего в `std` нет, безопасно | crate `rustix` или `nix` |
| редкий вызов, свой контроль | `libc` |
| тысячи соединений | `tokio` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | системный вызов, дескриптор, журнал на диске |
| [2. Продвинутая теория](advanced.ru.md) | mmap, надёжная запись, восстановление |
| [3. Экспертная теория](expert.ru.md) | poll и epoll, подвохи ядра, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 08-os-interfaces level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 08-os-interfaces level 6` |

## Связанные материалы

- [Вызов C](../04-ffi/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Журнал и восстановление в базах данных](../../../databases-internals/modules/04-wal-and-recovery/overview.ru.md)
- [Асинхронность в Rust](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)
