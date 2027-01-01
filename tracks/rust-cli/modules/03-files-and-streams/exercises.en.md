---
title: "Exercises: 03 · Files and streams"
lang: en
track: rust-cli
kind: module
doc: exercises
slug: 03-files-and-streams
part: 1
tags: [rust, cli, files, streams, io]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Files and streams

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Line numbers

**Task:** the program prints stdin with line numbers.

<details>
<summary>Hint</summary>


`lines().enumerate()` and the width `{:>4}`.


</details>

<details>
<summary>Solution</summary>


```rust
use std::io::{self, BufRead};

fn main() -> io::Result<()> {
    for (number, line) in io::stdin().lock().lines().enumerate() {
        println!("{:>4}  {}", number + 1, line?);
    }
    Ok(())
}
```

```text
$ printf 'tea\ncup\n' | shop
   1  tea
   2  cup
```


</details>

## 2. Your own wc

**Task:** print the number of lines and bytes for every file. An unavailable file does not stop the work, but the exit code is 1.

<details>
<summary>Hint</summary>


`read_until(b'\n')` does not require UTF-8 and gives the number of bytes.


</details>

<details>
<summary>Solution</summary>


```rust
use std::{
    env,
    fs::File,
    io::{self, BufRead, BufReader},
};

fn count(reader: &mut dyn BufRead) -> io::Result<(u64, u64)> {
    let (mut lines, mut bytes) = (0, 0);
    let mut line = Vec::new();
    loop {
        line.clear();
        let read = reader.read_until(b'\n', &mut line)?;
        if read == 0 {
            return Ok((lines, bytes));
        }
        bytes += read as u64;
        lines += u64::from(line.ends_with(b"\n"));
    }
}

fn main() {
    let mut failed = false;
    for path in env::args().skip(1) {
        let result = File::open(&path).and_then(|f| count(&mut BufReader::new(f)));
        match result {
            Ok((lines, bytes)) => println!("{lines} {bytes} {path}"),
            Err(error) => {
                eprintln!("shop: {path}: {error}");
                failed = true;
            }
        }
    }
    std::process::exit(failed.into());
}
```

```text
$ shop orders.csv nothing.csv
4 24 orders.csv
shop: nothing.csv: No such file or directory (os error 2)
$ echo "code: $?"
code: 1
```


</details>

## 3. Merging sorted files

**Task:** merge two sorted files into one stream without reading them as a whole.

<details>
<summary>Hint</summary>


Keep one current line from each; the `transpose` method turns `Option<Result<…>>` into `Result<Option<…>>`.


</details>

<details>
<summary>Solution</summary>


```rust
use std::{
    fs::File,
    io::{self, BufRead, BufReader, BufWriter, Write},
};

fn main() -> io::Result<()> {
    let mut a = BufReader::new(File::open("a.txt")?).lines();
    let mut b = BufReader::new(File::open("b.txt")?).lines();
    let mut out = BufWriter::new(io::stdout().lock());

    let (mut left, mut right) = (a.next().transpose()?, b.next().transpose()?);
    loop {
        let take_left = match (&left, &right) {
            (None, None) => break,
            (Some(_), None) => true,
            (None, Some(_)) => false,
            (Some(x), Some(y)) => x <= y,
        };
        if take_left {
            writeln!(out, "{}", left.take().unwrap())?;
            left = a.next().transpose()?;
        } else {
            writeln!(out, "{}", right.take().unwrap())?;
            right = b.next().transpose()?;
        }
    }
    out.flush()
}
```

```text
$ printf 'cup\ntea\n' > a.txt; printf 'lamp\npot\n' > b.txt
$ shop
cup
lamp
pot
tea
```

This is how the second stage of an external sort works.


</details>

## 4. Looking for duplicates

**Task:** find identical files in a folder without reading those whose size is unique.

<details>
<summary>Hint</summary>


Group by size first, then by a hash of the content read in blocks.


</details>

<details>
<summary>Solution</summary>


```rust
use std::{
    collections::HashMap,
    fs::File,
    hash::{DefaultHasher, Hasher},
    io::{self, Read},
    path::{Path, PathBuf},
};

use walkdir::WalkDir;

fn hash(path: &Path) -> io::Result<u64> {
    let mut file = File::open(path)?;
    let mut hasher = DefaultHasher::new();
    let mut block = [0u8; 64 * 1024];
    loop {
        match file.read(&mut block)? {
            0 => return Ok(hasher.finish()),
            size => hasher.write(&block[..size]),
        }
    }
}

fn main() -> io::Result<()> {
    let mut by_size: HashMap<u64, Vec<PathBuf>> = HashMap::new();
    for entry in WalkDir::new("photos").sort_by_file_name().into_iter().filter_map(Result::ok) {
        if entry.file_type().is_file() {
            by_size.entry(entry.metadata()?.len()).or_default().push(entry.into_path());
        }
    }
    for paths in by_size.into_values().filter(|paths| paths.len() > 1) {
        let mut by_hash: HashMap<u64, Vec<PathBuf>> = HashMap::new();
        for path in paths {
            by_hash.entry(hash(&path)?).or_default().push(path);
        }
        for same in by_hash.into_values().filter(|same| same.len() > 1) {
            println!("{same:?}");
        }
    }
    Ok(())
}
```

```text
$ mkdir photos; echo tea > photos/1; echo tea > photos/2; echo cup > photos/3
$ shop
["photos/1", "photos/2"]
```

`DefaultHasher` is fine for learning: before deleting duplicates compare the content or take a cryptographic hash.


</details>
