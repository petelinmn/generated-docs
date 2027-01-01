---
title: "08 · Интерфейсы ОС: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 08-os-interfaces
part: 2
tags: [rust, system-calls, mmap, file-io, sockets]
versions: "Rust 1.101, libc 0.2, Linux"
status: draft
updated: 2027-01-01
---

# 08 · Интерфейсы ОС: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [вызов C](../04-ffi/overview.ru.md), [файлы в Linux](../../../linux/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Хранилище пока живёт в памяти. Выключили сервер — данных нет. Здесь оно учится писать на диск так, чтобы пережить остановку посреди записи. К концу модуля читатель умеет:

- прочитать ответ системного вызова;
- владеть дескриптором без утечек;
- сделать простой журнал на диске.

## Модель: окно выдачи

Программа не ходит на склад сама. Она подходит к окну (системный вызов), называет номер квитанции (**дескриптор**) и ждёт. За окном — ядро: только оно трогает диск и сеть.

```mermaid
flowchart LR
  A["File::write_all"] --> B["write(fd, buf, len)"]
  B --> C["страничный кэш ядра"]
  C -->|"позже сам<br>или по fsync"| D["диск"]
```

Главное на схеме — середина. `write` ответил «готово», а данные ещё в памяти ядра. Упадёт программа — они уцелеют. Пропадёт питание — нет.

## Один вызов по шагам

Пример — в [обзоре](overview.ru.md).

- Путь передают как C-строку.
- `-1` — ошибка, её код лежит в `errno`. `last_os_error()` читают **сразу**: следующий вызов его сотрёт.
- `O_CLOEXEC` не даёт дескриптору утечь в запущенные программы. `std` ставит его всегда.
- Номер маленький, потому что ядро берёт первый свободный: 0, 1, 2 уже заняты вводом, выводом и ошибками.

## Дескриптор с владельцем

```rust
use std::{
    fs::File,
    io::{self, Read, Write},
    os::fd::{AsRawFd, FromRawFd, OwnedFd},
};

fn pipe() -> io::Result<(OwnedFd, OwnedFd)> {
    let mut ends = [0; 2];
    // SAFETY: the kernel writes two numbers into the array.
    if unsafe { libc::pipe2(ends.as_mut_ptr(), libc::O_CLOEXEC) } == -1 {
        return Err(io::Error::last_os_error());
    }
    // SAFETY: both descriptors are new and belong only to us.
    Ok(unsafe { (OwnedFd::from_raw_fd(ends[0]), OwnedFd::from_raw_fd(ends[1])) })
}

fn main() -> io::Result<()> {
    let (read, write) = pipe()?;
    println!("numbers differ: {}", read.as_raw_fd() != write.as_raw_fd());
    File::from(write).write_all(b"order 1001")?; // closed right after writing
    let mut text = String::new();
    File::from(read).read_to_string(&mut text)?; // ends because the other end is closed
    println!("{text}");
    Ok(())
}
```

```text
numbers differ: true
order 1001
```

| Тип | Аналог |
|---|---|
| `RawFd` (`i32`) | сырой указатель |
| `OwnedFd` | `Box`: закроет в `Drop` |
| `BorrowedFd<'a>` | `&T` |

`File::from(write)` забирает владение, и конец трубы закрывается сразу после записи. Если бы он остался открытым, `read_to_string` ждал бы вечно.

## Журнал на диске

Самый простой надёжный способ хранить — только дописывать в конец:

