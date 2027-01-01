---
title: "03 · Files and streams: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 03-files-and-streams
part: 1
tags: [rust, cli, files, streams, io]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 03 · Files and streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arguments with clap](../02-clap/overview.en.md), `Result` and `?` · **Time:** ~1 h

## What this module is about

The shop receives orders as files: four lines today, ten million in December. The tool has to count totals both for a file and in a pipeline after `grep`. The arguments are already [parsed](../02-clap/overview.en.md); now the data itself is needed. After the module the reader can:

- read a file as a whole and line by line;
- accept stdin instead of a file;
- write the result fast and without losses.

## The model: a tank and a pipe

Water can be brought in a tank truck, all at once if there is enough space, or sent through a pipe and poured by the bucket. `fs::read_to_string` is the truck: the whole file in memory. A **stream** is the pipe: the program asks for the next portion and forgets the previous one. Going to the kernel for every byte is expensive, so the pipe has a cistern, a **buffer**: the kernel fills it with thousands of bytes at a time.

```mermaid
flowchart LR
  F["a file on disk"] -->|"8 KB per call"| B["BufReader"]
  B -->|"a line"| P["program"]
  P -->|"a line"| W["BufWriter"]
  W -->|"8 KB per call"| O["stdout or a file"]
```

## A file as a whole

```csv
tea,3
cup,1
tea,2
pot,1
```

```rust
use std::{fs, io};

fn main() -> io::Result<()> {
    let text = fs::read_to_string("orders.csv")?;
    println!("{} bytes, {} lines", text.len(), text.lines().count());

    fs::write("report.txt", "done\n")?;
    println!("{}", fs::metadata("report.txt")?.len());
    Ok(())
}
```

```text
$ shop
24 bytes, 4 lines
5
$ cat report.txt
done
```

`fs::write` creates a file or **overwrites** an existing one. The `?` operator returns an error from `main`; clear messages are the topic of [module 04](../04-errors/overview.en.md).

## Line by line, from a file or stdin

```rust
use std::{
    collections::BTreeMap,
    env,
    fs::File,
    io::{self, BufRead, BufReader},
};

fn open(path: &str) -> io::Result<Box<dyn BufRead>> {
    Ok(match path {
        "-" => Box::new(io::stdin().lock()),
        _ => Box::new(BufReader::new(File::open(path)?)),
    })
}

fn main() -> io::Result<()> {
    let path = env::args().nth(1).unwrap_or_else(|| "-".to_string());
    let mut totals: BTreeMap<String, u32> = BTreeMap::new();

    for line in open(&path)?.lines() {
        let line = line?;
        let Some((name, count)) = line.split_once(',') else {
            eprintln!("skipped: {line:?}");
            continue;
        };
        *totals.entry(name.to_string()).or_default() += count.trim().parse().unwrap_or(0);
    }

    for (name, count) in totals {
        println!("{name}\t{count}");
    }
    Ok(())
}
```

```text
$ shop orders.csv
cup	1
pot	1
tea	5
$ grep tea orders.csv | shop
tea	5
$ echo "broken line" | shop -
skipped: "broken line"
```

- `BufRead` is a common trait for everything read through a buffer: `BufReader` gives it to a file, `lock()` to stdin.
- The name `-` means stdin, an accepted convention. If there is no argument, the program also reads stdin.
- `lines()` gives a `Result`: the disk may fail in the middle of a file.
- A broken line does not stop the work, but stderr tells about it.

Memory is needed for one line and the dictionary of totals, however many lines there are in the file.

## Writing

`println!` takes the lock of stdout on every line and goes to the kernel when a line is printed. For large output `BufWriter` is used, as in the example from the overview. `flush()` is needed at the end: on ordinary destruction the buffer is written too, but the error of that write is lost.

## When to use it

Line by line processing is **suitable** for logs, CSV, filters in a pipeline, files of an unknown size.

**Not suitable, take something else:**

- a small settings file → `read_to_string`: simpler;
- JSON as one document → `serde_json::from_reader` ([I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md));
- frequent changes of separate records → [SQLite](../../../rust-databases/overview.en.md).

| | `read_to_string` | `lines()` | `read_line` into one string |
|---|---|---|---|
| Memory | the whole file | a line | a line |
| Allocations | one | for every line | almost none |
| Code | the simplest | simple | a loop with `clear` |
| A pipeline | waits for the end | at once | at once |

## Try it yourself

<details>
<summary>Run the line by line program without arguments and without redirection. What happens?</summary>


It waits for keyboard input. `Ctrl+D` on an empty line (`Ctrl+Z` and Enter in Windows) means the end of input.


</details>

<details>
<summary>Remove `BufReader` and call `lines()` of a `File`. Why does it not compile?</summary>


Only `BufRead` has `lines`, and `File` implements just `Read`: looking for the end of a line without a buffer would be too slow.


</details>

<details>
<summary>Run `shop orders.csv > orders.csv`. Why is the file empty?</summary>


The shell cleared it before starting the program. Reading and writing one file has to go through a temporary one, see [advanced](advanced.en.md).


</details>

## Beginner mistakes

- ❌ Reading a file of an unknown size as a whole → ✅ line by line.
- ❌ `File::create` for appending → ✅ `File::options().append(true)`: `create` erases the content.
- ❌ `lines().map(|l| l.unwrap())` → ✅ `?`: a file may be not in UTF-8.
- ❌ Using `BufWriter` without `flush` → ✅ `flush()?` at the end.

## Summary

- Reading is a tank for small things, a pipe for large ones.
- `BufRead` makes a file and stdin interchangeable.
- Output is buffered and finished with `flush`.

**Next:** `No such file or directory (os error 2)`, but which file? Messages that help are in [module 04](../04-errors/overview.en.md).

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [Rust: I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)

## Sources

- [std: fs](https://doc.rust-lang.org/std/fs/index.html)
- [std: BufRead](https://doc.rust-lang.org/std/io/trait.BufRead.html)
- [std: BufWriter](https://doc.rust-lang.org/std/io/struct.BufWriter.html)
