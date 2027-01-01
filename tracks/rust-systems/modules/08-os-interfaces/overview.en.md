---
title: "08 · OS interfaces"
lang: en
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

# 08 · OS interfaces

🌐 [Русский](overview.ru.md) · **English**

> `File`, `TcpStream`, `thread` are wrappers over a dozen kernel calls. One has to know them to understand what happens in a failure.

## In brief

The module shows what is under the standard library: system calls, descriptors, `mmap`, `fsync` and `epoll`. The examples are for Linux.

## Key ideas

- A system call is a request to the kernel, the answer is a number, the error is in `errno`.
- A **descriptor** is the number of an open file; `OwnedFd` closes it itself.
- `write` puts into the kernel's memory, `fsync` puts on the disk.
- To replace a file reliably: a temporary file, `fsync`, `rename`.
- One thread waits for thousands of connections through `epoll`.

## Minimal example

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

## When to use it and when not

| Needed | Means |
|---|---|
| ordinary files and network | `std` |
| something `std` lacks, safely | the crate `rustix` or `nix` |
| a rare call, your own control | `libc` |
| thousands of connections | `tokio` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a system call, a descriptor, a log on disk |
| [2. Advanced](advanced.en.md) | mmap, a reliable write, recovery |
| [3. Expert](expert.en.md) | poll and epoll, kernel gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 08-os-interfaces level 5` |
| 6. Tests | not created yet — `/learn rust-systems 08-os-interfaces level 6` |

## Related materials

- [Calling C](../04-ffi/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [The log and recovery in databases](../../../databases-internals/modules/04-wal-and-recovery/overview.en.md)
- [Asynchrony in Rust](../../../rust-async/modules/01-futures-and-executor/overview.en.md)
