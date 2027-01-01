---
title: "10 · Performance of a tool: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 10-performance
part: 3
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# 10 · Performance of a tool: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## A profiler

A stopwatch says "how much", a **profiler** says "where". It records the call stack many times a second; the frequent functions are the bottleneck.

| Tool | What it shows |
|---|---|
| `samply record ./shop …` | a flame graph in the browser; Linux, macOS, Windows |
| `perf record -g`, `perf report` | the same on Linux, plus processor counters |
| `cargo flamegraph` | an SVG over `perf` or `dtrace` |
| `strace -c ./shop` | the number and time of system calls |
| `heaptrack`, `dhat` | allocations |
| `hyperfine`, `criterion` | the time of a program and of a function |

For names instead of addresses a release build needs debug information:

```toml
[profile.profiling]
inherits = "release"
debug = "line-tables-only"
```

> ⚠️ Check: `samply`, `perf` and the other programs from the table were not run for this module; the commands are given by their documentation.

## Counting allocations

```rust
use std::{
    alloc::{GlobalAlloc, Layout, System},
    io::BufRead,
    sync::atomic::{AtomicUsize, Ordering},
};

static COUNT: AtomicUsize = AtomicUsize::new(0);

struct Counting;

unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        COUNT.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static ALLOCATOR: Counting = Counting;

fn count<T>(name: &str, work: impl FnOnce() -> T) {
    let before = COUNT.load(Ordering::Relaxed);
    let result = work();
    println!("{name}: {} allocations", COUNT.load(Ordering::Relaxed) - before);
    drop(result);
}

fn main() {
    let text = "tea,250\n".repeat(1000);
    count("lines()", || text.as_bytes().lines().map(|l| l.unwrap().len()).sum::<usize>());
    count("str::lines()", || text.lines().map(str::len).sum::<usize>());
    count("collect", || text.lines().collect::<Vec<_>>());
    count("with_capacity", || {
        let mut lines = Vec::with_capacity(1000);
        lines.extend(text.lines());
        lines
    });
}
```

```text
lines(): 1000 allocations
str::lines(): 0 allocations
collect: 9 allocations
with_capacity: 1 allocations
```

```text
lines(): 1000 allocations
str::lines(): 0 allocations
collect: 9 allocations
with_capacity: 1 allocations
```

`BufRead::lines` creates a string every time, `str::lines` never does: it returns parts of the original text. `collect` does not know the number of lines in advance and grows the `Vec` several times. The counter is good for a test: the number does not depend on the speed of the machine.

## Startup time

```rust
use std::{process::Command, time::Instant};

fn main() {
    if std::env::args().nth(1).is_some() {
        return;
    }
    let me = std::env::current_exe().unwrap();
    let mut times: Vec<_> = (0..200)
        .map(|_| {
            let start = Instant::now();
            Command::new(&me).arg("child").status().unwrap();
            start.elapsed()
        })
        .collect();
    times.sort();
    println!("median {:?}, worst {:?}", times[times.len() / 2], times[times.len() - 1]);
}
```

```text
$ shop
median 346.285µs, worst 1.013561ms
```

This is the lower bound: creating a process. Compare with your tool: the excess is given by regular expressions built in `main`, reading settings, a version request to the network. Build expensive things on first use with `std::sync::LazyLock`.

## Build settings

| `[profile.release]` | Action | Price |
|---|---|---|
| `opt-level = 3` | the default | |
| `opt-level = "s"`, `"z"` | a smaller file | slower computations |
| `lto = "thin"`, `true` | optimization between crates | a longer build |
| `codegen-units = 1` | better code | a longer build |
| `panic = "abort"` | a smaller file | no `catch_unwind` and destructors on a panic |
| `strip = true` | a smaller file | no names in the stack |

`RUSTFLAGS="-C target-cpu=native"` speeds up computations, but the file may not start on another processor. Another memory allocator (`mimalloc`, `jemalloc`) is noticeable in programs with many allocations in threads, especially with musl.

## Gotchas of measurements

- The second run is faster: the file is already in the memory of the OS.
- The optimizer throws away a result nobody uses: `std::hint::black_box`.
- A laptop lowers the frequency because of heat and the battery.
- Output to a terminal is slower than to a file: compare with `> /dev/null`.
- An antivirus checks every new `.exe` at the first start.

## Interview questions

<details>
<summary>Where to start a speedup?</summary>


With a measurement of a release build and a profile; then I/O, the algorithm, memory, threads.


</details>

<details>
<summary>Why is `println!` in a loop slow?</summary>


Taking a lock and writing to the kernel on every line.


</details>

<details>
<summary>What does `BufWriter` give?</summary>


One write to the kernel instead of hundreds.


</details>

<details>
<summary>Why is the speedup less than the number of cores?</summary>


Amdahl's law: the sequential part remains; plus shared memory, the disk and unequal chunks.


</details>

<details>
<summary>Does rayon keep the order?</summary>


`collect` of an indexed iterator does; the order of side effects does not hold.


</details>

<details>
<summary>How to find needless allocations?</summary>


A heap profiler or your own `GlobalAlloc` with a counter.


</details>

<details>
<summary>When is memory mapping faster than reading?</summary>


With random access and a search over the whole file; with sequential reading the difference is small.


</details>

<details>
<summary>What does LTO do?</summary>


It optimizes across crate borders at link time.


</details>

<details>
<summary>Why does a measurement in a terminal deceive?</summary>


The speed of drawing by the terminal is measured.


</details>

<details>
<summary>How not to make it slow again?</summary>


A test of the number of operations (calls, allocations) or regular measurements in CI with a margin for noise.


</details>

## Code review checklist

- An optimization comes with numbers before and after on release.
- Input and output are buffered.
- There are no quadratic searches.
- Memory is limited for any size of the input.
- Output goes in a predictable order.
- The number of threads is configurable.
- Complex code is justified by a profile.

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Rust: performance and memory](../../../rust/modules/19-performance-and-memory/overview.en.md)

## Sources

- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [samply](https://github.com/mstange/samply)
- [std: GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
