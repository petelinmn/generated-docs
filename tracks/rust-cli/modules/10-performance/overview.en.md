---
title: "10 · Performance of a tool"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 10-performance
part: 3
levels: [1, 2, 3, 4]
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# 10 · Performance of a tool

🌐 [Русский](overview.ru.md) · **English**

> First release and a buffer, then a measurement, then the algorithm, and only after that threads.

## In brief

The module is about making a tool fast: where time is usually lost, how to see it and how to use all the cores.

## Key ideas

- Measure a `--release` build: a debug one is many times slower.
- Going to the kernel is expensive: read and write through a buffer.
- Fewer temporary `String`s mean less work.
- `rayon` divides independent work between cores and keeps the order.
- A profiler shows the bottleneck; a guess is usually wrong.

## Minimal example

```rust
use std::io::{self, BufWriter, Write};

/// Counts how many times data goes to the kernel.
struct Counter(u32);

impl Write for Counter {
    fn write(&mut self, data: &[u8]) -> io::Result<usize> {
        self.0 += 1;
        Ok(data.len())
    }

    fn flush(&mut self) -> io::Result<()> {
        Ok(())
    }
}

fn report(out: &mut impl Write) -> io::Result<()> {
    for id in 0..100_000 {
        writeln!(out, "order {id}")?;
    }
    out.flush()
}

fn main() -> io::Result<()> {
    let mut direct = Counter(0);
    report(&mut direct)?;
    println!("without a buffer: {} writes", direct.0);

    let mut buffered = BufWriter::new(Counter(0));
    report(&mut buffered)?;
    println!("with a buffer: {} writes", buffered.get_ref().0);
    Ok(())
}
```

```text
$ shop
without a buffer: 300000 writes
with a buffer: 146 writes
```

## When to use it and when not

| Task | Choice |
|---|---|
| millions of lines, thousands of files | this module |
| the tool works for 50 ms | nothing: a person will not notice |
| the time goes to the network | simultaneous requests, async |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | release, buffering, measuring, the first speedup |
| [2. Advanced](advanced.en.md) | parallel processing, walking folders, the order of results |
| [3. Expert](expert.en.md) | profiling, allocations, startup time, build settings, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 10-performance level 5` |
| 6. Tests | not created yet — `/learn rust-cli 10-performance level 6` |

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Rust: performance and memory](../../../rust/modules/19-performance-and-memory/overview.en.md)
