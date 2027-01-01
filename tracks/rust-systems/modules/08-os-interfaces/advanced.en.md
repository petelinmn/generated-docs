---
title: "08 · OS interfaces: advanced"
lang: en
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

# 08 · OS interfaces: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Write everything

The kernel has the right to accept less than was given and to be interrupted by a signal. This is what `write_all` does:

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

`/dev/full` is a file that always answers "no space": handy for tests. In fact error 28 also comes later, at `fsync`.

## Replace a whole file

`fs::write` first cuts the file, then writes. A failure in between leaves an empty file. The reliable way:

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

| The step missed | After a power failure |
|---|---|
| `sync_all` of the file | the name is new, inside is empty |
| `rename` | half of the new in place of the old |
| `sync_all` of the folder | the old file may come back |

The temporary file has to lie **in the same file system**: `rename` refuses between different ones. The ready crate is `tempfile` with the method `persist`.

## mmap: a file as memory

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

The file is not read as a whole: the kernel puts pages in at a touch. Hence the gains and the price:

| For | Against |
|---|---|
| no copying into a buffer of your own | `unsafe`: someone's write changes a `&[u8]` under you |
| several processes share pages | the file was cut → the signal `SIGBUS`, the process is killed |
| handy to jump over a big file | waiting for the disk hides in an ordinary memory read |

For reading in a row an ordinary `read` with a buffer of 64 KB is not slower.

## Reading from different threads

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

An open file has one position for all, so `seek` and `read` from two threads get mixed up. `read_exact_at` (the call `pread`) does not touch the position.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `fsync` returned an error, repeat it | the kernel has already dropped the pages | treat the data as lost, recover from the log |
| a `File` is closed in `Drop` | the error of closing is lost | an explicit `sync_all` |
| `BufWriter` without `flush` | the error of the last portion is gone | `flush()?` |
| `mmap` of a file that others write | UB or `SIGBUS` | a copy or ordinary reading |

## Related materials

- [Calling C](../04-ffi/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [The log and recovery in databases](../../../databases-internals/modules/04-wal-and-recovery/overview.en.md)
- [Asynchrony in Rust](../../../rust-async/modules/01-futures-and-executor/overview.en.md)

## Sources

- [memmap2: Mmap::map](https://docs.rs/memmap2/latest/memmap2/struct.Mmap.html#safety)
- [rename(2)](https://man7.org/linux/man-pages/man2/rename.2.html)
- [FileExt::read_exact_at](https://doc.rust-lang.org/std/os/unix/fs/trait.FileExt.html)
