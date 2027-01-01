---
title: "08 · OS interfaces: basics"
lang: en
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

# 08 · OS interfaces: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [calling C](../04-ffi/overview.en.md), [files in Linux](../../../linux/overview.en.md) · **Time:** ~45 min

## What this module is about

The store has lived in memory so far. Turn the server off, and the data are gone. Here it learns to write to disk so as to survive a stop in the middle of a write. By the end of the module the reader can:

- read the answer of a system call;
- own a descriptor without leaks;
- make a simple log on disk.

## Model: a service window

A program does not go to the warehouse itself. It comes to a window (a system call), names the number of a receipt (a **descriptor**) and waits. Behind the window is the kernel: only it touches the disk and the network.

```mermaid
flowchart LR
  A["File::write_all"] --> B["write(fd, buf, len)"]
  B --> C["page cache of the kernel"]
  C -->|"later by itself<br>or by fsync"| D["disk"]
```

The main thing in the scheme is the middle. `write` answered "done", but the data are still in the kernel's memory. If the program crashes, they survive. If the power goes, they do not.

## One call step by step

The example is in the [overview](overview.en.md).

- A path is passed as a C string.
- `-1` is an error, its code lies in `errno`. `last_os_error()` is read **at once**: the next call wipes it.
- `O_CLOEXEC` keeps a descriptor from leaking into started programs. `std` always sets it.
- The number is small because the kernel takes the first free one: 0, 1, 2 are already taken by input, output and errors.

## A descriptor with an owner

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

| Type | Analogue |
|---|---|
| `RawFd` (`i32`) | a raw pointer |
| `OwnedFd` | a `Box`: closes in `Drop` |
| `BorrowedFd<'a>` | `&T` |

`File::from(write)` takes ownership, and this end of the pipe is closed right after writing. If it stayed open, `read_to_string` would wait forever.

## A log on disk

The simplest reliable way to store is only to append to the end:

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

1. Every change is a record: two lengths, a key, a value.
2. `sync_data` waits until the disk accepts.
3. On opening the file is read from the beginning, later records win.
4. A cut last record is thrown away: its owner was not told "done" anyway.

The size is 45 bytes: three records of 15, the scrap is gone.

There is no checksum here, and a disk may return corrupted data too. It is added as a third field. Old records pile up, so from time to time the log is rewritten clean.

## When to use

| | `std::fs` | `rustix` | `libc` |
|---|---|---|---|
| safety | yes | yes | `unsafe` |
| completeness | common to all systems | almost all of Linux and Unix | everything |
| errors | `io::Error` | `Errno` | `-1` and `errno` |

**Does not fit:** a log of your own instead of a database. If you need search, compaction and several processes, take SQLite or RocksDB.

## Try it yourself

<details>
<summary>Remove `sync_data` and measure a thousand records.</summary>


It becomes hundreds of times faster: there is no waiting for the disk. But after a power failure the last seconds are gone.


</details>

<details>
<summary>What if the length and the data are written with two `write_all`?</summary>


A failure between them leaves more kinds of scraps, and a second writer gets into the middle.


</details>

## Beginner mistakes

- ❌ "`write` has returned, so it is on the disk" → ✅ `sync_data`.
- ❌ Closing an `fd` and giving it to a `File` too → ✅ one owner.
- ❌ Printing before reading `errno` → ✅ the error first.
- ❌ Trusting the last record → ✅ check the length and the sum.

## Summary

- A kernel call: a number in the answer, the reason in `errno`.
- `OwnedFd` is ownership, `BorrowedFd` is a borrow.
- Data are on the disk only after `fsync`.

**Next:** threads share memory without locks in [module 09](../09-lock-free/overview.en.md).

## Related materials

- [Calling C](../04-ffi/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [The log and recovery in databases](../../../databases-internals/modules/04-wal-and-recovery/overview.en.md)
- [Asynchrony in Rust](../../../rust-async/modules/01-futures-and-executor/overview.en.md)

## Sources

- [std::os::fd](https://doc.rust-lang.org/std/os/fd/)
- [open(2)](https://man7.org/linux/man-pages/man2/open.2.html)
- [fsync(2)](https://man7.org/linux/man-pages/man2/fsync.2.html)
