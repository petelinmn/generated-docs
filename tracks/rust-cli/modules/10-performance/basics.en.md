---
title: "10 · Performance of a tool: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 10-performance
part: 3
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# 10 · Performance of a tool: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [files and streams](../03-files-and-streams/overview.en.md), closures and iterators · **Time:** ~50 min

## What this module is about

In December there are two million lines in the file of orders, and the tool thinks longer than anyone wants to wait. Rewriting at random is useless: something that takes 2% of the time can be made three times faster. After the module the reader can:

- measure correctly;
- remove needless trips to the kernel and allocations;
- understand when to stop.

## The model: a restaurant kitchen

The cook works fast but goes to the storeroom for every carrot, and the dish is late not because of the cook. The **storeroom** is the kernel of the operating system: a system call costs as much as hundreds of memory operations. A **trolley** is a buffer: bring a whole box at once. **Plates** are allocations: there is no need to wash a new plate for every carrot, one is enough. And only when one cook is busy without idling does it make sense to hire a second one, which is threads.

```mermaid
flowchart TD
  A["a --release build"] --> B["a buffer for reading and writing"]
  B --> C["measure: where is the time?"]
  C --> D["the algorithm and data structure"]
  D --> E["fewer allocations"]
  E --> F["all the cores: rayon"]
```

## A buffer

The example from the overview replaces a file with a counter. Without a buffer every `writeln!` goes to the receiver three times: "order", the number and the line break are written separately. With a buffer it is once per 8 KB.

`stdout` in Rust accumulates a line and gives it away at every `\n`, so `println!` in a loop is a kernel call per line. Large output goes through `BufWriter` ([module 03](../03-files-and-streams/overview.en.md)).

## Measuring

Three ways to add up prices from two million lines:

```rust
use std::{
    io::{self, BufRead},
    time::Instant,
};

fn simple(text: &[u8]) -> u64 {
    text.lines().map(|l| l.unwrap().split(',').nth(1).unwrap().to_string().parse::<u64>().unwrap()).sum()
}

fn reused(mut text: &[u8]) -> io::Result<u64> {
    let (mut sum, mut line) = (0, String::new());
    while text.read_line(&mut line)? > 0 {
        let (_, price) = line.trim_end().split_once(',').unwrap();
        sum += price.parse::<u64>().unwrap();
        line.clear();
    }
    Ok(sum)
}

fn bytes(text: &[u8]) -> u64 {
    let (mut sum, mut price, mut after) = (0, 0, false);
    for byte in text {
        match byte {
            b'\n' => {
                sum += price;
                (price, after) = (0, false);
            }
            b',' => after = true,
            digit if after => price = price * 10 + u64::from(digit - b'0'),
            _ => {}
        }
    }
    sum
}

fn main() -> io::Result<()> {
    let text: String = (0..2_000_000).map(|i| format!("product {i},{}\n", i % 5000)).collect();
    let text = text.as_bytes();
    let mut answers = Vec::new();
    for (name, f) in [("simple", simple as fn(&[u8]) -> u64), ("reused", |t| reused(t).unwrap()), ("bytes", bytes)] {
        let start = Instant::now();
        answers.push(f(text));
        println!("{name}: {} ms", start.elapsed().as_millis());
    }
    assert!(answers.windows(2).all(|pair| pair[0] == pair[1]));
    Ok(())
}
```

`shop` is a debug build, `shop-release` is the same program with `--release`:

```text
$ shop
simple: 1874 ms
reused: 656 ms
bytes: 167 ms
$ shop-release
simple: 1153 ms
reused: 165 ms
bytes: 43 ms
```

- Optimization made every way 2–4 times faster without a single edit of the code. A `cargo build` without `--release` is unfit for measurements.
- `simple` creates two strings on the heap for every record, and loses the most.
- `reused` reads into one and the same string, and the code is hardly more complex.
- `bytes` is the fastest but does not check the input and reads worse. Such code is justified only if a measurement showed that parsing is the bottleneck.

The numbers depend on the computer; the ratios matter. To compare ready programs `hyperfine` is convenient: it runs each many times and counts the spread.

## When to stop

A person perceives a response within 100 ms as instant. In a script that calls the tool a thousand times every millisecond of startup matters. Set a goal before starting the work.

## When to use it

**Suitable:** large files, walking folders, a tool in a loop or in CI.

**Not suitable, take something else:**

- waiting for the network → simultaneous requests ([Tokio](../../../rust-async/overview.en.md)), not fast loops;
- the data comes again and again → an index or a [database](../../../rust-databases/overview.en.md);
- the time is taken by another program → run it less often or in parallel.

| Technique | Gain | Price |
|---|---|---|
| `--release` | several times | the build is longer |
| a buffer | several times on small writes | `flush` |
| another algorithm | any | think it over |
| fewer `String`s | tens of percent and more | slightly more complex code |
| threads | up to the number of cores | order, memory |

## Try it yourself

<details>
<summary>In the first example replace `writeln!(out, "order {id}")` with a ready string `out.write_all(b"order\n")`. How many writes will there be without a buffer?</summary>


100,000: one write per line instead of three.


</details>

<details>
<summary>Make the buffer smaller: `BufWriter::with_capacity(64, …)`. What changes?</summary>


There will be over a hundred times more writes than with 8 KB: the number of trips is inverse to the size of the buffer.


</details>

<details>
<summary>Run the measurement three times. Do the numbers match?</summary>


No: other programs, the processor frequency and the disk cache interfere. Take the median or the minimum.


</details>

## Beginner mistakes

- ❌ Measuring a debug build → ✅ `cargo build --release`.
- ❌ Optimizing by a guess → ✅ measure, change one thing, measure again.
- ❌ `vec.contains(x)` in a loop → ✅ `HashSet`: no compiler saves from quadratic time ([exercise 1](exercises.en.md)).
- ❌ Threads first → ✅ first one thread without needless work.

## Summary

- Release, a buffer, the algorithm, memory, threads, in this order.
- A system call is more expensive than it seems.
- A measurement settles the dispute.

**Next:** the tool is fast and checked. How to give it to people without Rust is in [module 11](../11-distribution/overview.en.md).

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Rust: performance and memory](../../../rust/modules/19-performance-and-memory/overview.en.md)

## Sources

- [The Rust Performance Book: I/O](https://nnethercote.github.io/perf-book/io.html)
- [The Cargo Book: Profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [hyperfine](https://github.com/sharkdp/hyperfine)
