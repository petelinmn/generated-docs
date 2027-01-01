---
title: "Упражнения: 08 · Интерфейсы ОС"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 08-os-interfaces
part: 2
tags: [rust, system-calls, mmap, file-io, sockets]
versions: "Rust 1.101, libc 0.2, Linux"
status: draft
updated: 2027-01-01
---

# Упражнения: 08 · Интерфейсы ОС

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Одна копия программы

**Задача:** не дайте двум копиям хранилища открыть одну папку. Замок должен исчезать, даже если процесс убили.

<details>
<summary>Подсказка</summary>


`flock` с `LOCK_NB`. Файл с номером процесса не подходит: он переживёт падение.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{fs::File, io, os::{fd::AsRawFd, unix::fs::MetadataExt}};

/// Lets only one copy of the program work with the folder. The lock lives as long as the file is open.
fn lock(path: &str) -> io::Result<Option<File>> {
    let file = File::create(path)?;
    // SAFETY: the descriptor is open.
    if unsafe { libc::flock(file.as_raw_fd(), libc::LOCK_EX | libc::LOCK_NB) } == 0 {
        return Ok(Some(file));
    }
    match io::Error::last_os_error() {
        e if e.kind() == io::ErrorKind::WouldBlock => Ok(None),
        e => Err(e),
    }
}

fn main() -> io::Result<()> {
    let first = lock("store.lock")?;
    println!("first: {}", first.is_some());
    println!("second: {}", lock("store.lock")?.is_some());
    drop(first); // also happens when the process is killed
    println!("after that: {}", lock("store.lock")?.is_some());
    println!("the file stays: {}", std::fs::metadata("store.lock")?.nlink() == 1);
    Ok(())
}
```

```text
first: true
second: false
after that: true
the file stays: true
```

В `std` есть готовый `File::try_lock`. Файл замка не удаляют: второй процесс мог уже открыть прежний и ждать его.


</details>

## 2. Контрольная сумма

**Задача:** в журнале испортился байт в середине файла. Что сделает `Store::open` и что надо изменить?

<details>
<summary>Подсказка</summary>


Сможет ли `parse` заметить?


</details>

<details>
<summary>Решение</summary>

Если испорчено значение — вернётся неверный текст без всякой ошибки. Если длина — все записи после неё прочтутся как мусор или будут отброшены.

Добавьте к записи `crc32` от длин, ключа и значения. При несовпадении в **последней** записи её отбрасывают. В середине — это не обрыв, а порча: остановиться и сообщить, а не молча терять хвост.

</details>

## 3. Порядок действий

**Задача:** журнал вырос, его переписывают начисто в новый файл. Расставьте: а) `rename`; б) записать живые значения в новый; в) `fsync` папки; г) `fsync` нового; д) принимать новые записи. Куда деваются записи, пришедшие во время переписывания?

<details>
<summary>Подсказка</summary>


Сбой возможен между любыми двумя шагами.


</details>

<details>
<summary>Решение</summary>

б, г, а, в, д. При сбое до `rename` остаётся старый журнал, после — новый.

Записи, пришедшие во время работы: либо остановить приём, либо писать их и в старый журнал, и в конец нового. Базы данных поступают иначе: делят журнал на части и переписывают только закрытые.

</details>