```rust
use std::{
    collections::HashMap,
    fs::{File, OpenOptions},
    io::{self, Read, Write},
};

/// A store: every change is added to the end of the file, the newest values are kept in memory.
struct Store {
    file: File,
    values: HashMap<String, String>,
}

impl Store {
    fn open(path: &str) -> io::Result<Self> {
        let mut file = OpenOptions::new().read(true).append(true).create(true).open(path)?;
        let mut bytes = Vec::new();
        file.read_to_end(&mut bytes)?;

        let mut values = HashMap::new();
        let mut rest = &bytes[..];
        while let Some((key, value, next)) = parse(rest) {
            values.insert(key, value);
            rest = next;
        }
        if !rest.is_empty() { // the program was killed in the middle of a record
            file.set_len((bytes.len() - rest.len()) as u64)?;
        }
        Ok(Self { file, values })
    }

    fn set(&mut self, key: &str, value: &str) -> io::Result<()> {
        let mut record = Vec::with_capacity(8 + key.len() + value.len());
        record.extend((key.len() as u32).to_le_bytes());
        record.extend((value.len() as u32).to_le_bytes());
        record.extend(key.as_bytes());
        record.extend(value.as_bytes());
        self.file.write_all(&record)?; // one call: records do not mix
        self.file.sync_data()?; // wait until the disk has it
        self.values.insert(key.into(), value.into());
        Ok(())
    }
}

fn parse(bytes: &[u8]) -> Option<(String, String, &[u8])> {
    let (key_len, rest) = bytes.split_first_chunk()?;
    let (value_len, rest) = rest.split_first_chunk()?;
    let (key, rest) = rest.split_at_checked(u32::from_le_bytes(*key_len) as usize)?;
    let (value, rest) = rest.split_at_checked(u32::from_le_bytes(*value_len) as usize)?;
    Some((String::from_utf8(key.into()).ok()?, String::from_utf8(value.into()).ok()?, rest))
}

fn main() -> io::Result<()> {
    let mut store = Store::open("tea.log")?;
    store.set("sencha", "5")?;
    store.set("oolong", "3")?;
    store.set("sencha", "4")?;
    drop(store);

    File::options().append(true).open("tea.log")?.write_all(&[6, 0, 0, 0, 1])?; // half a record
    let store = Store::open("tea.log")?;
    println!("{:?} {:?}", store.values["sencha"], store.values["oolong"]);
    println!("{} bytes", store.file.metadata()?.len());
    Ok(())
}
```

```text
"4" "3"
45 bytes
```

1. Каждое изменение — запись: две длины, ключ, значение.
2. `sync_data` ждёт, пока диск примет.
3. При открытии файл читают с начала, поздние записи побеждают.
4. Обрезанную последнюю запись отбрасывают: её владельцу и так не ответили «готово».

Размер 45 байтов: три записи по 15, обрывок исчез.

Здесь нет контрольной суммы, а диск может вернуть и испорченное. Её добавляют третьим полем. Старые записи копятся — время от времени журнал переписывают начисто.

## Когда использовать

| | `std::fs` | `rustix` | `libc` |
|---|---|---|---|
| безопасность | да | да | `unsafe` |
| полнота | общее для всех систем | почти всё Linux и Unix | всё |
| ошибки | `io::Error` | `Errno` | `-1` и `errno` |

**Не подходит:** свой журнал вместо базы данных. Если нужны поиск, уплотнение и несколько процессов — SQLite или RocksDB.

## Попробуйте сами

<details>
<summary>Уберите `sync_data` и измерьте тысячу записей.</summary>


Станет быстрее в сотни раз: ждать диск не нужно. Но после сбоя питания последние секунды пропадут.


</details>

<details>
<summary>Что, если записать длину и данные двумя `write_all`?</summary>


Сбой между ними оставит больше видов обрывков, а второй пишущий вклинится в середину.


</details>

## Ошибки новичка

- ❌ «`write` вернулся, значит, на диске» → ✅ `sync_data`.
- ❌ Закрывать `fd` и отдавать его же `File` → ✅ один владелец.
- ❌ Печатать до чтения `errno` → ✅ сначала ошибка.
- ❌ Доверять последней записи → ✅ проверять длину и сумму.

## Итоги

- Вызов ядра: число в ответ, причина в `errno`.
- `OwnedFd` — владение, `BorrowedFd` — заём.
- Данные на диске только после `fsync`.

**Дальше:** память делят потоки без замков — [модуль 09](../09-lock-free/overview.ru.md).

## Связанные материалы

- [Вызов C](../04-ffi/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Журнал и восстановление в базах данных](../../../databases-internals/modules/04-wal-and-recovery/overview.ru.md)
- [Асинхронность в Rust](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)

## Источники

- [std::os::fd](https://doc.rust-lang.org/std/os/fd/)
- [open(2)](https://man7.org/linux/man-pages/man2/open.2.html)
- [fsync(2)](https://man7.org/linux/man-pages/man2/fsync.2.html)
