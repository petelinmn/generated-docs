---
title: "03 · Files and streams: expert"
lang: en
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

# 03 · Files and streams: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Bytes instead of strings

A `String` must be UTF-8, a file need not. A filter that passes data through works with bytes and spoils nothing:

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

The byte `\351` passed unchanged. When text is exactly what is needed:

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

- Wrong UTF-8 is the error `InvalidData`; `from_utf8_lossy` replaces the broken part with `�`, which is fine for showing but not for writing back.
- `lines()` removes both `\n` and `\r\n`.
- The BOM mark from Windows remains a part of the first field: the header `name` "is not found". Other encodings are converted by the `encoding_rs` crate.

## Reading from the end: seek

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

The last lines of the file are found by reading one block. It is impossible with a pipe: it has no `seek`, so `tail` in a pipeline reads everything.

## Memory mapping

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

The file looks like a slice `&[u8]`, pages are loaded on access. `unsafe` is here for a reason: if another process shortens the file, the program gets the `SIGBUS` signal, and a change of the content breaks the rules of references. For a single sequential pass `BufReader` is usually no worse; the gain is in random access.

## Reference: which type to take

| Needed | Tool |
|---|---|
| only a part of a stream | `reader.take(n)` |
| joining streams | `a.chain(b)` |
| copying a stream | `io::copy`: on Linux it can pass data inside the kernel |
| reading and saving a copy at once | your own `Read` that writes to both places |
| a stream from memory in tests | `&[u8]` as `Read`, `Cursor`, `Vec<u8>` as `Write` |
| opening only a new file | `File::options().write(true).create_new(true)` |
| appending | `append(true)`: the position is always at the end |
| finding out whether it is a terminal | `IsTerminal` |

## Gotchas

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

`/dev/full` imitates a full disk. Without `flush` the error disappeared, and the program reported success.

- `read` may return less than asked, and that is not the end of the file; the end is only 0. If all the bytes are needed, use `read_exact` or `read_to_end`.
- A file is closed when destroyed, but the data may still be in the memory of the kernel: `sync_all` gives a guarantee.
- `stdin().lines()` and a separate `BufReader` over stdin together lose data: each has its own buffer.
- The order of `read_dir` is not defined: sort.

## Interview questions

<details>
<summary>Why is `BufReader` needed if there is `Read`?</summary>


Every `read` of a file is a system call. A buffer makes one call for thousands of bytes and can look for the end of a line.


</details>

<details>
<summary>How to process a file larger than memory?</summary>


Line by line or in blocks, keeping only totals; sorting is external, in parts.


</details>

<details>
<summary>How to replace a file safely?</summary>


A temporary file in the same folder, `sync_all`, a rename.


</details>

<details>
<summary>Why does renaming between disks not work?</summary>


It moves a record within one file system; between systems copying and deletion are needed, and they are not atomic.


</details>

<details>
<summary>What does `read` return at the end of a file?</summary>


`Ok(0)`.


</details>

<details>
<summary>How is `lines()` worse than `read_line`?</summary>


It creates a new string every time; on millions of lines this is noticeable.


</details>

<details>
<summary>Why is it dangerous to map a file to memory?</summary>


The file may be changed or shortened: undefined behavior or `SIGBUS`.


</details>

<details>
<summary>How to test a function that reads a file?</summary>


Accept `impl BufRead`, pass `&b"…"[..]` in the test.


</details>

<details>
<summary>Why is `exists()` bad before creation?</summary>


A race: another process creates the file after the check. `create_new` checks and creates in one action.


</details>

<details>
<summary>What is an advisory lock?</summary>


The OS does not hinder writers that do not ask for the lock; the protection works by agreement.


</details>

## Code review checklist

- The size of the input is unlimited, so reading is streaming.
- There is a `flush` and a check of its error.
- A file is replaced through a rename, the permissions are kept.
- There is no `exists` before an action.
- Broken UTF-8 does not crash the program without an explanation.
- Errors of the walk are shown, the exit code reflects them.
- Functions accept `Read`/`BufRead`/`Write`, not paths.

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [Rust: I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)

## Sources

- [std: Read](https://doc.rust-lang.org/std/io/trait.Read.html)
- [std: Seek](https://doc.rust-lang.org/std/io/trait.Seek.html)
- [memmap2: Mmap](https://docs.rs/memmap2/latest/memmap2/struct.Mmap.html)
