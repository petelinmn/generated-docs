---
title: "10 · Performance of a tool: advanced"
lang: en
track: rust-cli
kind: module
doc: advanced
slug: 10-performance
part: 3
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# 10 · Performance of a tool: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## All the cores: rayon

Files are independent, so they can be given out to threads. `par_iter` instead of `iter` is the whole edit:

```rust
use std::{fs, path::PathBuf, time::Instant};

use rayon::prelude::*;

/// Heavy work for one file: the number of different words.
fn words(path: &PathBuf) -> usize {
    let text = fs::read_to_string(path).unwrap_or_default();
    let mut words: Vec<&str> = text.split_whitespace().collect();
    words.sort_unstable();
    words.dedup();
    words.len()
}

fn main() -> std::io::Result<()> {
    let mut files: Vec<PathBuf> = fs::read_dir("data")?.map(|e| Ok(e?.path())).collect::<std::io::Result<_>>()?;
    files.sort();

    let start = Instant::now();
    let one: Vec<usize> = files.iter().map(words).collect();
    let single = start.elapsed();

    let start = Instant::now();
    let many: Vec<usize> = files.par_iter().map(words).collect();
    let parallel = start.elapsed();

    println!("{} files, the same order: {}", files.len(), one == many);
    eprintln!("one thread {single:.0?}, rayon {parallel:.0?}");
    println!("faster: {}", parallel < single);
    Ok(())
}
```

```text
$ mkdir data; for i in $(seq 40); do seq 1 200000 > data/$i.txt; done
$ shop
40 files, the same order: true
one thread 1s, rayon 178ms
faster: true
```

(The numbers are from a machine with 20 logical cores.)

- `collect` keeps the original order although the work went mixed.
- A shared mutable variable does not compile: instead of it there are `sum`, `reduce`, `fold`.
- The speedup is less than the number of cores: memory and the disk are shared, the parts differ in size.
- The number of threads is set by `RAYON_NUM_THREADS` or by a `--jobs` option through `ThreadPoolBuilder`.

If an element takes less than a microsecond, handing it out eats the gain: take chunks (`par_chunks`).

## Walking folders

The `ignore` crate is the base of `ripgrep`. It walks folders in several threads and skips what is listed in `.gitignore`:

```rust
use std::sync::atomic::{AtomicU64, Ordering};

use ignore::{WalkBuilder, WalkState};

fn main() {
    let files = AtomicU64::new(0);
    let bytes = AtomicU64::new(0);
    WalkBuilder::new("project").hidden(false).build_parallel().run(|| {
        Box::new(|entry| {
            if let Ok(entry) = entry
                && entry.file_type().is_some_and(|t| t.is_file())
            {
                files.fetch_add(1, Ordering::Relaxed);
                bytes.fetch_add(entry.metadata().map_or(0, |m| m.len()), Ordering::Relaxed);
            }
            WalkState::Continue
        })
    });
    println!("{} files, {} bytes", files.into_inner(), bytes.into_inner());
}
```

```text
$ mkdir -p project/.git project/target project/src; echo target/ > project/.gitignore
$ echo 'fn main() {}' > project/src/main.rs; echo garbage > project/target/out.bin
$ shop
2 files, 21 bytes
```

`.gitignore` and `main.rs` are counted; `target` is skipped by the rule, although `hidden(false)` allowed hidden files. Not reading what is not needed is the strongest speedup.

## The order of output

Threads finish in a random order, and the user expects the original one, preferably at once. Only what came too early is kept in reserve:

```rust
use std::{collections::BTreeMap, sync::mpsc, thread, time::Duration};

fn main() {
    let (tx, rx) = mpsc::channel();
    thread::scope(|scope| {
        for id in 0..5u64 {
            let tx = tx.clone();
            scope.spawn(move || {
                thread::sleep(Duration::from_millis((5 - id) * 20)); // the last one is ready first
                tx.send((id, format!("report {id}"))).unwrap();
            });
        }
        drop(tx);

        let (mut waiting, mut next) = (BTreeMap::new(), 0);
        for (id, text) in rx {
            waiting.insert(id, text);
            while let Some(text) = waiting.remove(&next) {
                println!("{text}");
                next += 1;
            }
        }
    });
}
```

```text
report 0
report 1
report 2
report 3
report 4
```

```text
report 0
report 1
report 2
report 3
report 4
```

Report 4 is ready first, but all are printed in order.

## A pipeline with a limit

If the reader is faster than the handler, the queue eats the memory. `sync_channel(n)` stops the sender when `n` elements are waiting ([exercise 3](exercises.en.md)).

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `println!` inside `par_iter` | threads wait for one lock | collect the results, print later |
| `Mutex<Vec>` for results | a queue to the lock | `map` and `collect` |
| a thread for every file | thousands of threads | rayon or a pool |
| parallel reading from a hard disk | the head rushes about, slower | one reader, many handlers |

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Rust: performance and memory](../../../rust/modules/19-performance-and-memory/overview.en.md)

## Sources

- [rayon](https://docs.rs/rayon/latest/rayon/)
- [ignore: WalkParallel](https://docs.rs/ignore/latest/ignore/struct.WalkParallel.html)
- [std: mpsc::sync_channel](https://doc.rust-lang.org/std/sync/mpsc/fn.sync_channel.html)
