---
title: "03 · Files and streams: advanced"
lang: en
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

# 03 · Files and streams: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Large volumes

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

The memory of stream reading does not depend on the size of the file. `read_line` **appends** to the string, so `clear()` is needed; in return one string serves all the lines, and there are almost no allocations.

## Replacing a file

If the program stops in the middle of `fs::write`, half of the catalog remains. A reliable replacement is to write a temporary file nearby and rename it:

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

- The folder is the same: renaming between disks is impossible.
- `sync_all` asks the disk to save the data before the rename.
- A reader sees either the old content or the new one.
- A temporary file is closed to others (600), so the permissions are copied explicitly. A symbolic link will be replaced by an ordinary file: resolve it with `fs::canonicalize`.

## Walking folders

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

`filter_entry` does not enter rejected folders. An access error is an element of the walk, not the end of the work. `walkdir` does not follow links unless `follow_links` is enabled. The `ignore` crate also respects `.gitignore` and walks in parallel, see [module 10](../10-performance/overview.en.md).

## Several instances at once

Reading, changing and writing are three steps, and a second run of the tool gets between them. `File::lock` puts a lock for the lifetime of the file:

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

The lock is advisory: it works between programs that ask for it themselves. With replacement through a rename, lock a separate file (`catalog.lock`): the old file is no longer the same one after the replacement.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `if path.exists()` before opening | everything changes between the check and the opening | open and handle the error; `create_new(true)` |
| writing over the source file | half of the data on a failure | a temporary file and a rename |
| paths joined with `format!("{a}/{b}")` | separators, not UTF-8 | `Path::join` |
| `collect` of all lines for a sum | memory | an iterator |

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [Rust: I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)

## Sources

- [std: File::lock](https://doc.rust-lang.org/std/fs/struct.File.html#method.lock)
- [tempfile: NamedTempFile](https://docs.rs/tempfile/latest/tempfile/struct.NamedTempFile.html)
- [walkdir](https://docs.rs/walkdir/latest/walkdir/)
