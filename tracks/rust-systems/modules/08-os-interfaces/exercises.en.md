---
title: "Exercises: 08 · OS interfaces"
lang: en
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

# Exercises: 08 · OS interfaces

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. One copy of the program

**Task:** keep two copies of the store from opening one folder. The lock has to disappear even if the process was killed.

<details>
<summary>Hint</summary>


`flock` with `LOCK_NB`. A file with a process number does not fit: it survives a crash.


</details>

<details>
<summary>Solution</summary>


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

`std` has a ready `File::try_lock`. The lock file is not deleted: a second process might have already opened the former one and wait for it.


</details>

## 2. A checksum

**Task:** a byte in the middle of the log got corrupted. What does `Store::open` do, and what has to be changed?

<details>
<summary>Hint</summary>


Can `parse` notice?


</details>

<details>
<summary>Solution</summary>

If a value is corrupted, a wrong text comes back without any error. If a length is, all records after it are read as garbage or thrown away.

Add a `crc32` of the lengths, the key and the value to a record. If it does not match in the **last** record, that record is thrown away. In the middle it is not a cut but corruption: stop and report instead of silently losing the tail.

</details>

## 3. The order of actions

**Task:** the log has grown and is rewritten clean into a new file. Put in order: a) `rename`; b) write the live values into the new one; c) `fsync` of the folder; d) `fsync` of the new one; e) accept new records. Where do the records go that come during the rewriting?

<details>
<summary>Hint</summary>


A failure is possible between any two steps.


</details>

<details>
<summary>Solution</summary>

b, d, a, c, e. With a failure before `rename` the old log is left, after it the new one.

Records that come during the work: either stop accepting them or write them both to the old log and to the end of the new one. Databases act differently: they divide the log into parts and rewrite only closed ones.

</details>
